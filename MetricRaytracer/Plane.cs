
using System.Numerics;



namespace MetricRaytracer;



public class Plane : ISceneObject
{
    public Vector3 Point;
    public Vector3 Normal;
    public Material Material;



    public Plane(Vector3 point, Vector3 normal, Material material)
    {
        Point = point;
        Normal = Vector3.Normalize(normal);
        Material = material;
    }



    public bool Intersect(Ray ray, out IntersectInfo intersectInfo)
    {
        var dot = Vector3.Dot(ray.Direction, Normal);

        if (dot is < float.Epsilon and > -float.Epsilon)
        {
            intersectInfo = default;
            return false;
        }

        var t = Vector3.Dot(Point - ray.Origin, Normal);

        if (t < 0.0f)
        {
            intersectInfo = default;
            return false;
        }

        intersectInfo = new()
        {
            Point = ray.Origin + (t * ray.Direction),
            Normal = Normal,
            Ray = ray,
            Material = Material,
        };
        return true;
    }
}
