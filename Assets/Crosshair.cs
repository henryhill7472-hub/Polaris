using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    public Image crosshair;            // normal plus crosshair
    public GameObject interactIcon;    // E icon
    public float checkDistance = 2f;   // max distance to detect doors

    void Update()
    {
        // Shoot a ray from the center of the screen
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, checkDistance) && hit.transform.CompareTag("Door"))
        {
            crosshair.enabled = false;        // hide normal crosshair
            interactIcon.SetActive(true);     // show E icon
        }
        else
        {
            crosshair.enabled = true;         // show normal crosshair
            interactIcon.SetActive(false);    // hide E icon
        }
    }
}
