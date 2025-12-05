using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;






[System.Serializable] 
public class Dialog
{
    [TextArea(3, 10)]
    public List<string> Lines;
}
