// A stand-in for a newer game build's code: adds progressiveXAcc, drops OnlyInV1.
public class scrMarginTracker
{
    public int Score { get; set; }
    private float progressiveXAcc;
    public void AddHit(float angle) { progressiveXAcc += angle; }
    public void AddHit(float angle, bool auto) { }
}

public class scrController
{
    public class State { }
}

public static class scrGeneric
{
    public static T Make<T>(T x) => x;
}

public class scrBase { public float baseField; }
public class scrPlanet : scrBase { }

public static class Releases { public const int releaseNumber = 140; }

public static class scrAnon { public static object Make() => new { x = 1, y = 2 }; }
