using UnityEngine;

public class KeyOrb : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        GameManager.Instance.PickUpKey();
        gameObject.SetActive(false);
    }
}