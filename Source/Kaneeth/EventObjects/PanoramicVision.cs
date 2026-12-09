using System.Numerics;

public struct PanoramicVision {
    public GenericEntity Target;
    public float PanoramicFactor; // 0: center, 1 corners
    public float Panoramic;
    public float Distance;
    public Vector3 Direction;
}