// A stand-in for an old game build's code.
public class scrMarginTracker
{
    public int Score { get; set; }
    public void AddHit(float angle) { }
    public void AddHit(float angle, bool auto) { }
}

public class scrController
{
    public class State { }
    public static int OnlyInV1() => 1;
}

public static class scrGeneric
{
    public static T Make<T>(T x) => x;
}

public class scrBase { public float baseField; }
public class scrPlanet : scrBase { }

public static class Releases { public const int releaseNumber = 130; }

public static class scrAnon { public static object Make() => new { x = 1, y = 2 }; }
