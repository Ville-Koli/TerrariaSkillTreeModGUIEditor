using Runeforge.Content.SkillTree;
using UnityEngine;
using UnityEngine.UIElements;

public class ConnectionImage : GraphImage
{
    public ConnectionDirection dir;

    public ConnectionImage(ConnectionDirection dir)
    {
        this.dir = dir;
    }
}