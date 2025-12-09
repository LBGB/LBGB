using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XNode;

public abstract class DilougeBasenode : Node
{
    [TextArea] public string dialougeText;
    internal string dialogueText;

    public abstract string GetDialoueType { get; }
    public string GetDialogueType { get; internal set; }
}