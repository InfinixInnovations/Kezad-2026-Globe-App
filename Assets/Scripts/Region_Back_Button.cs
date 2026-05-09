using System.Collections.Generic;
using UnityEngine;

public class Region_BackButton : MonoBehaviour
{
    [SerializeField] private GameObject dropdownGroup;
    [SerializeField] private List<CanvasGroup> infoPanels;
    [SerializeField] private Nav_Manager navManager;

    public void OnBackClicked()
    {
        ResetRegion();
    }

    public void OnHomeClicked()
    {
        ResetRegion();
        navManager.NavToTabletPanel(0);
    }

    private void ResetRegion()
    {
        foreach (var panel in infoPanels)
        {
            panel.alpha = 0f;
            panel.gameObject.SetActive(false);
        }

        dropdownGroup.SetActive(true);
    }
}