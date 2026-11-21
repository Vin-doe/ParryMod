using Celeste.Mod;
using Monocle;


public class ParryCountHandler : Component {
    private int numParries = 0;
    private static ParryCountHandler instance;
    public ParryCountHandler(bool active, bool visibile)
        : base(active, visibile)
    {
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
    public static int GetParryCount()
    {
        return instance.numParries;
    }
}