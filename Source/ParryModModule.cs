using AsmResolver;
using AsmResolver.DotNet.Code.Cil;
using Celeste.Mod.Helpers;
using Celeste.Mod.ParryMod.Entities;
using FMOD.Studio;
using Iced.Intel;

// using IL.Monocle;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Monocle;
using MonoMod.Cil;
using MonoMod.ModInterop;
using MonoMod.RuntimeDetour;
using MonoMod.Utils;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Celeste.Mod.ParryMod;

public class ParryModModule : EverestModule {
    public static ParryModModule Instance { get; private set; }

    private const short PARRY_WINDOW_FRAMES = 5;
    private static short parryTimer = 0;
    private static short invulnerable = 0;
    private static bool parryEnabled = false;
    private static bool parryShouldFail = false;
    private static Sprite parryShieldSprite;

    public override Type SettingsType => typeof(ParryModModuleSettings);
    public static ParryModModuleSettings Settings => (ParryModModuleSettings) Instance._Settings;

    public override Type SessionType => typeof(ParryModModuleSession);
    public static ParryModModuleSession Session => (ParryModModuleSession) Instance._Session;

    public override Type SaveDataType => typeof(ParryModModuleSaveData);
    public static ParryModModuleSaveData SaveData => (ParryModModuleSaveData) Instance._SaveData;

    public ParryModModule() {
        Instance = this;
#if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel(nameof(ParryModModule), LogLevel.Verbose);
#else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel(nameof(ParryModModule), LogLevel.Info);
#endif
    }

    private ILHook orig_DieHook_instance;
    private ILHook onSquishHook_instance;
    public override void Load()
    {
        // TODO: apply any hooks that should always be active
        On.Celeste.Level.Update += LevelUpdate;
        On.Celeste.Level.LoadLevel += LoadLevel;
        orig_DieHook_instance = new ILHook(typeof(Player).FindMethod("orig_Die"), orig_DieHook);

        Everest.Events.Player.OnSpawn += PlayerSpawn;
        onSquishHook_instance = new ILHook(typeof(Player).FindMethod("OnSquish"), OnSquishHook);
    }
    public override void Unload() {
        // TODO: unapply any hooks applied in Load()
        On.Celeste.Level.Update -= LevelUpdate;
        On.Celeste.Level.LoadLevel -= LoadLevel;
        orig_DieHook_instance.Dispose();

        Everest.Events.Player.OnSpawn -= PlayerSpawn;
        onSquishHook_instance.Dispose();
    }

    private static void Reset()
    {
        parryTimer = 0;
        parryEnabled = false;
    }

    private static void LoadLevel(On.Celeste.Level.orig_LoadLevel O, Level self, Player.IntroTypes playerIntro, bool isFromLoader)
    {
        O(self, playerIntro, isFromLoader);

        invulnerable = 0;
    }
    
    private static void LevelUpdate(On.Celeste.Level.orig_Update O, Level self)
    {
        O(self);

        Player player = self.Tracker.GetEntity<Player>();

        if(player is null || self.Paused)
        {
            return;
        }

        //TODO: set up the 5 frames for the parry shield, then start working on the parry refil
        if (Settings.ParryButton.Pressed && ParryCountHandler.GetParryCount() > 0)
        {
            ParryCountHandler.UseParry();

            parryEnabled = true;

            AddSprites(player);

            parryShieldSprite.Visible = true;
            parryShieldSprite.Play("parryShieldAnim");

            // start a 5f timer or something?
            // if it hits a hitbox in that time, then start the parry
            if (parryTimer >= PARRY_WINDOW_FRAMES)
            {
                Reset();
            }
            else
            {
                parryTimer++;
            }
        }
        else if (Settings.ParryButton.Released && parryEnabled)
        {
            Reset();
        }

        if(invulnerable > 0)
        {
            if(invulnerable == 20)
            {
                for (float num = 0f; num < (float)Math.PI * 2f; num += 0.17453292f)
                {
                    Vector2 position = player.Position + Calc.AngleToVector(num + Calc.Random.Range(-(float)Math.PI / 90f, (float)Math.PI / 90f), Calc.Random.Range(12, 18));
                    self.ParticlesFG.Emit(Seeker.P_Regen, position, num);
                }

                Audio.Play("event:/parry_mod/parry");
                Celeste.Freeze(3.0f/60.0f);
            }

            invulnerable--;
            // if (invulnerable == 0)
            // {
            //     Reset();
            // }
        }
    }

    private void orig_DieHook(ILContext il)
    {
        //bool flag = !(evenIfInvincible && parryCheck) && SaveData.Instance.Assists.Invincible;
        ILCursor cursor = new ILCursor(il);

        //get evenIfInvincible assignment to bool flag
        if(cursor.TryGotoNext(instr => instr.MatchLdcI4(18))){
            cursor.GotoNext();
            cursor.GotoNext(MoveType.After);

            ILLabel exitIf = cursor.DefineLabel();

            // evenIfInvincible && !parryActive ... ah fuck

            cursor.EmitDelegate<Func<bool>>(CheckParry);
            cursor.EmitBrtrue(exitIf);

            cursor.GotoNext(MoveType.After, instr => instr.MatchRet());

            cursor.MarkLabel(exitIf);
        }
        // if (cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdarg2())) {
        //     //load my bool condition and combine it with evenIfInvincible to create !(evenIfInvincible && !parryCheck)
        // }
    }
    
    private static bool CheckParry()
    {
        bool parryActive = false;

        //all cases you should not die if passes
        if ((parryEnabled || invulnerable != 0) && !parryShouldFail)
        {
            // if first parry moment
            if(invulnerable == 0 || parryEnabled)
            {
                Reset();
                invulnerable = 20;
            }

            parryActive = true;
        }
        else
        {
            parryShouldFail = false;
            parryActive = false;
        }
        return parryActive;
    }

    private static void PlayerSpawn(Player player)
    {
        player.Add(new ParryCountHandler(true, false));

        parryShieldSprite = GFX.SpriteBank.Create("parryShield");
        AddSprites(player);

        parryShieldSprite.OnFinish += finish => parryShieldSprite.Visible = false;
        
        invulnerable = 0;
    }


/// <summary>
/// uhhh okay this is a workaround... savestates gets buggy with this sprite and won't save the sprite i added to the player so i'm checking if it exists every time you try to parry. take that savestates...
/// </summary>
/// <param name="player"></param>
    private static void AddSprites(Player player)
    {
        if (!player.Contains(parryShieldSprite))
        {
            player.Add(parryShieldSprite);
        }
    }
    private static void ParryShouldFail()
    {
        parryShouldFail = true;
    }
    private static void OnSquishHook(ILContext il)
    {
        ILCursor cursor = new ILCursor(il);

        //i got lazy with matching the call here so spread is 2 :3
        if(cursor.TryGotoNextBestFit(MoveType.After, maxInstructionSpread: 2,
            static instr => instr.MatchLdcI4(3),
            static instr => instr.MatchLdcI4(5),
            static instr => instr.MatchBrtrue(out _)
        ))
        {
            cursor.EmitCall(((Delegate)ParryShouldFail).Method);

            System.Console.WriteLine();
            System.Console.WriteLine(cursor.ToString());
        }
    }
}