using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class Nav_Manager : MonoBehaviour
{
    [SerializeField] List<GameObject> tabletScreens;
    [SerializeField] List<GameObject> countryContent;
    [SerializeField] List<GameObject> regionSubtopics;
    [SerializeField] List<CanvasGroup> countryInfoPanels;
    [SerializeField] private List<CanvasGroup> infoPanelsForDisable;
    [SerializeField] private List<RenderTexture> releasableTextures;

    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine activeFade;

    public void NavToTabletPanel(int index)
    {
        foreach (var panel in tabletScreens)
            panel.gameObject.SetActive(false);
        ActivateClean(tabletScreens[index]);
    }

    public void DisableAllInfoPanels()
    {
        foreach (var panel in infoPanelsForDisable)
            panel.gameObject.SetActive(false);
    }

    public void NavToPreviousTabPanel()
    {
        int currentIndex = tabletScreens.FindIndex(panel => panel.gameObject.activeSelf);
        NavToTabletPanel(currentIndex - 1);
    }

    public void NavToCountry(int index)
    {
        foreach (var country in countryContent)
            country.gameObject.SetActive(false);
        ActivateClean(countryContent[index]);
    }

    public void NavToCountryWithFade(int index)
    {
        if (activeFade != null)
            StopCoroutine(activeFade);

        for (int i = 0; i < countryInfoPanels.Count; i++)
        {
            if (i != index)
                countryInfoPanels[i].alpha = 0f;
        }

        activeFade = StartCoroutine(FadeIn(countryInfoPanels[index]));
    }

    public void ToggleActive(GameObject target)
    {
        if (!target.activeSelf)
            ActivateClean(target);
        else
            target.SetActive(false);
    }

    private IEnumerator FadeIn(CanvasGroup group)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        group.alpha = 1f;
    }

    public void NavToPreviousCountry()
    {
        int currentIndex = countryContent.FindIndex(panel => panel.gameObject.activeSelf);
        NavToTabletPanel(currentIndex - 1);
    }

    public void NavToRegionSubtopic(int index)
    {
        foreach (var regionSubtopic in regionSubtopics)
            regionSubtopic.gameObject.SetActive(false);
        ActivateClean(regionSubtopics[index]);
    }

    private void ClearRenderTexture(RenderTexture rt)
    {
        rt.Release();
        RenderTexture.active = rt;
        GL.Clear(true, true, Color.black);
        RenderTexture.active = null;
    }

    private void ActivateClean(GameObject obj)
    {

        obj.SetActive(true);

        var vp = obj.GetComponentInChildren<VideoPlayer>();
        if (vp != null && vp.targetTexture != null && releasableTextures.Contains(vp.targetTexture))
            ClearRenderTexture(vp.targetTexture);
    }

    // FOR DEBUG ONLY
    public void NameOfButton(GameObject gameObject)
    {
        Debug.Log(gameObject.name);
    }

    // FOR DEBUG ONLY
    public void DebugLog()
    {
        Debug.Log("Clicked!!");
    }
}