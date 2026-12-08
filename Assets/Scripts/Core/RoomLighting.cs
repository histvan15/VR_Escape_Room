using UnityEngine;
using UnityEngine.Rendering;

public class RoomLighting : MonoBehaviour
{
    [Range(0f, 1f)] public float ambientBrightness = 0.45f;
    public float lampIntensity = 1.2f;

    void Awake()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Color.white * ambientBrightness;

        var lampGO = new GameObject("RoomLamp");
        lampGO.transform.position = new Vector3(0f, 2.7f, 0f);
        var lamp = lampGO.AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.range = 14f;
        lamp.intensity = lampIntensity;
        lamp.color = new Color(1f, 0.95f, 0.85f);
    }
}