
using System.Numerics;



namespace MetricRaytracer;



public class ColorBackground : IBackground
{
    private Color _color;
    public IColor Color { get => _color; set => _color.ColorVec = value.Rgb(); }



    public ColorBackground(IColor color)
    {
        Color = color;
    }



    public IColor DirectionColor(Vector3 direction) => Color;
}
