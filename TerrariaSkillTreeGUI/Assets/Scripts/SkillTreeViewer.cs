using System;
using System.Collections.Generic;
using System.Linq;
using Runeforge.Content.SkillTree;
using UnityEngine;
using UnityEngine.UIElements;

public class SkillTreeViewer : MonoBehaviour
{
    [SerializeField] private UIDocument document;
    [SerializeField] private NodeDatabase database;
    [SerializeField] private NodeEditor editor;
    [SerializeField] private DragAndZoomModifier dragAndZoomModifier;

    private Dictionary<int, NodeUI> nodeDatabase = new();
    private Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> connectionDatabase = new();

    private Dictionary<int, NodeImage> visualNodes = new();
    private Dictionary<int, Dictionary<ConnectionDirection, ConnectionImage>> visualConnections = new();
    
    private SkillTreeExporter exporter;
    private SkillTreeImporter importer;

    private VisualElement nodeHolder;
    private static int global_id = 0;

    public static ConnectionMode connectionMode;

    public SkillTreeExporter GetExporter() => exporter;
    public void ImportSkillTree(string pathToNodes, string pathToConnections)
    {
        nodeHolder.Clear();
        nodeDatabase.Clear();
        connectionDatabase.Clear();
        visualNodes.Clear();
        visualConnections.Clear();

        Dictionary<int, NodeUI> nodes = importer.ImportNodes(pathToNodes);
        Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> connections = importer.ImportConnections(pathToConnections);

        importer.ReEvaluateLocations(document.worldSpaceSize/2 - new Vector2(50, 50), nodes, connections);

        nodeDatabase = nodes;
        connectionDatabase = connections;
        global_id = nodes.Last().Value.GetID() + 1;

        exporter = new(nodeDatabase, connectionDatabase);

        foreach(var pair in nodes)
        {
            int id = pair.Key;
            NodeUI node = pair.Value;
            CreateNodeToDocument(id, node);
        }

        foreach(var pair in connections)
        {
            int id = pair.Key;
            Dictionary<ConnectionDirection, ConnectionUI> nodeConnections = pair.Value;
            foreach(var connectionPair in nodeConnections)
            {
                ConnectionDirection direction = connectionPair.Key;
                ConnectionUI connectionUI = connectionPair.Value;
                CreateConnectionToDocument(id, connectionUI, direction);
            }
        }
    }

    public ConnectionImage CreateConnectionToDocument(int id, ConnectionUI connection, ConnectionDirection direction)
    {
        (Texture2D active, Texture2D inactive) textures = InternalTextureLoader.GetTextureManager().GetDirection(direction);
        ConnectionImage connImage = new(direction);
        connImage.name = $"connection|{direction}|{id}";
        connImage.AddToClassList("connectionnode");
        connImage.image = textures.inactive;
        connImage.style.left = connection.GetLocation().x;
        connImage.style.top = connection.GetLocation().y;

        if (visualConnections.ContainsKey(id) && visualConnections[id] != null)
        {
            if (!visualConnections[id].ContainsKey(direction))
            {
                visualConnections[id].Add(direction, connImage);
            }
        }
        else if(!visualConnections.ContainsKey(id))
        {
            visualConnections.Add(id, new());
            visualConnections[id].Add(direction, connImage);
        }
        connImage.RegisterCallback<GeometryChangedEvent>((e) =>
        {
            (float scalar, Vector2 panned) data = dragAndZoomModifier.GetData();
            connImage.CalculateBase(connection.GetLocation(), data.scalar, data.panned);
        });
        nodeHolder.Add(connImage);
        return connImage;        
    }
    public NodeImage CreateNodeToDocument(int id, NodeUI node)
    {
        (Texture2D active, Texture2D inactive) textures = InternalTextureLoader.GetTextureManager().GetNode(node.GetNodeType());
        NodeImage nodeImage = new NodeImage(id);
        nodeImage.name = $"node|{id}";
        nodeImage.AddToClassList("skillnode");
        nodeImage.image = textures.inactive;
        nodeImage.style.left = node.GetLocation().x;
        nodeImage.style.top = node.GetLocation().y;
        nodeImage.RegisterCallback<PointerDownEvent>((e) =>
        {
            OnNodeClick(id, node);
        });
        nodeImage.RegisterCallback<GeometryChangedEvent>((e) =>
        {
            (float scalar, Vector2 panned) data = dragAndZoomModifier.GetData();
            nodeImage.CalculateBase(node.GetLocation(), data.scalar, data.panned);
        });

        visualConnections.Add(id, new());
        visualNodes.Add(id, nodeImage);
        nodeHolder.Add(nodeImage);

        Debug.Log($"[Skill tree viewer] adding node {node.GetNodeType()} to {node.GetLocation()}");
        return nodeImage;
    }

