using UnityEngine;
using UnityEngine.Video;

public class Video_Sequencer : MonoBehaviour
{
    [SerializeField] private VideoClip introClip;
    [SerializeField] private VideoClip mainClip;

    [SerializeField] private bool loopMainVideo = true;

    [SerializeField] VideoPlayer videoPlayer;

    private void OnEnable()
    {
        PlayIntro();
    }

    private void OnDisable()
    {
        videoPlayer.loopPointReached -= OnIntroFinished;
        videoPlayer.Stop();
    }

    private void PlayIntro()
    {
        if (introClip != null)
        {
            videoPlayer.clip = introClip;
            videoPlayer.isLooping = false;
            videoPlayer.loopPointReached += OnIntroFinished;
            videoPlayer.Play();
        }
        else
        {
            Debug.LogWarning("No intro clip assigned — skipping to main.");
            PlayMain();
            return;
        }
    }

    private void OnIntroFinished(VideoPlayer _)
    {
        videoPlayer.loopPointReached -= OnIntroFinished;
        PlayMain();
    }

    private void PlayMain()
    {
        if (mainClip != null)
        {
            videoPlayer.clip = mainClip;
            videoPlayer.isLooping = loopMainVideo;
            videoPlayer.Play();
        }
        else
        {
            Debug.LogWarning("No main clip assigned.");
            return;
        }
    }
}
