using HarmonyLib;

// Calls AddHit(float) (both builds) and looks up progressiveXAcc by name (V2 only).
public static class ModUsesNew
{
    public static object Run(scrMarginTracker t)
    {
        t.AddHit(1f);
        return AccessTools.Field(typeof(scrMarginTracker), "progressiveXAcc");
    }
}
