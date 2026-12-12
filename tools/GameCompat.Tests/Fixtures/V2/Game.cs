// A stand-in for a newer game build's code: adds progressiveXAcc, drops OnlyInV1.
public class scrMarginTracker
{
    private float progressiveXAcc;
    public void AddHit(float angle) { progressiveXAcc += angle; }
    public void AddHit(float angle, bool auto) { }
}

public class scrController
{
    public class State { }
}
