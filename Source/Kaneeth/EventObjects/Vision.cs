using System.Numerics;

public struct Vision {
    public GenericEntity Target;
    public float PanoramicFactor; // 0: center, 1 corners
    public float Distance;
    public Vector3 Direction;
    public Vector3 LastViwedPosition;
}