using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class s_MedicineWindow : MonoBehaviour
{
    public List<GameObject> shelves;
    private int currentShelf = 0;

    private void Start()
    {
        UpdateShelves();
    }

    public void NextShelf()
    {
        if (shelves == null || shelves.Count == 0) return;

        currentShelf++;
        if (currentShelf >= shelves.Count)
        {
            currentShelf = 0;
        }
        UpdateShelves();
    }

    public void PrevShelf()
    {
        if (shelves == null || shelves.Count == 0) return;

        currentShelf--;
        if (currentShelf < 0)
        {
            currentShelf = shelves.Count - 1;
        }
        UpdateShelves();
    }

    private void UpdateShelves()
    {
        for (int i = 0; i < shelves.Count; i++)
        {
            if (shelves[i] != null)
            {
                shelves[i].SetActive(i == currentShelf);
            }
        }
    }
}
