using UnityEngine;

public class Move
{
    public MoveBase Base { get; set; }
    public int PP { get; set; }

    public Move(MoveBase mBase)
    {
            Base = mBase;
            PP=mBase.PP;
    }
}
