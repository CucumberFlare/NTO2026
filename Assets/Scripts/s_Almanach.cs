using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class s_Almanach : MonoBehaviour
{
    public GameObject almanach;


    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;

        OpenAlmanach();
    }
    public void OpenAlmanach()
    {
        almanach.SetActive(true);
    }

    public void CloseAlmanach()
    {
        almanach.SetActive(false);
    }
}
