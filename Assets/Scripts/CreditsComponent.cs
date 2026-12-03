using UnityEngine;
using DG.Tweening;

public class CreditsComponent : MonoBehaviour
{
    [SerializeField] RectTransform Credits;
    Vector2 FirstPos = new Vector2(770, -1700);
    Vector2 LastPos = new Vector2(770,1700);
    const float SPEED = 30f;
    void OnEnable()
    {
        Credits.anchoredPosition = FirstPos;
        Credits.DOAnchorPos(LastPos, SPEED).SetEase(Ease.Linear).OnComplete(() =>
        {
            UIManager.i.OnMenu();
        });
    }
    void OnDisable()
    {
        Credits.DOKill();
        Credits.anchoredPosition = FirstPos;
    }
}
