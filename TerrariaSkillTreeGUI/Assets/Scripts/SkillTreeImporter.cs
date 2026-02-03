using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Runeforge.Content.SkillTree;
using UnityEngine;

public class SkillTreeImporter
{
    private Dictionary<int, NodeUI> nodeDatabase;
    private Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> connectionDatabase;

    public SkillTreeImporter(Dictionary<int, NodeUI> nodeDatabase, Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> connectionDatabase)
    {
        this.nodeDatabase = nodeDatabase;
        this.connectionDatabase = connectionDatabase;
    }
    public List<NodeUI> ImportNodes(string path)
    {
        List<NodeUI> importedNodes = new();

        using(StreamReader sr = new(path))
        {   
            int id = 0;
            string line;
            while((line = sr.ReadLine()) != null)
            {
                string[] parts = line.Split("|");
                NodeType type = (NodeType) Enum.Parse(typeof(NodeType), parts[0]);
                NodeUI nodeUI = new(id, Vector2.zero, type, parts[1], parts[2], parts[3]);
                id += 1;
                importedNodes.Add(nodeUI);
            }
        }
        
        return importedNodes;
    }

}