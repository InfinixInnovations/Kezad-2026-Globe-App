using UnityEngine;
using UnityEngine.Video;

public class Timeout_Manager : MonoBehaviour
{
    [SerializeField] private float timeoutDuration = 90;
    [SerializeField] GameObject[] tabletPanels;
    [SerializeField] GameObject[] countryInfoPanels;
    [SerializeField] GameObject[] dropdownPanels;
    private float idleTimer;

    private void Update()
    {
        if (IsActive())
            idleTimer = 0;
        else
        {
            idleTimer += Time.deltaTime;

            if (idleTimer >= timeoutDuration)
                NavToTabletStartPanel();
        }
    }

    private bool IsActive()
    {
        if (Input.touchCount > 0)
            return true;

        if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2))
            return true;

        return false;
    }

    private void ActivateClean(GameObject obj)
    {
        var vp = obj.GetComponentInChildren<VideoPlayer>();
        if (vp != null && vp.targetTexture != null)
            vp.targetTexture.Release();

        obj.SetActive(true);
    }

    private void NavToTabletStartPanel()
    {
        if (tabletPanels[0].activeSelf)
        {
            idleTimer = 0f;
            return;
        }

        idleTimer = 0f;

        foreach (var panel in tabletPanels)
            panel.SetActive(false);
        ActivateClean(tabletPanels[0]);

        foreach (var panel in countryInfoPanels)
            panel.SetActive(false);

        foreach (var panel in dropdownPanels)
            ActivateClean(panel);
    }
    public void ResetTimer()
    {
        idleTimer = 0;
    }
}