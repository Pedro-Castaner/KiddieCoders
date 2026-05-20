using UnityEngine;
using DG.Tweening;

public class Fail : MonoBehaviour
{
    private Transform _transform;

    void Awake()
    {
        _transform = GetComponent<Transform>();
    }

    void OnEnable()
    {
        _transform.DOShakeScale(1f, 5f).OnComplete(Disable);
    }

    void Disable()
    {
        gameObject.SetActive(false);
    }
}