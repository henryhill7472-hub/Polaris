using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Transform hinge;          // Drag DoorHinge here
    public float openAngle = -90f;   // swings inward
    public float smooth = 2f;        // speed of opening/closing
    public float cooldown = 0.5f;    // seconds between toggles
    public float useDistance = 2f;   // max distance player can open door

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private float lastToggleTime = -10f;

    void Start()
    {
        closedRotation = hinge.localRotation;
        openRotation = Quaternion.Euler(0, openAngle, 0) * closedRotation;
    }

    void Update()
    {
        // Smoothly rotate the hinge every frame
        hinge.localRotation = Quaternion.Slerp(
            hinge.localRotation,
            isOpen ? openRotation : closedRotation,
            Time.deltaTime * smooth
        );

        // Check if player presses "E"
        if (Input.GetKeyDown(KeyCode.E) && Time.time - lastToggleTime >= cooldown)
        {
            // Cast a ray from the center of the screen (crosshair)
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, useDistance))
            {
                if (hit.transform == hinge || hit.transform.parent == hinge)
                {
                    isOpen = !isOpen;
                    lastToggleTime = Time.time;
                }
            }
        }
    }
}
