
using System.Numerics;



namespace MetricRaytracer;



public class Camera
{
    public Vector3 Position;
    public Vector3 Forward;
    public Vector3 Upward;
    public Vector3 Right;
    public float Fov;
    public int XResolution;
    public int YResolution;



    public Camera(Vector3 position, Vector3 forward, Vector3 upward, float fov, int xResolution, int yResolution)
    {
        Position = position;
        Forward = Vector3.Normalize(forward);
        Upward = Vector3.Normalize(upward);
        Right = Vector3.Normalize(Vector3.Cross(Forward, Upward));

        Fov = fov;

        XResolution = xResolution;
        YResolution = yResolution;
    }



    public Ray GetRay(int x, int y)
    {
        float ndcX = ((x + 0.5f) / XResolution) * 2f - 1f;
        float ndcY = ((y + 0.5f) / YResolution) * 2f - 1f;

        float aspect = (float)XResolution / YResolution;
        float tanHalfFov = (float)MathF.Tan((Fov * MathF.PI / 180.0f) / 2.0f);
        float planeHeight = 2f * tanHalfFov;
        float planeWidth = planeHeight * aspect;

        Vector3 pointOnPlane =
            Forward                                 // centre of plane (distance = 1)
            + ndcX * (planeWidth / 2f) * Right     // horizontal offset
            + ndcY * (planeHeight / 2f) * Upward;   // vertical offset

        Vector3 direction = Vector3.Normalize(pointOnPlane);

        return new Ray(Position, direction);
    }
}
