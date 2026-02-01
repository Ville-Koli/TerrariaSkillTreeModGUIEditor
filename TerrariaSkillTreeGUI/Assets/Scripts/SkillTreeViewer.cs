using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Runeforge.Content.SkillTree;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.UIElements;

public class NodeImage : Image
{
    public float baseWidth;
    public float baseHeight;
    public Vector3 previousPosition;
    public int id;
    private bool baseCalculated = false;

    public NodeImage(int id)
    {
        this.id = id;
    }

    public Vector2 GetLocation()
    {
        return new Vector2(style.left.value.value, style.top.value.value);
    }

    public void CalculateBase(float scalar, Vector2 panned, Vector2 zoom)
    {
        if (!baseCalculated)
        {
            baseWidth = resolvedStyle.width;
            baseHeight = resolvedStyle.height;
            Debug.Log("[Node Image] base calculated: "+  baseWidth + " ," + baseHeight + " | " + previousPosition);  
            baseCalculated = true; 

            style.width = baseWidth * scalar;
            style.height = baseHeight * scalar;

            style.left = scalar * style.left.value.value + panned.x + zoom.x;
            style.top = scalar * style.top.value.value + panned.y + zoom.y;
        }
    }
}

public class ConnectionImage : Image
{
    public float baseWidth;
    public float baseHeight;
    public Vector3 previousPosition;
    public ConnectionDirection dir;
    private bool baseCalculated = false;

    public ConnectionImage(ConnectionDirection dir)
    {
        this.dir = dir;
    }

    public Vector2 GetLocation()
    {
        return new Vector2(style.left.value.value, style.top.value.value);
    }

    public void CalculateBase(float scalar, Vector2 panned, Vector2 zoom)
    {
        if (!baseCalculated)
        {
            baseWidth = resolvedStyle.width;
            baseHeight = resolvedStyle.height;
            previousPosition = new Vector3(style.left.value.value, style.top.value.value);
            Debug.Log("[Node Image] base calculated: "+  baseWidth + " ," + baseHeight + " | " + previousPosition);  
            baseCalculated = true; 

            style.width = baseWidth * scalar;
            style.height = baseHeight * scalar;

            style.left = scalar * style.left.value.value + panned.x + zoom.x;
            style.top = scalar * style.top.value.value + panned.y + zoom.y;
        }
    }
}

public enum ConnectionMode
{
    Add,
    Edit,
    Connector
}

public class SkillTreeViewer : MonoBehaviour
{
    [SerializeField] private UIDocument document;
    [SerializeField] private NodeDatabase database;
    [SerializeField] private NodeEditor editor;
    [SerializeField] private InternalTextureLoader internalTextureLoader;

    private Dictionary<int, NodeUI> nodeDatabase = new();
    private Dictionary<int, Dictionary<ConnectionDirection, ConnectionUI>> connectionDatabase = new();

    private Dictionary<int, NodeImage> visualNodes = new();
    private Dictionary<int, Dictionary<ConnectionDirection, ConnectionImage>> visualConnections = new();

    private VisualElement nodeHolder;
    private NodeUI _selectedNodeElement;
    private Image _visualElement;
    private static int global_id = 0;

    public static ConnectionMode connectionMode;


    private bool dragging = false;
    private bool clickedOnNode = false;
    private float scalar = 1;
    private float maxScalar = 3;
    private float minScalar = 0.3f;
    private Vector3 onClickedPosition = Vector2.zero;
    private Vector3 panned = Vector3.zero;
    private Vector3 zoom = Vector3.zero;

