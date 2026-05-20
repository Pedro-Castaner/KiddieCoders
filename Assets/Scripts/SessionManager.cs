using UnityEngine;

public enum Personaje { Cody, Loopy }

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance { get; private set; }
    public bool esProfesor { get; private set; }
    public Personaje personajeSeleccionado { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetProfesor() => esProfesor = true;
    public void SetPreEscolar() => esProfesor = false;
    public void ResetSession() => esProfesor = false;

    public void SetPersonaje(Personaje personaje)
    {
        personajeSeleccionado = personaje;
    }
}