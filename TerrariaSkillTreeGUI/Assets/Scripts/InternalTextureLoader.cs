using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using Runeforge.Content.SkillTree;
using Unity.VisualScripting;
using UnityEngine;

public class InternalTextureLoader : MonoBehaviour
{
    private static TextureManager textureManager;
    void Awake()
    {
        if(GetTextureManager() != null) return;

        textureManager = new();

        foreach(var node in SkillTreeData.nodeElements)
        {
            string active = Path.Combine(SkillTreeData.pathToNodeAssets, "active_" + node.name);
            string inactive = Path.Combine(SkillTreeData.pathToNodeAssets, "inactive_" + node.name);
            Debug.Log($"[Internal Texture Loader] Loading path: {active}!");
            Texture2D activeTexture = Resources.Load<Texture2D>(active);
            Texture2D inactiveTexture = Resources.Load<Texture2D>(inactive);
            textureManager.AddNode(node.type, activeTexture, inactiveTexture);
            Debug.Log($"[Internal Texture Loader] Loaded node of type: {node.type} loaded: {activeTexture != null} {inactiveTexture != null}!");
        }
        foreach(var directionElement in SkillTreeData.connectionElements)
        {
            string active = Path.Combine(SkillTreeData.pathToUIElements, "active_" + directionElement.name);
            string inactive = Path.Combine(SkillTreeData.pathToUIElements, "inactive_" + directionElement.name);
            Texture2D active_dir = Resources.Load<Texture2D>(active);
            Texture2D inactive_dir = Resources.Load<Texture2D>(inactive);
            foreach(var direction in directionElement.directions)
            {
                textureManager.AddDirection(direction, active_dir, inactive_dir);
                Debug.Log($"[Internal Texture Loader] Loaded direction of type: {direction} {active_dir != null} {inactive_dir != null}!");
            }
        }
        foreach(var stat in SkillTreeData.statElements)
        {
            string icon = Path.Combine(SkillTreeData.pathToStatAssets, stat.name);
            textureManager.AddStat(stat.type, Resources.Load<Texture2D>(icon));
            Debug.Log($"[Internal Texture Loader] Loaded stat of type: {stat.type}!");
        }
    }

    public static TextureManager GetTextureManager() => textureManager;
}
