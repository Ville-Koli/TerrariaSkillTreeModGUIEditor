using System.Collections.Generic;
using Runeforge.Content.SkillTree;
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

		public bool CheckNeighboursForEmpty(Dictionary<ConnectionDirection, ConnectionUI> neighbours)
		{
			foreach(var pair in neighbours)
			{
				NodeUI node = pair.Value.GetTo();
				if(node.GetNodeType() == NodeType.Empty) return true;
				return CheckNeighboursForEmpty(node.GetNeigbhours());
			}
			return false;
		}

		public bool DoesNodeHavePathToCenter()
		{
			Dictionary<ConnectionDirection, ConnectionUI> connections = GetNeigbhours();
			if(GetNodeType() == NodeType.Empty) return true; // node itself is a center node
			foreach(var pair in connections)
			{
				NodeUI node = pair.Value.GetTo();
				if(node.GetNodeType() == NodeType.Empty) return true;
				return CheckNeighboursForEmpty(node.GetNeigbhours());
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
        public void Remove(ConnectionDirection dir)
        {
            if(neighbours.ContainsKey(dir)) neighbours.Remove(dir);
        }
		public NodeUI Clone()
		{
			return new NodeUI(id, GetLocation(), type, nodeDescription, nodeValue, nodeCost);
		}
    }