
using System.Numerics;



namespace MetricRaytracer;



public interface IBackground
{
    IColor DirectionColor(Vector3 direction);
}
