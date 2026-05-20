using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using UnityEngine.UI;

public class SelvaARController : MonoBehaviour
{
    // ══════════════════════════════════════════════
    //  CONFIGURACIÓN AR  (igual que antes)
    // ══════════════════════════════════════════════
    [Header("Configuración AR")]
    public GameObject selvaPrefab;
    public float escala = 1f;
    public Vector3 rotacion = new Vector3(-90f, 0f, 0f);
    public float enterrado = 0.3f;
    public float areaMinima = 0.5f;
    public float tiempoEspera = 3f;

    // ══════════════════════════════════════════════
    //  UI DE INSTRUCCIONES
    //  Arrastra los objetos desde el Inspector
    // ══════════════════════════════════════════════
    [Header("Panel de instrucciones")]
    [SerializeField] private CanvasGroup panelInstrucciones;

    [SerializeField] private TextMeshProUGUI textoTitulo;
    [SerializeField] private TextMeshProUGUI textoDescripcion;
    [SerializeField] private TextMeshProUGUI textoPaso;       // "Paso X de 3"

    [SerializeField] private Slider barraProgreso;

    [SerializeField] private GameObject iconoEscaneo;         // Objeto animado (rota, pulsa)
    [SerializeField] private GameObject iconoListo;           // Ícono estático de check / éxito

    [Header("Overlay de éxito")]
    [SerializeField] private CanvasGroup overlayExito;        // Panel verde "¡Listo!"
    [SerializeField] private TextMeshProUGUI textoExito;

    [Header("Barra de cuenta regresiva")]
    [SerializeField] private Slider barraConteo;              // Slider que se llena durante tiempoEspera
    [SerializeField] private TextMeshProUGUI textoConteo;     // "Colocando en X s..."

    [Header("Tiempos UI")]
    [SerializeField] private float duracionFade = 0.3f;
    [SerializeField] private float duracionExito = 2.5f;

    // ══════════════════════════════════════════════
    //  TEXTOS POR ESTADO  (editables en Inspector)
    // ══════════════════════════════════════════════
    [Header("Textos — Escaneo")]
    [SerializeField] private string tituloEscaneo = "Apunta al suelo";
    [SerializeField, TextArea]
    private string descEscaneo = "Mueve lentamente el dispositivo hacia el suelo o una superficie plana.";

    [Header("Textos — Plano detectado")]
    [SerializeField] private string tituloDetectado = "Superficie detectada";
    [SerializeField, TextArea]
    private string descDetectado = "Mantén el dispositivo quieto mientras se analiza la superficie…";

    [Header("Textos — Colocando")]
    [SerializeField] private string tituloColocando = "Preparando la escena";
    [SerializeField, TextArea]
    private string descColocando = "Buscando la mejor superficie disponible para colocar el modelo.";

    [Header("Textos — Colocado")]
    [SerializeField] private string tituloColocado = "¡Escena lista!";
    [SerializeField, TextArea]
    private string descColocado = "El modelo fue colocado correctamente en la superficie detectada.";

    [SerializeField] private string mensajeExito = "¡Listo!";

    // ══════════════════════════════════════════════
    //  ESTADO INTERNO
    // ══════════════════════════════════════════════
    private ARPlaneManager planeManager;
    private GameObject selvaInstancia;
    private bool selvaColocada = false;
    private float tiempoDeteccion = 0f;
    private bool primerPlanoDetectado = false;

    private Coroutine coroutineFade;

    // ══════════════════════════════════════════════
    //  INICIO
    // ══════════════════════════════════════════════
    void Start()
    {
        planeManager = FindObjectOfType<ARPlaneManager>();

        if (planeManager == null)
        {
            Debug.LogError("No se encontró ARPlaneManager");
            return;
        }

        planeManager.planesChanged += OnPlanesChanged;

        // Estado inicial
        MostrarEstadoEscaneo();
        InicializarUI();
    }

    // ══════════════════════════════════════════════
    //  UPDATE  (lógica AR original + barra de conteo)
    // ══════════════════════════════════════════════
    void Update()
    {
        if (primerPlanoDetectado && !selvaColocada)
        {
            tiempoDeteccion += Time.deltaTime;

            // ── Actualizar barra de cuenta regresiva ──
            ActualizarBarraConteo(tiempoDeteccion / tiempoEspera);

            if (tiempoDeteccion >= tiempoEspera)
            {
                // Transición a "Colocando" antes de buscar plano
                MostrarEstadoColocando();
                BuscarMejorPlano();
            }
        }
    }

    // ══════════════════════════════════════════════
    //  EVENTOS AR  (igual que antes + notificación UI)
    // ══════════════════════════════════════════════
    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        if (selvaColocada) return;

