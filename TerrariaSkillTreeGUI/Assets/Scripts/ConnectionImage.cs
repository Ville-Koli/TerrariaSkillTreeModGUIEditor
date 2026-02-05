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

    public override void Resize(Vector2 distance)
    {
        base.Resize(distance);
    }
}