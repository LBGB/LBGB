using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XNode;

public class NPCDilouge : DilougeBasenode
{
    public override string GetDialoueType => throw new System.NotImplementedException();

    [Input(typeConstraint = TypeConstraint.Strict)] public int enter;
    [Output(typeConstraint = TypeConstraint.Strict)] private int exit;



}