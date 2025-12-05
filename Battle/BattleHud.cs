using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleHud: MonoBehaviour
{
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text levelText;
    [SerializeField] HPBar hpBar;
    Monster _monster;
    public void SetData(Monster monster)
    {
        _monster = monster;
        nameText.text=monster.Base.Name;
        levelText.text = "lv" + monster.Level;
        hpBar.SetHP((float)monster.HP / monster.MaxHp);
    }

    public IEnumerator UpdateHP()
    {
        yield return hpBar.SetHPSmooth((float)_monster.HP / _monster.MaxHp);

    }
}

