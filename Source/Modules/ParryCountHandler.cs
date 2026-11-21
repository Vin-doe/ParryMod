using Celeste.Mod;
using Monocle;


public class ParryCountHandler : Component {
    private int numParries = 0;

    // i think this is super fucked up but oh whell. i cannot understand how to use the registerstatic interop with srt
    private Sprite parryShieldSprite;
    private static ParryCountHandler instance;

    public ParryCountHandler(bool active, bool visibile, Sprite parryShieldSprite)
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

    public static void UseParry()
    {
        if(instance.numParries > 0)
        {
            instance.numParries--;
        }
    }
    public static void Reset()
    {
        //TODO: on death call this ig and on exiting the level?
        instance.numParries = 0;
    }

    public static ParryCountHandler getInstance()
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
}