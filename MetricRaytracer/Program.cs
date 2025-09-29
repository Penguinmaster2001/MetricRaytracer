
using System.Numerics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;



namespace MetricRaytracer;



public static class Program
{
    public static void Main()
    {
        int width = 3840 / 4;
        int height = 2160 / 4;

        var camera = new Camera(Vector3.Zero, Vector3.UnitX, Vector3.UnitZ, 45.0f, width, height);
        var scene = new Scene(new ColorBackground(Color.Black), [new Sphere(new(10.0f, 0.0f, 0.0f), 3.0f, new(Spectrum.White(1.0f)))]);

        var pixelBytes = new RgbaVector[width * height];

        Parallel.For(0, width - 1, (x) =>
        {
            for (int y = 0; y < height; y++)
            {
                var color = scene.Raytrace(camera.GetRay(x, y)).Rgb();
                int i = (y * width) + x;
                pixelBytes[i] = new RgbaVector(color.X, color.Y, color.Z);
            }
        });

        using var image = Image.LoadPixelData<RgbaVector>(pixelBytes, width, height);
        image.Save("output.png");
    }
}
