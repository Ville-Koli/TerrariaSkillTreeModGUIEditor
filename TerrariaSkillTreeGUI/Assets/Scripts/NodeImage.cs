using UnityEngine;
using UnityEngine.UIElements;

public class NodeImage : GraphImage
{
    public int id;

    public NodeImage(int id)
    {
        this.id = id;
    }
    
    public override void Resize(Vector2 distance)
    {
        base.Resize(distance);
    }
}