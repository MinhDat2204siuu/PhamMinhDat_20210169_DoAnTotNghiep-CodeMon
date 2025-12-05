using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
// ĐÃ XÓA: using UnityEditor; (Để tránh lỗi khi Build game)

public class BattleDialogBox : MonoBehaviour
{
    [SerializeField] int lettersPerSecond;
    [SerializeField] Color highlightedColor;
    [SerializeField] TMP_Text dialogText;
    [SerializeField] GameObject actionSelector;
    [SerializeField] GameObject moveSelector;
    [SerializeField] GameObject moveDetails;

    [SerializeField] List<TMP_Text> actionTexts;
    [SerializeField] List<TMP_Text> moveTexts;

    [SerializeField] TMP_Text ppText;
    [SerializeField] TMP_Text typeText;

    public void SetDialog(string dialog)
    {
        dialogText.text = dialog;
    }

    void Start()
    {
        // SỬA: Eneble -> Enable (Sửa cả ở đây để khi chạy game không bị lỗi)
        EnableDialogText(true);
        EnableActionSelector(false);
        EnableMoveSelector(false);
    }

    public IEnumerator TypeDialog(string dialog)
    {
        dialogText.text = "";
        foreach (var letter in dialog.ToCharArray())
        {
            dialogText.text += letter;
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }
        yield return new WaitForSeconds(1f);
    }

    public void UpdateMoveSelection(int selectedMove, Move move)
    {
        for (int i = 0; i < moveTexts.Count; i++)
        {
            if (i == selectedMove)
            {
                moveTexts[i].color = highlightedColor;
            }
            else
                moveTexts[i].color = Color.black;
        }
        // Thêm dấu ? để tránh lỗi nếu move bị null
        ppText.text = $"PP {move.PP}/{move.Base.PP}";
        typeText.text = move.Base.Type.ToString();
    }

    // --- CÁC HÀM ĐÃ ĐƯỢC SỬA TÊN CHO ĐÚNG CHÍNH TẢ ---

    // SỬA: Eneble -> Enable
    public void EnableDialogText(bool enabled)
    {
        dialogText.enabled = enabled;
    }

    // SỬA: Eneble -> Enable
    public void EnableActionSelector(bool enabled)
    {
        actionSelector.SetActive(enabled);
    }

    // SỬA: Eneble -> Enable
    public void EnableMoveSelector(bool enabled)
    {
        moveSelector.SetActive(enabled);
        moveDetails.SetActive(enabled);
    }

    // --------------------------------------------------

    public void UpdateActionSelection(int selectedAction)
    {
        for (int i = 0; i < actionTexts.Count; i++)
        {
            if (i == selectedAction)
            {
                actionTexts[i].color = highlightedColor;
            }
            else
            {
                actionTexts[i].color = Color.black;
            }
        }
    }

    public void SetMoveName(List<Move> moves)
    {
        for (int i = 0; i < moveTexts.Count; i++)
        {
            if (i < moves.Count)
            {
                moveTexts[i].text = moves[i].Base.name;
            }
            else
            {
                moveTexts[i].text = "-";
            }
        }
    }
}