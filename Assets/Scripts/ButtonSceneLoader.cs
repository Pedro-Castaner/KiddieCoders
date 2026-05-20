using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonSceneLoader : MonoBehaviour
{
    public string[] minigameNames;

    public void SceneLoad(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void SeleccionarProfesor()
    {
        if (SessionManager.Instance != null)
            SessionManager.Instance.SetProfesor();

        SceneManager.LoadScene("VideoIntro");
    }

    public void SeleccionarPreEscolar()
    {
        if (SessionManager.Instance != null)
            SessionManager.Instance.SetPreEscolar();

        SceneManager.LoadScene("VideoIntro");
    }

    public void BackToMenu()
    {
        if (SessionManager.Instance != null)
        {
            SceneManager.LoadScene(SessionManager.Instance.esProfesor ? "Profesores" : "Preescolar");
        }
        else
        {
            Debug.LogWarning("SessionManager no encontrado. Volviendo al menú principal.");
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void LoadRandomMinigame()
    {
        if (minigameNames == null || minigameNames.Length == 0)
        {
            Debug.LogWarning("No hay minijuegos asignados en ButtonSceneLoader.");
            return;
        }
        SceneManager.LoadScene(minigameNames[Random.Range(0, minigameNames.Length)]);
    }
}