        if (!primerPlanoDetectado && args.added.Count > 0)
        {
            primerPlanoDetectado = true;
            Debug.Log("Primer plano detectado, esperando " + tiempoEspera + " segundos...");

            // ── NOTIFICAR UI ──
            MostrarEstadoDetectado();
        }
    }

    // ══════════════════════════════════════════════
    //  LÓGICA AR  (sin cambios respecto a tu original)
    // ══════════════════════════════════════════════
    void BuscarMejorPlano()
    {
        ARPlane mejorPlano = null;
        float areaMayor = 0f;

        foreach (ARPlane plane in planeManager.trackables)
        {
            if (plane.alignment == PlaneAlignment.HorizontalUp)
            {
                float area = plane.size.x * plane.size.y;
                if (area > areaMayor && area >= areaMinima)
                {
                    areaMayor = area;
                    mejorPlano = plane;
                }
            }
        }

        if (mejorPlano != null)
        {
            Debug.Log("Colocando selva en plano de área: " + areaMayor);
            ColocarSelva(mejorPlano);
        }
        else
        {
            // Reintentar
            tiempoDeteccion = 0f;
            Debug.Log("No hay plano suficientemente grande, reintentando...");
            // Volver a estado "detectado" para que el conteo se vea restablecido
            MostrarEstadoDetectado();
        }
    }

    void ColocarSelva(ARPlane plano)
    {
        Vector3 posicion = plano.center;
        posicion.y -= enterrado;

        if (selvaInstancia == null)
        {
            selvaInstancia = Instantiate(selvaPrefab, posicion, Quaternion.Euler(rotacion));
            selvaInstancia.transform.localScale = Vector3.one * escala;
            Debug.Log("Selva instanciada en: " + posicion);
        }
        else
        {
            selvaInstancia.transform.position = posicion;
        }

        selvaColocada = true;
        OcultarPlanos();

        // ── NOTIFICAR UI ──
        StartCoroutine(MostrarExitoYOcultar());
    }

    void OcultarPlanos()
    {
        foreach (ARPlane plane in planeManager.trackables)
            plane.gameObject.SetActive(false);

        planeManager.enabled = false;
    }

    void OnDestroy()
    {
        if (planeManager != null)
            planeManager.planesChanged -= OnPlanesChanged;
    }

    // ══════════════════════════════════════════════
    //  CONTROL DE ESTADOS DE UI
    // ══════════════════════════════════════════════

    /// Paso 1 — Apunta al suelo
    void MostrarEstadoEscaneo()
    {
        SetTextos(tituloEscaneo, descEscaneo, "Paso 1 de 3", 0.05f);
        SetIconos(escaneoActivo: true);
        MostrarBarraConteo(false);
        FadePanel(1f);
    }

    /// Paso 2 — Plano detectado, conteo regresivo
    void MostrarEstadoDetectado()
    {
        SetTextos(tituloDetectado, descDetectado, "Paso 2 de 3", 0.45f);
        SetIconos(escaneoActivo: true);   // sigue animando mientras espera
        MostrarBarraConteo(true);
        FadePanel(1f);
    }

    /// Paso 3 — Buscando y colocando
    void MostrarEstadoColocando()
    {
        SetTextos(tituloColocando, descColocando, "Paso 3 de 3", 0.75f);
        SetIconos(escaneoActivo: false);
        MostrarBarraConteo(false);
        FadePanel(1f);
    }

    // ══════════════════════════════════════════════
    //  OVERLAY DE ÉXITO
    // ══════════════════════════════════════════════
    IEnumerator MostrarExitoYOcultar()
    {
        // Actualizar panel al 100%
        SetTextos(tituloColocado, descColocado, "Paso 3 de 3", 1f);
        SetIconos(escaneoActivo: false, exitoActivo: true);

        // Mostrar overlay de éxito
        if (overlayExito != null)
        {
            if (textoExito != null) textoExito.text = mensajeExito;
            overlayExito.gameObject.SetActive(true);
            yield return StartCoroutine(FadeCanvasGroup(overlayExito, 0f, 1f));
        }

        yield return new WaitForSeconds(duracionExito);

        // Ocultar todo
        yield return StartCoroutine(FadeCanvasGroup(overlayExito, 1f, 0f));
        yield return StartCoroutine(FadeCanvasGroup(panelInstrucciones, panelInstrucciones.alpha, 0f));

        if (overlayExito != null) overlayExito.gameObject.SetActive(false);
        if (panelInstrucciones != null) panelInstrucciones.gameObject.SetActive(false);
    }

    // ══════════════════════════════════════════════
    //  HELPERS DE UI
    // ══════════════════════════════════════════════
    void InicializarUI()
    {
        if (overlayExito != null)
        {
            overlayExito.alpha = 0f;
            overlayExito.gameObject.SetActive(false);
        }
        if (barraConteo != null) barraConteo.value = 0f;
    }

    void SetTextos(string titulo, string desc, string paso, float progreso)
    {
        if (textoTitulo != null) textoTitulo.text = titulo;
        if (textoDescripcion != null) textoDescripcion.text = desc;
        if (textoPaso != null) textoPaso.text = paso;
        if (barraProgreso != null) barraProgreso.value = progreso;
    }

    void SetIconos(bool escaneoActivo, bool exitoActivo = false)
    {
        if (iconoEscaneo != null) iconoEscaneo.SetActive(escaneoActivo);
        if (iconoListo != null) iconoListo.SetActive(exitoActivo);
    }

    void MostrarBarraConteo(bool visible)
    {
        if (barraConteo != null) barraConteo.gameObject.SetActive(visible);
        if (textoConteo != null) textoConteo.gameObject.SetActive(visible);
        if (visible && barraConteo != null) barraConteo.value = 0f;
    }

    void ActualizarBarraConteo(float t)
    {
        float valorClamped = Mathf.Clamp01(t);
        if (barraConteo != null) barraConteo.value = valorClamped;
        if (textoConteo != null)
        {
            float restante = Mathf.Max(0f, tiempoEspera - tiempoDeteccion);
            textoConteo.text = $"Analizando superficie… {restante:F1}s";
        }
    }

    void FadePanel(float target)
    {
        if (panelInstrucciones == null) return;
        if (coroutineFade != null) StopCoroutine(coroutineFade);
        coroutineFade = StartCoroutine(
            FadeCanvasGroup(panelInstrucciones, panelInstrucciones.alpha, target)
        );
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float desde, float hasta)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.alpha = desde;
        while (t < duracionFade)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(desde, hasta, t / duracionFade);
            yield return null;
        }
        cg.alpha = hasta;
    }
}
