
using System.Numerics;



namespace MetricRaytracer;



public class Sphere : ISceneObject
{
    public Vector3 Center;
    public float Radius;
    public Material Material;



    public Sphere(Vector3 center, float radius, Material material)
    {
        Center = center;
        Radius = radius;
        Material = material;
    }



    public bool Intersect(Ray ray, out IntersectInfo intersectInfo)
    {
        var offset = ray.Origin - Center;
        var dot = Vector3.Dot(ray.Direction, offset);
        var determinant = (dot * dot) - (offset.LengthSquared() - (Radius * Radius));

        if (determinant < 0) 
        {
            intersectInfo = default;
            return false;
        }

        var dist = -dot - MathF.Sqrt(determinant);
        var point = ray.Origin + (dist * ray.Direction);

        intersectInfo = new()
        {
            Point = point,
            Normal = Vector3.Normalize(Center - point),
            Ray = ray,
            Material = Material,
        };

        return true;
    }
}
