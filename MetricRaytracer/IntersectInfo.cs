
using System.Numerics;



namespace MetricRaytracer;



public struct IntersectInfo
{
    public Vector3 Point;
    public Vector3 Normal;
    public Ray Ray;
    public Material Material;
}
