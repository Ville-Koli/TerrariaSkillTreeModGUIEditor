using System;
using System.Collections.Generic;
using System.Linq;
using Runeforge.Content.SkillTree;
using UnityEngine;

public class NodeDatabase : MonoBehaviour
{
    [SerializeField] private InternalTextureLoader textureLoader;
    private Dictionary<NodeType, NodeUI> nodeDatabase = new();
    public static event EventHandler OnDatabaseLoad;

    public void Start()
    {
        foreach(var node in textureLoader.GetTextureManager().nodeTextures)
        {
            if(!nodeDatabase.ContainsKey(node.Key)) 
                nodeDatabase.Add(node.Key, CreateNode(node.Key));
        }
        OnDatabaseLoad?.Invoke(this, null);
    }

    public NodeUI CreateNode(NodeType type)
    {
        (Texture2D active, Texture2D inactive) textures = textureLoader.GetTextureManager().GetNode(type);
        return new NodeUI(Vector2.zero, type, textures.active, textures.inactive);
    }

    public void AddNode(NodeType id, NodeUI node)
    {
        if(!nodeDatabase.ContainsKey(id)) nodeDatabase.Add(id, node);        
    }

    public NodeUI GetNode(NodeType id)
    {
        if(nodeDatabase.ContainsKey(id)) return nodeDatabase[id];
        return null;
    }

    public List<NodeUI> GetAllNodes() => nodeDatabase.Values.ToList();
}
