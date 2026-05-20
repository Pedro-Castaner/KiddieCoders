using UnityEngine;
using TMPro;
using DG.Tweening;

public class StarManager : MonoBehaviour
{
    private const string STARS_KEY = "stars";

    [Header("Referencias")]
    public TMP_Text counter;
    public GameObject star;
    public GameObject starAnim;

    void Start()
    {
        if (counter == null || star == null || starAnim == null)
        {
            Debug.LogWarning("StarManager: faltan referencias en el Inspector.");
            return;
        }

        StarCountAnim();
    }

    public void StarCountAnim()
    {
        starAnim.transform.DOScale(0.25f, 1f).OnComplete(GoToStar);
    }

    public void GoToStar()
    {
        starAnim.transform.DOMove(star.transform.position, 1f);
        starAnim.transform.DOScale(star.transform.localScale, 1f).OnComplete(CountStar);
    }

    public void CountStar()
    {
        int currentStars = PlayerPrefs.GetInt(STARS_KEY) + 1;
        PlayerPrefs.SetInt(STARS_KEY, currentStars);
        PlayerPrefs.Save();
        counter.text = currentStars.ToString();
        starAnim.SetActive(false);
    }
}