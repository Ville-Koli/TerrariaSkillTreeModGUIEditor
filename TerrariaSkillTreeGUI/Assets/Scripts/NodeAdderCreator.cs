using System;
using System.Collections.Generic;
using Runeforge.Content.SkillTree;
using UnityEngine;
using UnityEngine.UIElements;

public class NodeAdderCreator
{
    private List<NodeUI> creatableNodes = new();

    public NodeAdderCreator(NodeUI node)
    {
        foreach(var direction in Enum.GetValues(typeof(ConnectionDirection)))
        {
            NodeUI shadow = node.ShadowClone((ConnectionDirection) direction);
            creatableNodes.Add(shadow);
        }
    }

    public List<NodeUI> GetAdderElements() => creatableNodes;
}
