using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectManager : MonoBehaviour
{
    public void SeleccionarCody()
    {
        SessionManager.Instance?.SetPersonaje(Personaje.Cody);
        SceneManager.LoadScene("Mundos");
    }

    public void SeleccionarLoopy()
    {
        SessionManager.Instance?.SetPersonaje(Personaje.Loopy);
        SceneManager.LoadScene("Mundos");
    }
}