using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Runeforge.Content.SkillTree;
using UnityEngine;

public class SkillTreeExporter
{
    private Dictionary<int, NodeUI> nodeDatabase;
    private Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> connectionDatabase;

    public SkillTreeExporter(Dictionary<int, NodeUI> nodeDatabase, Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> connectionDatabase)
    {
        this.nodeDatabase = nodeDatabase;
        this.connectionDatabase = connectionDatabase;
    }
    public StringBuilder ExportNodes()
    {
        StringBuilder exportedNodes = new();

        foreach(var pair in nodeDatabase)
        {
            exportedNodes.Append(
                $"{(int) pair.Value.GetNodeType()} | {pair.Value.GetNodeValue()} | {pair.Value.GetDescription()} | {pair.Value.GetCost()}\n"
            );    
        }
        
        return exportedNodes;
    }
    public StringBuilder ExportConnections()
    {
        StringBuilder exportedConnections = new();

        foreach(var pair in connectionDatabase)
        {
            foreach(var connectionPair in pair.Value)
            {
                exportedConnections.Append(
                    $"{connectionPair.Value.GetFrom()}, {connectionPair.Value.GetTo()}, {(int)connectionPair.Key}\n"
                );    
            }
        }
        
        return exportedConnections;
    }

    public void ExportToFile(string path, StringBuilder exportedData)
    {
        if (!File.Exists(path))
        {
            File.Create(path).Close();
        }
    
        using(StreamWriter sw = new(path))
        {
            string[] lines = exportedData.ToString().Split("\n");
            foreach(var line in lines)
            {
                sw.WriteLine(line);
            }
        }
    }

    public void ExportSkillTree()
    {
        string nodePath = Path.Combine(Application.persistentDataPath, "nodes.txt");
        string connectionPath = Path.Combine(Application.persistentDataPath, "connections.txt");

        ExportToFile(nodePath, ExportNodes());
        ExportToFile(connectionPath, ExportConnections());
    }
}