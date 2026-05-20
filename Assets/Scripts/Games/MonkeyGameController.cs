using UnityEngine;
using DG.Tweening;
using System.Collections;

public class MonkeyGameController : MonoBehaviour
{
    public static MonkeyGameController Instance;

    [Header("Secuencia")]
    private readonly string[] secuenciaBase = { "Sujetar", "Amarrar", "Saltar", "Caminar" };
    private string[] actionsOrden;
    public int actionNumber;

    [Header("Referencias")]
    public GameObject fail;
    public GameObject kid;
    public GameObject actionTile;
    public GameObject winCanvas;

    [Header("Posiciones de salto - Origen (Árboles)")]
    public Transform saltoOrigen1;
    public Transform saltoOrigen2;
    public Transform saltoOrigen3;

    [Header("Posiciones de salto - Destino (Obstáculos)")]
    public Transform saltoDestino1;
    public Transform saltoDestino2;
    public Transform saltoDestino3;

    [Header("Posiciones de caminar - Destino (Árboles siguientes)")]
    public Transform posArbol2;
    public Transform posArbol3;
    public Transform posFinal;

    [Header("Cámara")]
    public Transform camara;

    [Header("Velocidad")]
    public float velocidadCaminar = 3f;
    public float velocidadSalto = 1f;

    [Header("Salto")]
    public float alturaArco = 3f;

    private Animator kidAnimator;
    private TileController actionTileController;

    private const string ANIM_WALK = "Caminar";
    private const string ANIM_SUJETAR = "AgarrarLiana";
    private const string ANIM_AMARRAR = "AmarrarLiana";
    private const string ANIM_SALTAR = "Saltar";
    private const string ANIM_NONONO = "NoNoNo";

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
        actionsOrden = new string[12];
        for (int i = 0; i < 3; i++)
        {
            actionsOrden[i * 4 + 0] = secuenciaBase[0]; // Sujetar
            actionsOrden[i * 4 + 1] = secuenciaBase[1]; // Amarrar
            actionsOrden[i * 4 + 2] = secuenciaBase[2]; // Saltar
            actionsOrden[i * 4 + 3] = secuenciaBase[3]; // Caminar
        }

        actionNumber = 0;

        if (actionTile != null)
            actionTileController = actionTile.GetComponent<TileController>();

        StartCoroutine(InitKidAnimator());
    }

    private IEnumerator InitKidAnimator()
    {
        yield return null;
        if (kid != null)
            kidAnimator = kid.GetComponentInChildren<Animator>();
        if (kidAnimator == null)
            Debug.LogWarning("MonkeyGameController: no se encontró Animator en kid.");
    }

    private Animator GetKidAnimator()
    {
        if (kidAnimator != null) return kidAnimator;
        if (kid != null)
            kidAnimator = kid.GetComponentInChildren<Animator>();
        return kidAnimator;
    }

    public string GetCurrentAction()
    {
        return actionsOrden[actionNumber];
    }

    public void NextAction()
    {
        actionNumber++;

        int iteracion = (actionNumber - 1) / 4;
        int accionEnIteracion = (actionNumber - 1) % 4;

        switch (accionEnIteracion)
        {
            case 0: // Sujetar
                GetKidAnimator()?.SetTrigger(ANIM_SUJETAR);
                actionTileController?.ClearTile();
                break;

            case 1: // Amarrar
                GetKidAnimator()?.SetTrigger(ANIM_AMARRAR);
                actionTileController?.ClearTile();
                break;

            case 2: // Saltar en arco
                GetKidAnimator()?.SetTrigger(ANIM_SALTAR);
                StartCoroutine(SaltarEnArco(iteracion));
                break;

            case 3: // Caminar al siguiente árbol
                StartCoroutine(CaminarAlSiguiente(iteracion));
                break;
        }

        if (actionNumber >= actionsOrden.Length)
        {
            StartCoroutine(Final());
        }
    }

    private IEnumerator SaltarEnArco(int iteracion)
    {
        yield return new WaitForSeconds(0.3f);

        Transform origen = iteracion == 0 ? saltoOrigen1 :
                           iteracion == 1 ? saltoOrigen2 : saltoOrigen3;

        Transform destino = iteracion == 0 ? saltoDestino1 :
                            iteracion == 1 ? saltoDestino2 : saltoDestino3;

        if (origen == null || destino == null)
        {
            Debug.LogWarning("MonkeyGameController: faltan referencias de salto.");
            yield break;
        }

        float camaraXInicial = camara.position.x;
        float camaraXFinal = destino.position.x;
        float kidXLocalInicial = kid.transform.localPosition.x;
        float alturaInicial = kid.transform.localPosition.y;

        // Posición local X que queremos que tenga el personaje al llegar
        // Se calcula como la diferencia entre destino y la cámara final
        float kidXLocalFinal = destino.position.x - camaraXFinal;

        // Cámara se mueve en X
        camara.DOMove(new Vector3(camaraXFinal,
                                   camara.position.y,
                                   camara.position.z), velocidadSalto);

        float tiempo = 0f;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / velocidadSalto;
            tiempo = Mathf.Clamp01(tiempo);

            // Arco en Y
            float y = alturaInicial + alturaArco * Mathf.Sin(tiempo * Mathf.PI);

            // Interpolación en X local para que llegue exactamente al punto
            float x = Mathf.Lerp(kidXLocalInicial, kidXLocalFinal, tiempo);

            kid.transform.localPosition = new Vector3(x, y, kid.transform.localPosition.z);
            yield return null;
        }

        // Fuerza la posición final exacta
        kid.transform.localPosition = new Vector3(kidXLocalFinal,
                                                   alturaInicial,
                                                   kid.transform.localPosition.z);

        actionTileController?.ClearTile();
    }

    private IEnumerator CaminarAlSiguiente(int iteracion)
    {
        yield return new WaitForSeconds(0.2f);

        Transform destino = iteracion == 0 ? posArbol2 :
                            iteracion == 1 ? posArbol3 : posFinal;

        if (destino == null)
        {
            Debug.LogWarning("MonkeyGameController: falta posición de destino al caminar.");
            yield break;
        }

        GetKidAnimator()?.SetBool(ANIM_WALK, true);

        // Solo mueve la cámara en X
        camara.DOMove(new Vector3(destino.position.x,
                                   camara.position.y,
                                   camara.position.z), velocidadCaminar)
              .OnComplete(() =>
              {
                  GetKidAnimator()?.SetBool(ANIM_WALK, false);
                  actionTileController?.ClearTile();
              });

        yield return new WaitForSeconds(velocidadCaminar);
    }

    private IEnumerator Final()
    {
        yield return new WaitForSeconds(0.2f);

        GetKidAnimator()?.SetBool(ANIM_WALK, true);

        camara.DOMove(new Vector3(posFinal.position.x,
                                   camara.position.y,
                                   camara.position.z), velocidadCaminar)
              .OnComplete(() =>
              {
                  GetKidAnimator()?.SetBool(ANIM_WALK, false);
                  winCanvas.SetActive(true);
              });

        yield return null;
    }

    public void MostrarFail()
    {
        fail.SetActive(true);
        GetKidAnimator()?.SetTrigger(ANIM_NONONO);
    }

    public void IniciarJuego()
    {
        actionTileController?.ClearTile();
    }
}