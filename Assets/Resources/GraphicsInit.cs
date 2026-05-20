using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class GraphicsInit : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Init()
    {
        // Fuerza limpieza del buffer antes del splash
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
    }
}