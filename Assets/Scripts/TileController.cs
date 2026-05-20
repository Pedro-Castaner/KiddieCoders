using UnityEngine;

public class TileController : MonoBehaviour
{
    [HideInInspector] public bool _enable;

    private SpriteRenderer _spriteRenderer;
    private Sprite initialSprite;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        initialSprite = _spriteRenderer.sprite;
    }

    void Start()
    {
        _enable = true;
    }

    public void ClearTile()
    {
        _spriteRenderer.sprite = initialSprite;
        _enable = true;
    }
}