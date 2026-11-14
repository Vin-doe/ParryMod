using System.Collections.Generic;
using Celeste.Mod.Entities;
using IL.MonoMod;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.ParryMod.Entities;

[CustomEntity("ParryMod/ParryRefill")]
public class ParryRefill : Refill {
    private bool extraParry = false;
    public ParryRefill(EntityData data, Vector2 offset)
        : base(data, offset) {
        // TODO: read properties from data

        // this.extraParry = extraParry;

        List<Component> toRemove = new List<Component>();
        foreach (Component c in this)
        {
            if(c is Monocle.Image || c is Monocle.Sprite || c is PlayerCollider)
            {
                toRemove.Add(c);
            }
        }
        Remove(toRemove.ToArray());

        //idle particles
        base.p_glow.Color = Calc.HexToColor("5fcde4");
        base.p_glow.Color2 = Calc.HexToColor("639bff");

        //regen particles
        base.p_regen.Color = Calc.HexToColor("5fcde4");
        base.p_regen.Color2 = Calc.HexToColor("639bff");
        
        //set textures and animations
        string text = "objects/ParryMod/parryRefill/";
        
        Add(outline = new Image(GFX.Game[text + "outline"]));
        outline.CenterOrigin();
        outline.Visible = false;
        
        Add(sprite = GFX.SpriteBank.Create("parryRefill"));
        sprite.Play("idle");

        //outline is the used state, where it is been collected and must regrow
        //sprite is the animation of the actual refill
        //flash is the occasional flash effect you see
        //wiggler is probably the uppy downy thing

        Add(new PlayerCollider(OnPlayerParry));
    }

    public void OnPlayerParry(Player player)
    {
        if (UseParryRefill())
        {
            Audio.Play("event:/game/general/diamond_touch", Position);
            Input.Rumble(RumbleStrength.Medium, RumbleLength.Medium);
            Collidable = false;
            Add(new Coroutine(RefillRoutine(player)));
            respawnTimer = 2.5f;
        }
    }

    private bool UseParryRefill()
    {
        return ParryRefillHandler.AddParry(1, 1);
    }
}