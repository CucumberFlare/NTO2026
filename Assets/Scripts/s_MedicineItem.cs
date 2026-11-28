using UnityEngine;
using UnityEngine.EventSystems;
[RequireComponent(typeof(BoxCollider2D))]
public class s_MedicineItem : MonoBehaviour
{
    public string itemID;
    public s_ClinicManager clinicManager;

    public Collider2D patientWindow;

    private Vector3 startPosition;
    private Camera cam;
    private bool isDrag = false;

    private void Start()
    {
        startPosition = transform.position;
        cam = Camera.main;
    }

    private void OnMouseDown()
    {
        if (clinicManager != null)
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;

            isDrag = true;
        }
    }

    private void OnMouseDrag()
    {
        if (!isDrag) return;

        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = startPosition.z;
        transform.position = mousePos;
    }
    private void OnMouseUp()
    {
        if (!isDrag) return;
        isDrag = false;

        if (patientWindow != null && patientWindow.OverlapPoint(transform.position))
        {
            clinicManager.ApplyTreatment(itemID);
        }

        transform.position = startPosition;
    }

}
