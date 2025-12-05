using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Monster
{
    [SerializeField] MonsterBase _base;
    [SerializeField] int level;

    public MonsterBase Base
    {
        get { return _base; }
    }

    public int Level
    {
        get { return level; }
    }

    public List<Move> Moves { get; set; }
    public int HP { get; set; }

    public void Init()
    {
        HP = MaxHp;

        Moves = new List<Move>();
        foreach (var move in Base.LearnableMoves)
        {
            if (move.Level <= Level)
            {
                Moves.Add(new Move(move.Base));
            }

            if (Moves.Count >= 4)
            {
                break;
            }
        }
    }

    public int Attack
    {
        get { return Mathf.FloorToInt((Base.Attack * Level) / 100f) + 5; }
    }

    public int Defense
    {
        get { return Mathf.FloorToInt((Base.Defense * Level) / 100f) + 5; }
    }

    public int SpAttack
    {
        get { return Mathf.FloorToInt((Base.SpAttack * Level) / 100f) + 5; }
    }

    public int SpDef
    {
        get { return Mathf.FloorToInt((Base.SpDefense * Level) / 100f) + 5; }
    }

    public int Speed
    {
        get { return Mathf.FloorToInt((Base.Speed * Level) / 100f) + 5; }
    }

    public int MaxHp
    {
        get { return Mathf.FloorToInt((Base.MaxHp * Level) / 100f) + 20; }
    }

    // --- SỬA ĐỔI QUAN TRỌNG Ở ĐÂY ---
    // Thêm tham số 'multiplier' với giá trị mặc định là 1.0f
    public DamageDetails TakeDamage(Move move, Monster attacker, float multiplier = 1.0f)
    {
        float critical = 1f;
        if (Random.value * 100f <= 6.25f)
        {
            critical = 2f;
        }

        float type = TypeChart.GetEffectiveness(move.Base.Type, this.Base.Type1) * TypeChart.GetEffectiveness(move.Base.Type, this.Base.Type2);

        var damageDetails = new DamageDetails()
        {
            TypeEffectiveness = type,
            Critical = critical,
            Fainted = false
        };

        float attack = (move.Base.IsSepecial) ? attacker.SpAttack : attacker.Attack;
        float defense = (move.Base.IsSepecial) ? SpDef : Defense;

        // Tính các chỉ số ngẫu nhiên và hiệu ứng
        float modifiers = Random.Range(0.85f, 1f) * type * critical;

        // Công thức gốc Pokemon
        float a = (2 * attacker.Level + 10) / 250f;
        float d = a * move.Base.Power * ((float)attack / defense) + 2;

        // --- NHÂN THÊM MULTIPLIER VÀO ĐÂY ---
        // Nếu trả lời đúng (1.5f) -> Damage tăng.
        // Nếu trả lời sai (0.5f) -> Damage giảm.
        int damage = Mathf.FloorToInt(d * modifiers * multiplier);

        HP = HP - damage;
        if (HP <= 0)
        {
            HP = 0;
            damageDetails.Fainted = true;
        }

        return damageDetails;
    }

    public Move GetRandomMove()
    {
        int r = Random.Range(0, Moves.Count);
        return Moves[r];
    }
}

public class DamageDetails
{
    public bool Fainted { get; set; }
    public float Critical { get; set; }
    public float TypeEffectiveness { get; set; }
}