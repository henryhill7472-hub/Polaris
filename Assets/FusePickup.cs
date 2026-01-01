using UnityEngine;

public class FusePickup : MonoBehaviour
{
    public float pickupRange = 3f;

    private bool pickedUp = false;

    void Update()
    {
        if (pickedUp) return;

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupRange))
        {
            if (hit.collider.gameObject == gameObject && Input.GetKeyDown(KeyCode.E))
            {
                PickUp();
            }
        }
    }

    void PickUp()
    {
        pickedUp = true;

        // Attach to camera (hand)
        transform.SetParent(Camera.main.transform);
        transform.localPosition = new Vector3(0.25f, -0.3f, 0.5f);
        transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

        // Disable collider so it doesn't block movement
        GetComponent<Collider>().enabled = false;
    }
}
