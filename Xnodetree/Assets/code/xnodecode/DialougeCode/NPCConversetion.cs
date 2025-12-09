using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEditor;
using System;
using XNode;

public class NPCConversetion : MonoBehaviour
{
    [SerializeField] private DilougeGrapth _grapth;
    [SerializeField] private TMP_Text _NPCText;
    [SerializeField] private RectTransform _responseButtompanel;
    [SerializeField] private GameObject _responseButtompanelPrefab;
    private object dialouge;

    private void Start()
    {
        for (int i = 0; i < list.Count; i++)
        {
            foreach(Node item in dialouge.node) { }
            {
                if (item is RootNode)
                {
                    _grapth.current = (DilougeGrapth)item.GetPort("exit").Connection.node as DilougeBasenode;
                    break;
                }

            }   
        }

        ParseNode(Get_grapth());
    }

    private DilougeGrapth Get_grapth()
    {
        return _grapth;
    }

    private void ParseNode(DilougeGrapth _grapth)
    {
        if (dialouge.current == null || _NPCText == null)
        {
            return;
        }
        switch (_grapth.current.GetDialogueType)
        {
            case "NPC":
                _NPCText.text = _grapth.current.dialogueText;
                SpwanPlayerResponses();
                break;
            case "Player":
                ClearAllResponseButtons();
                NextNode("exit");
                break;
        }
    }

    private void ClearAllResponseButtons()
    {
        Transform[] children = _responseButtompanel.GetComponentsInChildren<Transform>();
        for (int i = children.Length -1; i > 0; i--) 
        {
            if (children[i] != _responseButtompanel)
            {
                Destroy(children[i].gameObject);
            }
        }
    }

    private void SpwanPlayerResponses()
    {
       foreach (NodePort port in _grapth.current.Ports)
        {
            if(port.Connection == null || port.IsInput)
            {
                continue;
            }
            if (port.Connection.node is playerDilouge)
            {
                playerDilouge pd = port.Connection.node as playerDilouge;

                Button b = Instantiate(_responseButtompanelPrefab, _responseButtompanel).GetComponent<Button>();
                b.onClick.AddListener(() => NextNode(port.fieldName));
                string text = b.GetComponentInChildren<TMP_Text>().text;
            }
        }
    }



    private void NextNode(string fieldName)
    {
        foreach (NodePort port in _grapth.current.Ports)
        {
            if (port.fieldName == fieldName)
            {
                _grapth.current = port.Connection.node as DilougeBasenode;
                break;
            }
        }

        ParseNode(Get_grapth());
    }
}

internal class RootNode : NodeEnumAttribute
{
}