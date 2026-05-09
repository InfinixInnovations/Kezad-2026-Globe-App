using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageSlideshow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image displayImage;
    [SerializeField] private GameObject watchedObject;

    [Header("Images")]
    [SerializeField] private List<Texture2D> images;

    [Header("Settings")]
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private float fadeDuration = 0.5f;

    private CanvasGroup canvasGroup;
    private int currentIndex = 0;
    private Coroutine slideshowCoroutine;
    private bool wasActive = false;

    void Awake()
    {
        canvasGroup = watchedObject.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    void Update()
    {
        bool isActive = watchedObject.activeInHierarchy;

        if (isActive && !wasActive)
            StartSlideshow();
        else if (!isActive && wasActive)
            StopSlideshow();

        wasActive = isActive;
    }

    private void StartSlideshow()
    {
        if (images == null || images.Count == 0)
        {
            Debug.LogWarning("No images assigned.");
            return;
        }

        currentIndex = 0;
        slideshowCoroutine = StartCoroutine(RunSlideshow());
    }

    private void StopSlideshow()
    {
        if (slideshowCoroutine != null)
        {
            StopCoroutine(slideshowCoroutine);
            slideshowCoroutine = null;
        }

        StartCoroutine(FadeTo(0f));
    }

    private IEnumerator RunSlideshow()
    {
        while (true)
        {
            displayImage.sprite = ToSprite(images[currentIndex]);

            yield return StartCoroutine(FadeTo(1f));
            yield return new WaitForSeconds(displayDuration);
            yield return StartCoroutine(FadeTo(0f));

            currentIndex = (currentIndex + 1) % images.Count;
        }
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    private Sprite ToSprite(Texture2D texture)
    {
        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );
    }
}