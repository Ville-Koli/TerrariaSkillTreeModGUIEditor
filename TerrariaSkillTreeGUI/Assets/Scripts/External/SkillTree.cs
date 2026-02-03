using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine;

/**

Namespace contains old code imported from TerrariaSkillTreeMod project of Ville Koli's Repository
to make the GUI tool as identical to the terraria's skill tree functionality as possbile.
This does create redundancy in terms of written lines, but it makes making the application easier rather
than cramming the GUI into TMODLoader's API.

This namespace contains all the necessary tools to work with the skill tree to make an inactive skill tree template
for the mod to load from files.

**/

namespace Runeforge.Content.SkillTree
{
    public class TextureManager
    {
		public Dictionary<ConnectionDirection, (Texture2D active, Texture2D inactive)> directionTextures = new();
		public Dictionary<NodeType, (Texture2D active, Texture2D inactive)> nodeTextures = new();
		public Dictionary<NodeType, Texture2D> statTextures = new();
		public void AddNode(NodeType type, Texture2D active, Texture2D inactive)
		{
			if (nodeTextures.ContainsKey(type)) return;
			nodeTextures.Add(type, (active, inactive));
		}
		public void AddDirection(ConnectionDirection dir, Texture2D active, Texture2D inactive)
		{
			if (directionTextures.ContainsKey(dir)) return;
			directionTextures.Add(dir, (active, inactive));
		}
		public void AddStat(NodeType type, Texture2D icon)
		{
			if (statTextures.ContainsKey(type)) return;
			statTextures.Add(type, icon);
		}
		public (Texture2D active, Texture2D inactive) GetNode(NodeType type)
		{
			if (nodeTextures.TryGetValue(type, out (Texture2D active, Texture2D inactive) tuple))
			{
				return tuple;
			}
			return (null, null);
		}
		public (Texture2D active, Texture2D inactive) GetDirection(ConnectionDirection dir)
		{
			if (directionTextures.TryGetValue(dir, out (Texture2D active, Texture2D inactive) tuple))
			{
				return tuple;
			}
			return (null, null);
		}
		public Texture2D GetStat(NodeType type)
		{
			if (statTextures.TryGetValue(type, out Texture2D icon))
			{
				return icon;
			}
			return null;
		}
    }

	public abstract class BaseUI
	{
        private Vector2 location;
        public BaseUI(Vector2 location)
        {
            this.location = location;
        }
        public Vector2 GetLocation() => location;
        public void SetLocation(Vector2 newLocation) => location = newLocation;	
	}

    public class ConnectionUI : BaseUI
    {
        private Vector2 location;
		private int idFrom;
		private int idTo;
		private ConnectionDirection dir;
        public ConnectionUI(Vector2 location, int idFrom, int idTo, ConnectionDirection dir) : base(location)
        {
            this.location = location;
			this.dir = dir;
			this.idFrom = idFrom;
			this.idTo = idTo;
        }
		public int GetFrom() => idFrom;
		public int GetTo() => idTo;
		public ConnectionDirection GetDirection() => dir;
		public ConnectionUI Clone()
		{
			return new ConnectionUI(location, idFrom, idTo, dir);
		}
    }
    public class NodeUI : BaseUI
    {
		private NodeType type;
		private string nodeDescription = "";
		private string nodeValue = "0";
		private string nodeCost = "0";
		private int id = -1;
        private Dictionary<ConnectionDirection, NodeUI> neighbours = new();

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
		public int GetID() => id;
		public void SetID(int id) => this.id = id;
        public Dictionary<ConnectionDirection, NodeUI> GetNeigbhours() => neighbours;
        public bool AddNeighbour(NodeUI node, ConnectionDirection dir)
        {
			ConnectionDirection reverseDir = GraphMath.ReverseDirection(dir);
            if(!neighbours.ContainsKey(dir) && !node.neighbours.ContainsKey(reverseDir)) {
				neighbours.Add(dir, node);
				node.neighbours.Add(reverseDir, this);
				PrintNeighbours();
				node.PrintNeighbours();
				return true;
			}
			return false;
        }

		public bool CheckNeighboursForEmpty(Dictionary<ConnectionDirection, NodeUI> neighbours)
		{
			foreach(var pair in neighbours)
			{
				NodeUI node = pair.Value;
				if(node.GetNodeType() == NodeType.Empty) return true;
				return CheckNeighboursForEmpty(node.GetNeigbhours());
			}
			return false;
		}

		public bool DoesNodeHavePathToCenter()
		{
			Dictionary<ConnectionDirection, NodeUI> connections = GetNeigbhours();
			if(GetNodeType() == NodeType.Empty) return true; // node itself is a center node
			foreach(var pair in connections)
			{
				NodeUI node = pair.Value;
				if(node.GetNodeType() == NodeType.Empty) return true;
				return CheckNeighboursForEmpty(node.GetNeigbhours());
			}
			return false;
		}
		