    public ConnectionUI AddConnection(int id, NodeUI from, NodeUI to, ConnectionDirection direction)
    {
        ConnectionUI connectionUI = new((from.GetLocation() + to.GetLocation())/2, from.GetID(), to.GetID(), direction);
        if (connectionDatabase.ContainsKey(id) && connectionDatabase[id] != null)
        {
            if (!connectionDatabase[id].ContainsKey(direction))
            {
                connectionDatabase[id].Add(direction, connectionUI);
                CreateConnectionToDocument(id, connectionUI, direction);
            }
        }
        else if(!connectionDatabase.ContainsKey(id))
        {
            connectionDatabase.Add(id, new());
            connectionDatabase[id].Add(direction, connectionUI);
            CreateConnectionToDocument(id, connectionUI, direction);
        }
        return connectionUI;       
    }
    public NodeUI CloneNode(NodeUI node)
    {
        if (!nodeDatabase.ContainsKey(global_id))
        {
            NodeUI nodeClone = node.Clone();
            nodeClone.SetID(global_id);
            ++global_id;
            return nodeClone;
        }
        return null;
    }
    public NodeUI AddNode(NodeUI node)
    {
        if (node != null && !nodeDatabase.ContainsKey(node.GetID()))
        {
            CreateNodeToDocument(node.GetID(), node);
            nodeDatabase.Add(node.GetID(), node);
            return node;
        }
        return null;
    }
    public NodeUI AddNeighbour(int id, NodeUI baseNode, NodeUI node, ConnectionDirection direction)
    {
        Vector2 location = GraphMath.GetLocation(direction, baseNode.GetLocation());
        NodeUI nodeClone = CloneNode(node);

        nodeClone.SetLocation(location);

        if(nodeDatabase[id].AddNeighbour(nodeClone, direction)){
            AddNode(nodeClone);
            return nodeClone;
        }
        return null;
    }
    public bool AddNeighbourNonVisual(int id, NodeUI baseNode, NodeUI node, ConnectionDirection direction)
    {
        Vector2 location = GraphMath.GetLocation(direction, baseNode.GetLocation());

        node.SetLocation(location);

        return nodeDatabase[id].AddNeighbour(node, direction);
    }

    public void OnNodeClick(int id, NodeUI node)
    {
        dragAndZoomModifier.DisableDragging();
        dragAndZoomModifier.DisallowDragging();
        
        if(editor.SelectedNode != null && connectionMode == ConnectionMode.Add)
        {
            NodeUI addedNeighbour = AddNeighbour(id, node, editor.SelectedNode, editor.GetConnectionDirection());

            if(addedNeighbour != null)
                AddConnection(id, node, addedNeighbour, editor.GetConnectionDirection());
        }
        else if(connectionMode == ConnectionMode.Edit)
        {
            editor.SelectedNode = node;

            Debug.Log("Does it have path to center: " + node.DoesNodeHavePathToCenter());
        }else if(editor.SelectedNode != null && connectionMode == ConnectionMode.Connector)
        {
            if(AddNeighbourNonVisual(id, editor.SelectedNode, node, editor.GetConnectionDirection()))
                AddConnection(id, editor.SelectedNode, node, editor.GetConnectionDirection());
        }        
    }


    public void UpdateElements(object source, DragZoomArgs args)
    {
        foreach(var pair in nodeDatabase)
        {
            if(connectionDatabase.ContainsKey(pair.Key)){
                Dictionary<ConnectionDirection, ConnectionUI> constants = connectionDatabase[pair.Key];
                Dictionary<ConnectionDirection, ConnectionImage> visuals = visualConnections[pair.Key];

                foreach(var valuePair in constants){
                    ConnectionImage image = visuals[valuePair.Key];
                    GraphMath.UpdateElement(image, valuePair.Value.GetLocation(), args.GetScalar(), args.GetPanned(), args.GetDeltaMouse());
                }
            }
        }
        foreach(var pair in nodeDatabase)
        {
            NodeImage image = visualNodes[pair.Key];
            GraphMath.UpdateElement(image, pair.Value.GetLocation(), args.GetScalar(), args.GetPanned(), args.GetDeltaMouse());
        }
    }

    public void InitializeWorld(object source, EventArgs args)
    {
        NodeUI startNode = CloneNode(database.GetNode(NodeType.Empty));
        startNode.SetLocation(document.worldSpaceSize/2 - new Vector2(50, 50));

        AddNode(startNode);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is create
    void Awake()
    {
        nodeHolder = document.rootVisualElement.Q<VisualElement>("skilltree");
        dragAndZoomModifier.UpdateElements += UpdateElements;
        NodeDatabase.OnDatabaseLoad += InitializeWorld;
    }

    void Start()
    {
        exporter = new(nodeDatabase, connectionDatabase);
        importer = new();
    }
}
