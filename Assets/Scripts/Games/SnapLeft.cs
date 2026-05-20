using UnityEngine;

public class SnapToEdge : MonoBehaviour
{
    public enum ScreenEdge { Left, Right, Top, Bottom }

    [Header("Configuración")]
    public ScreenEdge edge = ScreenEdge.Left;

    [Tooltip("Distancia desde el borde en unidades de mundo")]
    public float offset = 15f;

    void Start()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("SnapToEdge: no se encontró la cámara principal.");
            return;
        }

        // Para cámara ortográfica usamos la distancia Z correcta
        float depth = cam.orthographic
            ? Mathf.Abs(cam.transform.position.z)
            : cam.nearClipPlane;

        // Convertimos viewport (0-1) a coordenadas de mundo
        Vector3 left = cam.ViewportToWorldPoint(new Vector3(0, 0.5f, depth));
        Vector3 right = cam.ViewportToWorldPoint(new Vector3(1, 0.5f, depth));
        Vector3 top = cam.ViewportToWorldPoint(new Vector3(0.5f, 1, depth));
        Vector3 bottom = cam.ViewportToWorldPoint(new Vector3(0.5f, 0, depth));

        Vector3 pos = transform.position;

        switch (edge)
        {
            case ScreenEdge.Left: pos.x = left.x + offset; break;
            case ScreenEdge.Right: pos.x = right.x - offset; break;
            case ScreenEdge.Top: pos.y = top.y - offset; break;
            case ScreenEdge.Bottom: pos.y = bottom.y + offset; break;
        }

        transform.position = pos;
    }
}