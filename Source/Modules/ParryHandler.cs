using Celeste.Mod;
using Monocle;


public class ParryHandler : Component {
    private const short PARRY_WINDOW_FRAMES = 5;
    public static short INVINCIBILITY_FRAMES { get; } = 12;
    private static short parryTimer = 0;
    public static short Invulnerable {get; private set;} = 0;
    public static bool ParryEnabled {get; private set;}= false;
    private static bool parryShouldFail = false;

    private int numParries = 0;

    // i think this is super fucked up but oh whell. i cannot understand how to use the registerstatic interop with srt
    private Sprite parryShieldSprite;
    private static ParryHandler instance;

    public ParryHandler(bool active, bool visibile, Sprite parryShieldSprite)
        : base(active, visibile)
    {
        this.parryShieldSprite = parryShieldSprite;
        instance = this;
    }

    public static bool AddParry(int count, int max)
    {
        if (instance.numParries >= max)
        {
            return false;
        }
        else
        {
            instance.numParries = int.Clamp(instance.numParries + count, 0, max);
            return true;
        }
    }

    public static bool CheckParry()
    {
        bool parryActive = false;

        //all cases you should not die if passes
        if ((ParryEnabled || Invulnerable != 0) && !parryShouldFail)
        {
            // if first parry moment
            if(Invulnerable == 0 || ParryEnabled)
            {
                Reset();
                Invulnerable = INVINCIBILITY_FRAMES;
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

    public static void Reset()
    {
        parryTimer = 0;
        ParryEnabled = false;
        instance.numParries = 0;
    }

    public static void DecrementInvulnerable()
    {
        Invulnerable--;
    }
    public static void UseParry()
    {
        ParryEnabled = true;

        if(instance.numParries > 0)
        {
            instance.numParries--;
        }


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

    public static ParryHandler getInstance()
    {
        return instance;
    }
    public static Sprite getParryShieldSprite()
    {
        return instance.parryShieldSprite;
    }
    public static int GetParryCount()
    {
        return instance.numParries;
    }

    public static void ParryShouldFail()
    {
        parryShouldFail = true;
    }
}