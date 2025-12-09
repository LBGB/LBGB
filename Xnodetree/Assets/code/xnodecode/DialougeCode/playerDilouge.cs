using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XNode;

public class playerDilouge : DilougeBasenode
{
    [Input(typeConstraint = TypeConstraint.Strict)] public int enter;
    [Output(typeConstraint = TypeConstraint.Strict)] private int exit;
    public override string GetDialoueType => throw new System.NotImplementedException();
}