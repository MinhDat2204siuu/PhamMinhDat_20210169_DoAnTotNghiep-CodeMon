using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class BattleUnit : MonoBehaviour
{
   
    [SerializeField] bool isPlayerUnit;
    [SerializeField] BattleHud hud;
    public Monster Monster { get; set; }

    Image image;

    Vector3 originalPos;
    Color originalColor;
    public bool IsPlayerUnit
    {
        get { return isPlayerUnit; }
    }
    public BattleHud Hud
    {
        get { return hud; }
    }
    private void Awake()
    {
        image = GetComponent<Image>();
        originalPos = image.transform.localPosition;
        originalColor = image.color;
    }

    public void Setup(Monster monster)
    {
        Monster = monster;
        if (isPlayerUnit)
            image.sprite = Monster.Base.BackSprite;
        else
            image.sprite = Monster.Base.FrontSprite;

        hud.SetData(monster);
        image.color = originalColor;
        PlayEnterAnimation();
    }

    public void PlayEnterAnimation()
    {
        image.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);

        float offsetX = isPlayerUnit ? -500f : 500f;
        image.transform.localPosition = new Vector3(originalPos.x + offsetX, originalPos.y);

        Sequence sequence = DOTween.Sequence();
        sequence.Append(image.transform.DOLocalMoveX(originalPos.x, 1f));
        sequence.Join(image.DOFade(1f, 1f));
    }

    public void PlayAttackAnimation()
    {
        var sequence = DOTween.Sequence();

        if (isPlayerUnit)
            sequence.Append(image.transform.DOLocalMoveX(originalPos.x + 50f, 0.25f));
        else
            sequence.Append(image.transform.DOLocalMoveX(originalPos.x - 50f, 0.25f));

        sequence.Append(image.transform.DOLocalMoveX(originalPos.x, 0.25f));
    }

    public void PlayHitAnimation()
    {
        var sequence = DOTween.Sequence();

        sequence.Append(image.DOColor(Color.gray, 0.1f));
        sequence.Append(image.DOColor(originalColor, 0.1f));

       
    }

    public IEnumerator PlayFaintAnimation()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(image.transform.DOLocalMoveY(originalPos.y - 150f, 0.5f));
        sequence.Join(image.DOFade(0f, 0.5f));

        yield return sequence.WaitForCompletion();
    }
}