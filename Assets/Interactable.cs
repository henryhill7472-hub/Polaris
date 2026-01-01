using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string itemName = "Item";

    // Called when player presses E
    public virtual void Interact()
    {
        Debug.Log("Interacted with " + itemName);
    }
}
