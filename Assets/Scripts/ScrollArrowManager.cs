using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScrollArrowManager : MonoBehaviour
{
    public ScrollRect myScrollRect;

    [Header("Flechas")]
    public GameObject arrowLeft;
    public GameObject arrowRight;

    [Range(0f, 1f)]
    public float arrowThreshold = 0.3f;

    void Start()
    {
        if (myScrollRect == null || arrowLeft == null || arrowRight == null)
        {
            Debug.LogWarning("ScrollArrowManager: faltan referencias en el Inspector.");
            return;
        }

        arrowLeft.SetActive(false);
        arrowRight.SetActive(false);
        myScrollRect.onValueChanged.AddListener(OnScrollValueChanged);
        StartCoroutine(InitArrows());
    }

    private IEnumerator InitArrows()
    {
        yield return null;
        UpdateArrows(myScrollRect.horizontalNormalizedPosition);
    }

    void OnDestroy()
    {
        if (myScrollRect != null)
            myScrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
    }

    private void OnScrollValueChanged(Vector2 value)
    {
        UpdateArrows(value.x);
    }

    private void UpdateArrows(float horizontalPosition)
    {
        arrowLeft.SetActive(horizontalPosition >= (1f - arrowThreshold));
        arrowRight.SetActive(horizontalPosition <= arrowThreshold);
    }
}