    public ConnectionImage CreateConnectionToDocument(int id, ConnectionUI connection, ConnectionDirection direction)
    {
        ConnectionImage connImage = new(direction);
        connImage.name = $"connection|{direction}|{id}";
        switch (direction)
        {
            case ConnectionDirection.DIAGONAL_TOP_RIGHT:
                connImage.AddToClassList("connectionDiagonal");
                break;
            case ConnectionDirection.DIAGONAL_BOTTOM_LEFT:
                connImage.AddToClassList("connectionDiagonal");
                break;
            case ConnectionDirection.DIAGONAL_BOTTOM_RIGHT:
                connImage.AddToClassList("connectionDiagonal");
                break;
            case ConnectionDirection.DIAGONAL_TOP_LEFT:
                connImage.AddToClassList("connectionDiagonal");
                break;
            default:
                connImage.AddToClassList("connectionnode");
                break;
        }
        connImage.image = connection.GetInactive();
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
            connImage.CalculateBase(scalar, panned, zoom);
        });
        nodeHolder.Add(connImage);
        return connImage;        
    }
    public NodeImage CreateNodeToDocument(int id, NodeUI node)
    {
        NodeImage nodeImage = new NodeImage(id);
        nodeImage.name = $"node|{id}";
        nodeImage.AddToClassList("skillnode");
        nodeImage.image = node.GetInactive();
        nodeImage.style.left = node.GetLocation().x;
        nodeImage.style.top = node.GetLocation().y;
        nodeImage.RegisterCallback<PointerDownEvent>((e) =>
        {
            Debug.Log($"[Skill tree viewer] clicked on node {nodeImage.name}!");
            _selectedNodeElement = node;
            _visualElement = nodeImage;
            dragging = false;
            clickedOnNode = true;
            
            if(editor.SelectedNode != null && connectionMode == ConnectionMode.Add)
            {
                NodeUI addedNeighbour = AddNeighbour(id, node, editor.SelectedNode, editor.GetConnectionDirection());
                AddConnection(id, node, addedNeighbour, editor.GetConnectionDirection());
            }
            else if(connectionMode == ConnectionMode.Edit)
            {
                editor.SelectedNode = node;
            }else if(editor.SelectedNode != null && connectionMode == ConnectionMode.Connector)
            {
                AddNeighbourNonVisual(id, editor.SelectedNode, node, editor.GetConnectionDirection());
                AddConnection(id, editor.SelectedNode, node, editor.GetConnectionDirection());
            }
        });
        nodeImage.RegisterCallback<GeometryChangedEvent>((e) =>
        {
            nodeImage.CalculateBase(scalar, panned, zoom);
        });

        visualConnections.Add(id, new());
        visualNodes.Add(id, nodeImage);
        nodeHolder.Add(nodeImage);

        Debug.Log($"[Skill tree viewer] adding node {node.GetNodeType()} to {node.GetLocation()}");
        return nodeImage;
    }

    public ConnectionUI AddConnection(int id, NodeUI from, NodeUI to, ConnectionDirection direction)
    {
        (Texture2D active, Texture2D inactive) textures = internalTextureLoader.GetTextureManager().GetDirection(direction);
        ConnectionUI connectionUI = new((from.GetLocation() + to.GetLocation())/2, from.GetID(), to.GetID(), direction, textures.active, textures.inactive);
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
    public NodeUI AddNode(NodeUI node)
    {
        if (!nodeDatabase.ContainsKey(global_id))
        {
            NodeUI nodeClone = node.Clone();
            nodeClone.SetID(global_id);
            nodeDatabase.Add(global_id, nodeClone);
            CreateNodeToDocument(global_id, nodeClone);
            ++global_id;
            return nodeClone;
        }
        return null;
    }

    public Vector2 GetLocation(ConnectionDirection direction, Vector2 location)
    {
        (int x, int y)[] matrix =
        {
            (0, -1),
            (0, 1),
            (1, 0),
            (-1, 0),
            (1, -1),
            (-1, -1),
            (1, 1),
            (-1, 1)
        };

        (int x, int y) coefficients = matrix[(int)direction];
        int multiplier = 200;

        return location + new Vector2(coefficients.x, coefficients.y) * multiplier;
    }

    public NodeUI AddNeighbour(int id, NodeUI baseNode, NodeUI node, ConnectionDirection direction)
    {
        Vector2 location = GetLocation(direction, baseNode.GetLocation());

        node.SetLocation(location);

        if(nodeDatabase[id].AddNeighbour(node, direction)){
            return AddNode(node);
        }
        return null;
    }
    public void AddNeighbourNonVisual(int id, NodeUI baseNode, NodeUI node, ConnectionDirection direction)
    {
        Vector2 location = GetLocation(direction, baseNode.GetLocation());

        node.SetLocation(location);

        nodeDatabase[id].AddNeighbour(node, direction);
    }
    public void UpdateElements(Vector2 mouseDelta)
    {
        foreach(var pair in nodeDatabase)
        {
            if(connectionDatabase.ContainsKey(pair.Key)){
                Dictionary<ConnectionDirection, ConnectionUI> constants = connectionDatabase[pair.Key];
                Dictionary<ConnectionDirection, ConnectionImage> visuals = visualConnections[pair.Key];

                foreach(var valuePair in constants){
                    ConnectionImage image = visuals[valuePair.Key];
                    
                    Vector2 location = new Vector2(
                        valuePair.Value.GetLocation().x,
                        valuePair.Value.GetLocation().y
                    );

                    image.style.width = image.baseWidth * scalar;
                    image.style.height = image.baseHeight * scalar;

                    image.style.left = scalar * location.x + panned.x + zoom.x + mouseDelta.x;
                    image.style.top = scalar * location.y + panned.y + zoom.y + mouseDelta.y;

                    image.previousPosition = location;
                }
            }
        }
        foreach(var pair in nodeDatabase)
        {
            Vector2 location = new Vector2(
                pair.Value.GetLocation().x,
                pair.Value.GetLocation().y
            );

            NodeImage image = visualNodes[pair.Key];

            image.style.width = image.baseWidth * scalar;
            image.style.height = image.baseHeight * scalar;

            image.style.left = scalar * location.x + panned.x + zoom.x + mouseDelta.x;
            image.style.top = scalar * location.y + panned.y + zoom.y + mouseDelta.y;

            image.previousPosition = location;
        }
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

    public void InitializeWorld(object source, EventArgs args)
    {
        NodeUI startNode = database.GetNode(NodeType.Empty);
        startNode.SetLocation(document.worldSpaceSize/2 - new Vector2(50, 50));

        AddNode(startNode);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is create
    void Awake()
    {
        nodeHolder = document.rootVisualElement.Q<VisualElement>("skilltree");

        nodeHolder.RegisterCallback<PointerDownEvent>((e) =>
        {
            if (!clickedOnNode)
            {
                dragging = true;
                onClickedPosition = e.localPosition;
            }
        });

        nodeHolder.RegisterCallback<PointerMoveEvent>((e) =>
        {
            if(!clickedOnNode && dragging)
                UpdateElements(e.localPosition - onClickedPosition);  
        });

        nodeHolder.RegisterCallback<WheelEvent>((e) =>
        {
            float newScalar = Mathf.Clamp(scalar + e.delta.y * 0.1f, minScalar, maxScalar);

            scalar = newScalar;
            zoom = (1 - scalar) * e.localMousePosition;

            if(!clickedOnNode && dragging)
                UpdateElements((Vector3) e.localMousePosition - onClickedPosition);
            else
                UpdateElements(Vector3.zero);

        });

        nodeHolder.RegisterCallback<PointerUpEvent>((e) =>
        {
            if (!clickedOnNode)
            {
                dragging = false;
                panned += e.localPosition - onClickedPosition;
            }
            clickedOnNode = false;
        });
        NodeDatabase.OnDatabaseLoad += InitializeWorld;
    }
}
