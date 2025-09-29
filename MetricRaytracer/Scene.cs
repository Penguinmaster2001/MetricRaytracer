
namespace MetricRaytracer;



public class Scene
{
    public IBackground Background;
    public readonly List<ISceneObject> SceneObjects = [];



    public Scene(IBackground background, List<ISceneObject> sceneObjects)
    {
        Background = background;
        SceneObjects = sceneObjects;
    }



    public IColor Raytrace(Ray ray)
    {
        foreach (var sceneObject in SceneObjects)
        {
            if (sceneObject.Intersect(ray, out var intersectInfo))
            {
                return intersectInfo.Material.Diffuse;
            }
        }

        return Color.Black;
    }
}
