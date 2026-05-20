using System.Collections.Generic;
using UnityEngine;

public class RandomGameController : MonoBehaviour
{
    public static RandomGameController Instance;

    [Header("Tiempo")]
    public float minTime, maxTime;

    [Header("Canvas")]
    public List<Canvas> _canvas;

    private int selectedNumberCanvas;
    private bool isCanvasActive = false;
    private float nextActivationTime;
    private Canvas activeCanvas;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        SetNextActivationTime();
    }

    void Update()
    {
        if (!isCanvasActive && Time.time >= nextActivationTime)
        {
            ActivateRandomCanvas();
        }
    }

    private void SetNextActivationTime()
    {
        nextActivationTime = Time.time + Random.Range(minTime, maxTime);
    }

    private void ActivateRandomCanvas()
    {
        if (_canvas == null || _canvas.Count == 0)
        {
            Debug.LogWarning("No hay canvas disponibles en RandomGameController.");
            return;
        }

        int randomIndex = Random.Range(0, _canvas.Count);
        Canvas selectedCanvas = _canvas[randomIndex];
        selectedNumberCanvas = randomIndex;

        selectedCanvas.gameObject.SetActive(true);
        activeCanvas = selectedCanvas;
        isCanvasActive = true;
    }

    public void CloseCanvas()
    {
        if (activeCanvas == null || !activeCanvas.gameObject.activeSelf) return;

        activeCanvas.gameObject.SetActive(false);
        _canvas.Remove(activeCanvas); // Elimina de la lista (intencional: cada canvas se usa una vez)
        activeCanvas = null;
        isCanvasActive = false;
        SetNextActivationTime();
    }
}