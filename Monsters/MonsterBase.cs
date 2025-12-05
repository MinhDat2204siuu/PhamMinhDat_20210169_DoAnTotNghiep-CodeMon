using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Monster", menuName = "Monster/Create New Monster")]
public class MonsterBase : ScriptableObject
{
    [SerializeField] private string monsterName;

    [TextArea]
    [SerializeField] private string description;

    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite backSprite;

    [SerializeField] private MonsterType type1;
    [SerializeField] private MonsterType type2;

    [SerializeField] private int maxHp;
    [SerializeField] private int attack;
    [SerializeField] private int def;
    [SerializeField] private int spAttack;
    [SerializeField] private int spDef;
    [SerializeField] private int speed;
    [SerializeField] List<LearnableMove> learnableMoves;
    public string Name => monsterName;
    public string Description => description;

    public Sprite FrontSprite => frontSprite;
    public Sprite BackSprite => backSprite;

    public MonsterType Type1 => type1;
    public MonsterType Type2 => type2;
    public List<LearnableMove> LearnableMoves => learnableMoves;
    public int MaxHp => maxHp;
    public int Attack => attack;
    public int Defense => def;
    public int SpAttack => spAttack;
    public int SpDefense => spDef;
    public int Speed => speed;

}
[System.Serializable]
public class LearnableMove
{
    [SerializeField] MoveBase moveBase;
    [SerializeField] int level;

    public MoveBase Base => moveBase;
    public int Level => level;
}
public enum MonsterType
{
    None,
    Normal,
    Fire,
    Water,
    Grass
}
public class TypeChart
{
    static float[][] chart =
    {
        //                   Thg    Lua     Nuoc    Co
        /*Thg*/new float[] {1f,    1f,     1f,     1f},
        /*Lua*/new float[] {1f,    1f,     0.5f,   2f},
        /*Nuoc*/new float[]{1f,    2f,     1f,     0.5f},
        /*Co*/new float[]  {1f,    0.5f,   2f,     1f}
    };
    public static float GetEffectiveness(MonsterType attackType, MonsterType defenseType)
    {
        if( attackType == MonsterType.None || defenseType == MonsterType.None )
        {
            return 1;
        }
        int row = (int)attackType - 1;
        int col = (int)defenseType - 1;
        return chart[row][col];
    }
    
}
