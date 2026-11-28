using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class s_eventsPanel : MonoBehaviour
{
    public GameObject eventsPanel;

    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        OpenNote();
    }

    public void OpenNote()
    {
        eventsPanel.SetActive(true);
    }
    public void CloseNote()
    {
        eventsPanel.SetActive(false);
    }
}
