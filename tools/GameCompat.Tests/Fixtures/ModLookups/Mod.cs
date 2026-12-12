using System;
using HarmonyLib;

// The less common ways Harmony mods look game members up by name.
public static class ModLookups
{
    public static object Generic() => AccessTools.FieldRefAccess<scrMarginTracker, float>("progressiveXAcc");
    public static object Typed() => AccessTools.FieldRefAccess<int>(typeof(scrController), "OnlyInV1");
    public static object Ctor() => AccessTools.Constructor(typeof(scrController), new[] { typeof(int).MakeByRefType() });
    public static object Walk(object o) => Traverse.Create(o).Field("a").Method("b");

    // The type and name given to Note belong to Note, not to the lookup after it.
    public static object Other(string name)
    {
        Note(typeof(scrController), "OnlyInV1");
        return AccessTools.Method(typeof(scrMarginTracker), name);
    }

    static void Note(Type type, string text) { }
}
