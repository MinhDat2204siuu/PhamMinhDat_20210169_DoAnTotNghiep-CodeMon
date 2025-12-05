using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
public class MonsterParty : MonoBehaviour
{
    [SerializeField] List<Monster> monsters;

    public List<Monster> Monsters
    {
        get { return monsters; }
    }
    private void Start()
    {
        foreach (var monster in monsters) 
        {
            monster.Init();
        }
    }
    public Monster GetHealthyMonster()
    {
        return monsters.Where(x => x.HP > 0).FirstOrDefault();
    }
}
