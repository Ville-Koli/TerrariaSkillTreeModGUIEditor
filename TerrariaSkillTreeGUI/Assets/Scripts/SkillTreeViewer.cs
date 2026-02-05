using System;
using System.Collections.Generic;
using System.Linq;
using Runeforge.Content.SkillTree;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class SkillTreeViewer : MonoBehaviour
{
    [SerializeField] private UIDocument document;
    [SerializeField] private NodeDatabase database;
    [SerializeField] private NodeEditor editor;
    [SerializeField] private DragAndZoomModifier dragAndZoomModifier;

    private Dictionary<int, NodeUI> nodeDatabase = new();
    private List<NodeUI> selectableNodes = new();
    
    private SkillTreeExporter exporter;
    private SkillTreeImporter importer;

    private VisualElement nodeHolder;
    private static int global_id = 0;
    private List<int> waitingConfirmationToDelete;

    public static ConnectionMode connectionMode;

    public SkillTreeExporter GetExporter() => exporter;

    public UnityEvent OnConfirmDeletion;
    public void ImportSkillTree(string pathToNodes, string pathToConnections)
    {
        nodeHolder.Clear();
        nodeDatabase.Clear();

        Dictionary<int, NodeUI> nodes = importer.ImportNodes(pathToNodes);
        Dictionary<int, Dictionary<ConnectionDirection, ConnectionImport>> connections = importer.ImportConnections(pathToConnections);

        importer.ReEvaluateLocations(document.worldSpaceSize/2 - new Vector2(50, 50), nodes, connections);

        nodeDatabase = nodes;
        global_id = nodes.Last().Value.GetID() + 1;
        Debug.Log("global id: " + global_id);

        exporter = new(nodeDatabase);

        foreach(var pair in nodes)
        {
            int id = pair.Key;
            NodeUI node = pair.Value;
            CreateNodeToDocument(id, node);
            foreach(var connectionPair in node.GetNeigbhours())
            {
                ConnectionDirection direction = connectionPair.Key;
                ConnectionUI connectionUI = connectionPair.Value;
                if(connectionUI.GetImage() == null)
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

        connImage.RegisterCallback<GeometryChangedEvent>((e) =>
        {
            (float scalar, Vector2 panned) data = dragAndZoomModifier.GetData();
            connImage.CalculateBase(connection.GetLocation(), data.scalar, data.panned);
        });

        connection.SetImage(connImage);
        nodeHolder.Add(connImage);
        return connImage;        
    }
    public NodeImage CreateNodeToDocument(int id, NodeUI node)
    {
        Debug.Log("CREATING NODE IMAGE NODE!");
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

        node.SetImage(nodeImage);
        nodeHolder.Add(nodeImage);

        Debug.Log($"[Skill tree viewer] adding node {node.GetNodeType()} to {node.GetLocation()}");
        return nodeImage;
    }

    public ConnectionUI AddConnection(int id, NodeUI from, NodeUI to, ConnectionDirection direction)
    {
        if(from == null || to == null) return null;
        if(!from.GetNeigbhours().ContainsKey(direction)) return null;
        ConnectionUI connectionUI = from.GetNeigbhours()[direction];
        CreateConnectionToDocument(id, connectionUI, direction);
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
            Debug.Log("ADDING NODE!");
            nodeDatabase.Add(node.GetID(), node);
            CreateNodeToDocument(node.GetID(), node);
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
        if(baseNode.GetID() == -1) return false;
        if(baseNode == null || node == null) return false;
        Vector2 location = GraphMath.GetLocation(direction, baseNode.GetLocation());
        Debug.Log("Adding neighbour: " + location + " " + node.GetLocation());

        if(location != node.GetLocation()) return false;

        node.SetLocation(location);

        return baseNode.AddNeighbour(node, direction);
    }

    public void ConfirmDeletion()
    {
        foreach(int deleteID in waitingConfirmationToDelete)
        {
            nodeDatabase[deleteID].Delete();
            nodeDatabase.Remove(deleteID);
        }
    }

    public int GetDeletionAmount() => waitingConfirmationToDelete.Count;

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
        }    
        else if(connectionMode == ConnectionMode.Remove){

            if(node.GetNodeType() == NodeType.Empty) return; // dont allow removing central nodes, at least not yet

            waitingConfirmationToDelete = node.SafeBranchDelete();
            Debug.Log("Wanting to delete: " + waitingConfirmationToDelete.Count + " nodes!");

            if(waitingConfirmationToDelete.Count == 1) ConfirmDeletion();
            else OnConfirmDeletion.Invoke();

            Debug.Log("Can be removed!");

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
            NodeImage image = pair.Value.GetImage();
            GraphMath.UpdateElement(image, pair.Value.GetLocation(), args.GetScalar(), args.GetPanned(), args.GetDeltaMouse());
            Dictionary<ConnectionDirection, ConnectionUI> constants = pair.Value.GetNeigbhours();

            foreach(var valuePair in constants){
                ConnectionImage connImage = valuePair.Value.GetImage();
                GraphMath.UpdateElement(connImage, valuePair.Value.GetLocation(), args.GetScalar(), args.GetPanned(), args.GetDeltaMouse());
            }
        }
        foreach(var pair in selectableNodes)
        {
            NodeImage image = pair.GetImage();
            GraphMath.UpdateElement(image, pair.GetLocation(), args.GetScalar(), args.GetPanned(), args.GetDeltaMouse());
            Dictionary<ConnectionDirection, ConnectionUI> constants = pair.GetNeigbhours();

            foreach(var valuePair in constants){
                ConnectionImage connImage = valuePair.Value.GetImage();
                GraphMath.UpdateElement(connImage, valuePair.Value.GetLocation(), args.GetScalar(), args.GetPanned(), args.GetDeltaMouse());
            }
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
        exporter = new(nodeDatabase);
        importer = new();
    }

    void Update()
    {
    }
}
