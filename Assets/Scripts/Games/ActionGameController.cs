using UnityEngine;
using DG.Tweening;

public class ActionGameController : MonoBehaviour
{
    public static ActionGameController Instance;

    [Header("Secuencia")]
    public string[] actionsOrden;
    public int actionNumber;

    [Header("Referencias")]
    public GameObject fail;
    public GameObject kid;
    public GameObject actionTile;
    public GameObject posFinal;
    public GameObject winCanvas;

    [Header("Animación")]
    public bool scaleFinalAnim;

    private Animator kidAnimator;
    private TileController actionTileController;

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
        
        if (kid != null)
            kidAnimator = kid.GetComponentInChildren<Animator>();

        if (actionTile != null)
            actionTileController = actionTile.GetComponent<TileController>();

        if (kidAnimator == null)
            Debug.LogWarning("ActionGameController: no se encontró Animator en kid.");

        if (actionTileController == null)
            Debug.LogWarning("ActionGameController: no se encontró TileController en actionTile.");
    }

    public void NextAction()
    {
        actionNumber++;

        if (actionNumber >= actionsOrden.Length)
        {
            SetWalking(true);

            if (scaleFinalAnim)
                kid.transform.DOScale(8f, 5f);

            kid.transform.DOMove(posFinal.transform.position, 5f).OnComplete(Final);
        }
        else
        {
            SetWalking(true);
            transform.DOMoveX(transform.position.x + 100, 5f).OnComplete(StopKid);
        }
    }

    public void Final()
    {
        SetWalking(false);
        winCanvas.SetActive(true);
    }

    public void StopKid()
    {
        SetWalking(false);
        actionTileController?.ClearTile();
    }

    private void SetWalking(bool state)
    {
        kidAnimator?.SetBool("Caminar", state);
    }
}