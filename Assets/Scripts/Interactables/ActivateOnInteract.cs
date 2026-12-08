using UnityEngine;

public class ActivateOnInteract : MonoBehaviour, IInteractable
{
    public GameObject[] enable;
    public GameObject[] disable;
    public bool disableSelf;
    public bool once = true;
    [TextArea] public string message;

    bool used;

    public void Interact()
    {
        if (once && used) return;
        used = true;

        foreach (var go in enable) if (go) go.SetActive(true);
        foreach (var go in disable) if (go) go.SetActive(false);

        if (!string.IsNullOrEmpty(message))
            GameManager.Instance.ShowMessage(message);

        if (disableSelf) gameObject.SetActive(false);
    }
}