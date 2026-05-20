using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoIntroController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject skipButton;

    void Start()
    {
        if (videoPlayer == null)
        {
            Debug.LogWarning("VideoIntroController: falta asignar el VideoPlayer.");
            return;
        }

        skipButton.SetActive(false);
        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.Play();
    }

    void Update()
    {
        if (!skipButton.activeSelf)
        {
            if (Input.anyKeyDown || Input.touchCount > 0)
                skipButton.SetActive(true);
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        CargarEscenaSiguiente();
    }

    public void SkipVideo()
    {
        CargarEscenaSiguiente();
    }

    private void CargarEscenaSiguiente()
    {
        if (SessionManager.Instance != null && SessionManager.Instance.esProfesor)
            SceneManager.LoadScene("CharacterSelect");
        else
            SceneManager.LoadScene("CharacterSelect");
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }
}