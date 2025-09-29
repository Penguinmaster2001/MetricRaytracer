
namespace MetricRaytracer;



public interface ISceneObject
{
    bool Intersect(Ray ray, out IntersectInfo intersectInfo);
}
