using HarmonyLib;

[HarmonyPatch(typeof(scrMarginTracker), "Score", MethodType.Getter)]
public static class ScoreGetterPatch { public static void Postfix() { } }

[HarmonyPatch(typeof(scrMarginTracker), "AddHit", MethodType.Normal)]
public static class AddHitPatch { public static void Prefix() { } }
