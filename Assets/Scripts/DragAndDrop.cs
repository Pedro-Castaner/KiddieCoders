using UnityEngine;
using UnityEngine.Events;

public class DragAndDrop : MonoBehaviour
{
    [Header("Referencias")]
    public Collider2D _collider;
    public UnityEvent CorrectEvent, IncorrectEvent;

    [Header("Acción")]
    public string action;

    private Sprite actionSprite;
    private GameObject tile;
    private SpriteRenderer tileSprite;
    private Vector3 initialPos;
    private bool isDragging = false;
    private bool onTile = false;
    private Vector2 offset;
    private Camera mainCamera;

    void Start()
    {
        _collider = GetComponent<Collider2D>();
        initialPos = transform.localPosition;
        actionSprite = GetComponent<SpriteRenderer>().sprite;
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (isDragging)
        {
            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePosition.x + offset.x, mousePosition.y + offset.y, transform.position.z);
        }
    }

    private void OnMouseDown()
    {
        isDragging = true;
        offset = transform.position - mainCamera.ScreenToWorldPoint(Input.mousePosition);
    }

    private void OnMouseUp()
    {
        isDragging = false;
        EndTouch();
    }

    void EndTouch()
    {
        if (!onTile || tile == null)
        {
            IncorrectEvent.Invoke();
            transform.localPosition = initialPos;
            return;
        }

        TileController tileController = tile.GetComponent<TileController>();

        if (tileController == null || !tileController._enable)
        {
            transform.localPosition = initialPos;
            return;
        }

        // Colocar sprite en el tile
        tileSprite.sprite = actionSprite;
        tileController._enable = false;

        if (action == ActionGameController.Instance.actionsOrden[ActionGameController.Instance.actionNumber])
        {
            CorrectEvent.Invoke();
            ActionGameController.Instance.NextAction();
        }
        else
        {
            ActionGameController.Instance.fail.SetActive(true);
            ActionGameController.Instance.kid
                               .GetComponentInChildren<Animator>()?.SetTrigger("NoNoNo");
            tileController.ClearTile();
        }

        transform.localPosition = initialPos;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("ActionTile"))
        {
            tile = collision.gameObject;
            tileSprite = collision.GetComponent<SpriteRenderer>();
            onTile = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("ActionTile"))
        {
            tileSprite = null;
            onTile = false;
        }
    }
}