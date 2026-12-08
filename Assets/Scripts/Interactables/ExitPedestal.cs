using UnityEngine;

public class ExitPedestal : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        GameManager.Instance.TryPlaceKey();
    }
}