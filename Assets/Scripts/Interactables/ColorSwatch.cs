using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ColorSwatch : MonoBehaviour
{
    public PuzzleColor color;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");

    void Awake() { Apply(); }
    void OnValidate() { Apply(); }

    void Apply()
    {
        var r = GetComponent<Renderer>();
        if (r == null) return;

        var block = new MaterialPropertyBlock();
        r.GetPropertyBlock(block);
        Color c = ToUnityColor(color);
        block.SetColor(BaseColorId, c);
        block.SetColor(ColorId, c);
        r.SetPropertyBlock(block);
    }

    public static Color ToUnityColor(PuzzleColor c)
    {
        switch (c)
        {
            case PuzzleColor.Blue: return new Color(0.15f, 0.35f, 1f);
            case PuzzleColor.Green: return new Color(0.1f, 0.8f, 0.2f);
            case PuzzleColor.Yellow: return new Color(1f, 0.9f, 0.1f);
            default: return new Color(0.9f, 0.1f, 0.1f);
        }
    }
}