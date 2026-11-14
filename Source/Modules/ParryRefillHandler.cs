using Celeste.Mod;

public static class ParryRefillHandler{
    private static int numParries = 0;

    public static bool AddParry(int count, int max)
    {
        if (numParries >= max)
        {
            return false;
        }
        else
        {
            numParries = int.Clamp(numParries + count, 0, max);
            return true;
        }
    }

    public static void UseParry()
    {
        if(numParries > 0)
        {
            numParries--;
        }
    }
    public static void Reset()
    {
        //TODO: on death call this ig and on exiting the level?
        numParries = 0;
    }
    public static int GetParryCount()
    {
        return numParries;
    }
}