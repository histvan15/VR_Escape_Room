using UnityEngine;

[RequireComponent(typeof(ColorSwatch))]
public class ColorButton : MonoBehaviour, IInteractable
{
    ColorSwatch swatch;

    void Awake() => swatch = GetComponent<ColorSwatch>();

    public void Interact()
    {
        GameManager.Instance.PressColor(swatch.color);
    }
}