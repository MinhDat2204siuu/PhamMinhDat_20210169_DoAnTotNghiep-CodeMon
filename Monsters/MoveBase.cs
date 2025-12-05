using UnityEngine;
public enum MoveCategory
{
    Physical,
    Special,
    Status
}

[CreateAssetMenu(fileName = "Move", menuName = "Monster/Create new move")]
public class MoveBase : ScriptableObject
{
    [SerializeField] string moveName;

    [TextArea]
    [SerializeField] string description;

    [SerializeField] MonsterType type;
    [SerializeField] MoveCategory category; 
    [SerializeField] int power;

    [SerializeField] int accuracy;

    [SerializeField] int pp;

    public string MoveName => moveName;
    public string Description => description;
    public MonsterType Type => type;
    public MoveCategory Category => category;
    public int Power => power;
    public int Accuracy => accuracy;
    public int PP => pp;

    public bool IsSepecial
    {
        get
        {
            if(type == MonsterType.Fire ||type ==MonsterType.Water || type==MonsterType.Grass || type==MonsterType.Normal)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
