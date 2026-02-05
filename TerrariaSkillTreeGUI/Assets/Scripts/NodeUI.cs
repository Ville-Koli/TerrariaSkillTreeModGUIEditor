using System.Collections.Generic;
using System.Linq;
using Runeforge.Content.SkillTree;
using Unity.VisualScripting;
using UnityEngine;

public class NodeUI : BaseUI
{
	private NodeImage nodeImage;
	private NodeType type;
	private string nodeDescription = "";
	private string nodeValue = "0";
	private string nodeCost = "0";
	private int id = -1;
	private Dictionary<ConnectionDirection, ConnectionUI> neighbours = new();

	public NodeUI(Vector2 location, NodeType type) : base(location)
	{
		this.type = type;
	}
	public NodeUI(int id, Vector2 location, NodeType type, string description, string valueDescription, string nodeCost) : base(location)
	{
		this.type = type;
		this.nodeDescription = description;
		this.nodeValue = valueDescription;
		this.nodeCost = nodeCost;
		this.id = id;
	}
	public NodeImage GetImage() => nodeImage;
	public void SetImage(NodeImage nodeImage) => this.nodeImage = nodeImage;
	public int GetID() => id;
	public void SetID(int id) => this.id = id;
	public Dictionary<ConnectionDirection, ConnectionUI> GetNeigbhours() => neighbours;
	public bool AddNeighbour(NodeUI node, ConnectionDirection dir)
	{
		ConnectionDirection reverseDir = GraphMath.ReverseDirection(dir);
		if(!neighbours.ContainsKey(dir) && !node.neighbours.ContainsKey(reverseDir)) {
			neighbours.Add(dir, new ConnectionUI((this.GetLocation() + node.GetLocation())/2, this, node, dir));
			node.neighbours.Add(reverseDir, new ConnectionUI((this.GetLocation() + node.GetLocation())/2, node, this, reverseDir));
			return true;
		}
		return false;
	}

	public bool DoesNodeHavePathToCenter(int id)
	{
		if(GetNodeType() == NodeType.Empty) return true; // node itself is a center node
		
		Dictionary<NodeUI, bool> lookup = new()
        {
        };

		Stack<NodeUI> DFSStack = new(); 
		DFSStack.Push(this);

		while(DFSStack.Count > 0)
		{
			NodeUI node = DFSStack.Pop();
			if (!lookup.ContainsKey(node) && node.GetID() != id)
			{
				lookup.Add(node, true);

				foreach(var pair in node.neighbours)
				{
					NodeUI neighbour = pair.Value.GetTo();
					if (!lookup.ContainsKey(neighbour))
					{
						DFSStack.Push(neighbour);
					}
					if(neighbour.type == NodeType.Empty) return true;
				}
			}
		}
		return false;
	}

	public void PrintNeighbours()
	{
		foreach(var neigbhour in neighbours)
		{
			Debug.Log("[Neighbour] " + id + " " + neigbhour.Key + " " + neigbhour.Value.GetTo().GetNodeType());
		}	
	}
	public bool HasNeighbour(ConnectionDirection direction) => neighbours.ContainsKey(direction);
	public void SetDescription(string desc) => nodeDescription = desc;
	public string GetDescription() => nodeDescription;
	public void SetCost(string cost) => nodeCost = cost;
	public string GetCost() => nodeCost;
	public void SetNodeValue(string value) => nodeValue = value;
	public string GetNodeValue() => nodeValue;
	public NodeType GetNodeType() => type;
	public void SetNodeType(NodeType newType) => type = newType;
	public bool SafeDelete()
	{
		foreach(var conn in GetNeigbhours())
		{
			NodeUI neighbour = conn.Value.GetTo();
			if (!neighbour.DoesNodeHavePathToCenter(id))
			{
				return false;
			}
		}
		foreach(var pair in neighbours.ToList())
		{
			ConnectionUI connection = pair.Value;
			connection.GetTo().neighbours.Remove(GraphMath.ReverseDirection(pair.Key));
			Remove(pair.Key);
		}
		nodeImage.parent.Remove(nodeImage);
		return true;
	}
	public void Delete()
	{
		foreach(var pair in neighbours.ToList())
		{
			ConnectionUI connection = pair.Value;
			connection.GetTo().neighbours.Remove(GraphMath.ReverseDirection(pair.Key));
			Remove(pair.Key);
		}
		nodeImage.parent.Remove(nodeImage);
	}
	public List<NodeUI> GetNonPathNeighbours()
	{
		List<NodeUI> nodeUIs = new();
		foreach(var conn in GetNeigbhours())
		{
			NodeUI neighbour = conn.Value.GetTo();
			if (!neighbour.DoesNodeHavePathToCenter(id))
			{
				nodeUIs.Add(neighbour);
			}
		}
		return nodeUIs;
	}

	public List<int> BranchDelete()
	{
		List<NodeUI> nodeUIs = GetNonPathNeighbours();
		List<int> ids = new();
		
		Delete();

		Stack<NodeUI> DFSStack = new(); 

		foreach(var node in nodeUIs)
		{
			DFSStack.Push(node);
		}

		while(DFSStack.Count > 0)
		{
			NodeUI node = DFSStack.Pop();
			foreach(var pair in node.neighbours)
			{
				DFSStack.Push(pair.Value.GetTo());
			}

			ids.Add(node.GetID());
			node.Delete();
		}

		return ids;
	}

	public List<int> SafeBranchDelete()
	{
		List<NodeUI> nodeUIs = GetNonPathNeighbours();
		List<int> ids = new(){id};
		
		Dictionary<NodeUI, bool> lookup = new()
        {
        };

		Stack<NodeUI> DFSStack = new(); 
		foreach(var node in nodeUIs)
		{
			DFSStack.Push(node);
		}

		while(DFSStack.Count > 0)
		{
			NodeUI node = DFSStack.Pop();
			if (!lookup.ContainsKey(node) && node.GetID() != id)
			{
				lookup.Add(node, true);
				ids.Add(node.GetID());

				foreach(var pair in node.neighbours)
				{
					NodeUI neighbour = pair.Value.GetTo();
					if (!lookup.ContainsKey(neighbour))
					{
						DFSStack.Push(neighbour);
					}
				}
			}
		}

		return ids;
	}
	public void Remove(ConnectionDirection dir)
	{
		if(neighbours.ContainsKey(dir)) 
		{
			ConnectionImage image = neighbours[dir].GetImage();
			image.parent.Remove(image);
			neighbours.Remove(dir);
		}
	}

	public NodeUI Clone()
	{
		NodeUI clone = new NodeUI(id, GetLocation(), type, nodeDescription, nodeValue, nodeCost);
		return clone;
	}

	public NodeUI ShadowClone(ConnectionDirection dir)
	{
		NodeUI clone = new NodeUI(-1, GraphMath.GetLocation(dir, GetLocation()), type, nodeDescription, nodeValue, nodeCost);

		NodeImage nodeImage = new(-1);
		clone.SetImage(nodeImage);

		clone.AddNeighbour(this, dir);

		return clone;
	}
}