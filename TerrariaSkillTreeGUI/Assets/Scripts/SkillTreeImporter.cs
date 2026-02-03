using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Runeforge.Content.SkillTree;
using UnityEditor.MemoryProfiler;
using UnityEngine;

public class SkillTreeImporter
{
    public SkillTreeImporter()
    {
    }

    public Dictionary<int, NodeUI> ImportNodes(string path)
    {
        Dictionary<int, NodeUI> importedNodes = new();

        using(StreamReader sr = new(path))
        {   
            int id = 0;
            string line;
            while((line = sr.ReadLine()) != null)
            {
                try{
                string[] parts = line.Split("|");
                int typeInt = int.Parse(parts[0]);
                NodeType type = (NodeType) typeInt;
                NodeUI nodeUI = new(id, Vector2.zero, type, parts[1], parts[2], parts[3]);
                importedNodes.Add(id, nodeUI);
                id += 1;
                }catch(Exception e)
                {
                    Debug.Log($"[Import] [Failed] Failed at line {id} due to {e.Message}");
                }
            }
        }
        
        return importedNodes;
    }
    public Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> ImportConnections(string path)
    {
        Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>>  importedConnections = new();

        using(StreamReader sr = new(path))
        {   
            string line;
            while((line = sr.ReadLine()) != null)
            {
                try{
                    string[] parts = line.Split(",");
                    int from = int.Parse(parts[0]);
                    int to = int.Parse(parts[1]);
                    int connectionType = int.Parse(parts[2]);
                    ConnectionDirection type = (ConnectionDirection) connectionType;
                    ConnectionUI connUI = new(Vector2.zero, from, to, type);
                    if (importedConnections.ContainsKey(from) && importedConnections[from] != null)
                    {
                        importedConnections[from].Add(type, connUI);
                    }else if (!importedConnections.ContainsKey(from))
                    {
                        importedConnections.Add(from, new());
                        importedConnections[from].Add(type, connUI);
                    }
                }catch(Exception e)
                {
                    Debug.Log($"[Importer] [Failed] Reason: {e.Message}");
                }
            }
        }
        
        return importedConnections;
    }

    public void ReEvaluateLocations(Vector2 center, Dictionary<int, NodeUI> nodeUIs, Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> connectionUIs)
    {
        if(nodeUIs.Count == 0) return;

        nodeUIs[0].SetLocation(center);

        foreach(var valuePair in connectionUIs)
        {
            int from = valuePair.Key;
            Dictionary<ConnectionDirection, ConnectionUI> connections = valuePair.Value;

            foreach(var connection in connections.Values.ToList()){
                int to = connection.GetTo();

                NodeUI fromNode = nodeUIs[from];
                NodeUI toNode = nodeUIs[to];

                toNode.SetLocation(GraphMath.GetLocation(connection.GetDirection(), fromNode.GetLocation()));
                connection.SetLocation((fromNode.GetLocation() + toNode.GetLocation()) / 2);

                fromNode.AddNeighbour(toNode, connection.GetDirection());
                toNode.AddNeighbour(fromNode, GraphMath.ReverseDirection(connection.GetDirection()));
            }
        }
    }
}