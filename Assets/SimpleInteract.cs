using UnityEngine;

public class SimpleInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public LayerMask interactLayer;

    public GameObject ePrompt;      // Drag your EPrompt image here
    public GameObject fuseLabel;    // Drag your FuseLabel image here

    void Update()
    {
        // Default: hide UI
        ePrompt.SetActive(false);
        fuseLabel.SetActive(false);

        // Raycast from camera
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance, interactLayer))
        {
            // Show UI
            ePrompt.SetActive(true);
            fuseLabel.SetActive(true);

            // Pick up object
            if (Input.GetKeyDown(KeyCode.E))
            {
                Destroy(hit.collider.gameObject);
            }
        }
    }
}