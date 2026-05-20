using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public GameObject canvasPreescolar;
    public GameObject canvasProfesores;

    void Start()
    {
        if (canvasPreescolar != null) canvasPreescolar.SetActive(false);
        if (canvasProfesores != null) canvasProfesores.SetActive(false);
        ActiveCanvas();
    }

    public void ActiveCanvas()
    {
        if (SessionManager.Instance == null)
        {
            Debug.LogWarning("SessionManager no encontrado. No se puede activar el canvas correcto.");
            return;
        }

        bool esProfesor = SessionManager.Instance.esProfesor;

        if (canvasProfesores != null) canvasProfesores.SetActive(esProfesor);
        if (canvasPreescolar != null) canvasPreescolar.SetActive(!esProfesor);
    }
}