
using System.Numerics;



namespace MetricRaytracer;



public struct Color : IColor
{
    public Vector3 ColorVec;



    public Color(Vector3 colorVec)
    {
        ColorVec = colorVec;
    }



    public Vector3 Rgb() => ColorVec;



    public static Color Black => new(Vector3.Zero);
}
