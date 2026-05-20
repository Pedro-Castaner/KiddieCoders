using UnityEngine;
using DG.Tweening;
using System.Collections;

public class BatGameController : MonoBehaviour
{
    public static BatGameController Instance;

    [Header("Tiempo")]
    public float tiempoTotal;
    private float tiempoRestante;

    [Header("Referencias")]
    public string correctAction;
    public GameObject fail, kid, actionTile;
    public GameObject posInicial, posFinal;
    public GameObject winCanvas, failCanvas;
    public GameObject batGroup;

    [Header("Estado")]
    public bool starCount;

    private bool batToKid;
    private bool gameOver;
    private TileController actionTileController;
    private Animator kidAnimator;
    private GameObject _light;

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
        tiempoRestante = tiempoTotal;

        if (actionTile != null)
            actionTileController = actionTile.GetComponent<TileController>();

        if (actionTileController == null)
            Debug.LogWarning("BatGameController: no se encontró TileController en actionTile.");

        StartCoroutine(InitKidComponents());
    }

    private IEnumerator InitKidComponents()
    {
        yield return null;

        if (kid != null)
        {
            kidAnimator = kid.GetComponentInChildren<Animator>();

            Transform lightTransform = kid.transform.Find("Luz");
            if (lightTransform == null)
            {
                GameObject[] lights = GameObject.FindGameObjectsWithTag("Linterna");
                if (lights.Length > 0)
                    _light = lights[0];
            }
            else
            {
                _light = lightTransform.gameObject;
            }

            _light?.SetActive(false);
        }

        if (kidAnimator == null)
            Debug.LogWarning("BatGameController: no se encontró Animator en kid.");

        if (_light == null)
            Debug.LogWarning("BatGameController: no se encontró la luz en el personaje.");

        // NO arranca el juego aquí, espera a que cierren las instrucciones
    }

    private Animator GetKidAnimator()
    {
        if (kidAnimator != null) return kidAnimator;
        if (kid != null)
            kidAnimator = kid.GetComponentInChildren<Animator>();
        return kidAnimator;
    }

    void Update()
    {
        if (gameOver) return;
        if (starCount)
            tiempoRestante -= Time.deltaTime;
        if (tiempoRestante <= 0)
            Final();
    }
    public void IniciarJuego()
    {
        starCount = true;
        BatToKid();
    }

    public void BatToKid()
    {
        batToKid = true;
        batGroup.transform.DOMove(posFinal.transform.position, 7f).OnComplete(Fail);
    }

    public void FlashLight()
    {
        _light?.SetActive(true);
        batGroup.transform.DOKill();
        batGroup.transform.DOMove(posInicial.transform.position, 5f)
                .OnComplete(ClearTile);
        batToKid = false;
    }

    public void Final()
    {
        if (gameOver) return;
        gameOver = true;

        batGroup.transform.DOKill();
        starCount = false;
        batToKid = false;
        _light?.SetActive(true);
        winCanvas.SetActive(true);
    }

    public void Fail()
    {
        if (gameOver) return;
        gameOver = true;

        batGroup.transform.DOKill();
        batToKid = false;
        _light?.SetActive(false);
        starCount = false;
        failCanvas.SetActive(true);
    }

    public void ClearTile()
    {
        starCount = true;
        batToKid = true;
        BatToKid();
        _light?.SetActive(false);
        actionTileController?.ClearTile();
    }
}