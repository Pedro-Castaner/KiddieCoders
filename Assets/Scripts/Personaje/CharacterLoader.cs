using UnityEngine;

public class CharacterLoader : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject prefabCody;
    public GameObject prefabLoopy;

    void Start()
    {
        if (SessionManager.Instance == null)
        {
            Debug.LogWarning("CharacterLoader: SessionManager no encontrado.");
            return;
        }

        if (prefabCody == null || prefabLoopy == null)
        {
            Debug.LogWarning("CharacterLoader: faltan prefabs asignados en el Inspector.");
            return;
        }

        GameObject prefabSeleccionado = SessionManager.Instance.personajeSeleccionado == Personaje.Cody
            ? prefabCody
            : prefabLoopy;

        // Instancia como hijo de este GameObject y en posición local (0,0,0)
        GameObject instancia = Instantiate(prefabSeleccionado, transform);
        instancia.transform.localPosition = Vector3.zero;
        instancia.transform.localRotation = Quaternion.identity;
        instancia.transform.localScale = Vector3.one;
    }
}