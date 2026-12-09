
using System.Numerics;

class Observation {
    public Vector3 Position;

}

class PreciseObservation: Observation {
    public int TargetID;
    public float Distance;
    public Vector3 Direction;
    public float Precision;
    
    /*
        Visible,
        HasLineOfSight,
        InFov
    */

}
