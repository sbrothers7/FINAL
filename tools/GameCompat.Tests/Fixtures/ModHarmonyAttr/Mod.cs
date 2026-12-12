using HarmonyLib;

[HarmonyPatch(typeof(scrMarginTracker), "AddHit", new[] { typeof(float) })]
public static class AddHitPatch
{
    public static void Prefix() { }
}