		public void PrintNeighbours()
		{
			foreach(var neigbhour in neighbours)
			{
				Debug.Log("[Neighbour] " + id + " " + neigbhour.Key + " " + neigbhour.Value.GetNodeType());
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
    public static class SkillTreeData
    {
		public static string pathToUIElements = @"Assets/UIAssets/";
		public static string pathToNodeAssets = @"Assets/NodeAssets/";
		public static string pathToStatAssets = @"Assets/StatAssets/";
		public static List<(NodeType type, string name)> nodeElements = new()
			{
				(NodeType.Empty, "emptynode"),
				(NodeType.MovementSpeed, "movementspeednode"),
				(NodeType.Defence, "defencenode"),
				(NodeType.MeleeDamage, "meleedamagenode"),
				(NodeType.RangedDamage, "rangeddamagenode"),
				(NodeType.BulletDamage, "bulletdamagenode"),
				(NodeType.SummonDamage, "summondamagenode"),
				(NodeType.MeleeAttackSpeed, "meleeattackspeednode"),
				(NodeType.RangedAttackSpeed, "rangedattackspeednode"),
				(NodeType.ProjectileCount, "extraprojectilesnode"),
				(NodeType.MaxHealth, "maxhealthnode"),
				(NodeType.MaxMana, "maxmananode"),
				(NodeType.HealthRegen, "healthregennode"),
				(NodeType.Healing, "healingnode"),
				(NodeType.Poison, "poisondamagenode"),
				(NodeType.PoisonImbuement, "poisonimbuementnode"),
				(NodeType.CriticalHitChance, "critchancenode"),
				(NodeType.CriticalHitDamage, "critdamagenode"),
				(NodeType.MAJOR_RighteousFire, "righteousfirenode")
			};
			public static List<(NodeType type, string name)> statElements = new()
			{
				(NodeType.MovementSpeed, "stat_icon_movespeed"),
				(NodeType.Defence, "stat_icon_defence"),
				(NodeType.MeleeDamage, "stat_icon_melee_damage"),
				(NodeType.LifeSteal, "stat_icon_lifesteal"),
				(NodeType.RangedDamage, "stat_icon_range_damage"),
				(NodeType.SummonDamage, "stat_icon_summoner_damage"),
				(NodeType.BulletDamage, "stat_icon_bulletdamage"),
				(NodeType.MeleeAttackSpeed, "stat_icon_melee_attackspeed"),
				(NodeType.RangedAttackSpeed, "stat_icon_ranged_attackspeed"),
				(NodeType.ProjectileCount, "stat_icon_extraprojectiles"),
				(NodeType.CriticalHitChance, "stat_icon_critchance"),
				(NodeType.CriticalHitDamage, "stat_icon_critdamage"),
				(NodeType.MaxHealth, "stat_icon_maxhealth"),
				(NodeType.HealthRegen, "stat_icon_healthregen"),
				(NodeType.Healing, "stat_icon_healing"),
				(NodeType.MaxMana, "stat_icon_maxmana"),
				(NodeType.PoisonImbuement, "stat_icon_poisonimbuement"),
				(NodeType.Poison, "stat_icon_poison")
			};
			public static List<(List<ConnectionDirection> directions, string name)> connectionElements = new()
			{
				(new(){ConnectionDirection.UP, ConnectionDirection.DOWN}, "connection_vertical_long"),
				(new(){ConnectionDirection.RIGHT, ConnectionDirection.LEFT}, "connection_horizontal_long"),
				(new(){ConnectionDirection.DIAGONAL_BOTTOM_LEFT, ConnectionDirection.DIAGONAL_TOP_RIGHT}, "connection_diagonal_top"),
				(new(){ConnectionDirection.DIAGONAL_BOTTOM_RIGHT, ConnectionDirection.DIAGONAL_TOP_LEFT}, "connection_diagonal_bottom")
			};
    }
    public enum NodeType
    {
        Empty,
        Defence,
        MeleeDamage,
        BulletDamage,
        RangedDamage,
        MagicDamage,
        ShadowDamage,
        SummonDamage,
        FireDamage,
        PoisonImbuement,
        MeleeAttackSpeed,
        RangedAttackSpeed,
        LifeSteal,
        MaxHealth,
        MaxMana,
        HealthRegen,
        Healing,
        Poison,
        MovementSpeed,
        ApplyBuff,
        CriticalHitChance,
        CriticalHitDamage,
        ProjectileCount,
        MAJOR_RighteousFire,
        MAJOR_MinionCreator
    }
    public enum ConnectionDirection
    {
        UP,
        DOWN,
        RIGHT,
        LEFT,
        DIAGONAL_TOP_RIGHT,
        DIAGONAL_TOP_LEFT,
        DIAGONAL_BOTTOM_RIGHT,
        DIAGONAL_BOTTOM_LEFT
    }
}