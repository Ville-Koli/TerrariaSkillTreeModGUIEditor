using Runeforge.Content.SkillTree;
using UnityEngine;
public class ConnectionImport : BaseUI
{
    private ConnectionImage connectionImage;
    private Vector2 location;
    private int from;
    private int to;
    private ConnectionDirection dir;
    public ConnectionImport(Vector2 location, int from, int to, ConnectionDirection dir) : base(location)
    {
        this.location = location;
        this.dir = dir;
        this.from = from;
        this.to = to;
    }
    public ConnectionImage GetImage() => connectionImage;
    public void SetImage(ConnectionImage connectionImage) => this.connectionImage = connectionImage;
    public int GetFrom() => from;
    public int GetTo() => to;
    public ConnectionDirection GetDirection() => dir;
    public ConnectionImport Clone()
    {
        return new ConnectionImport(location, from, to, dir);
    }
}

public class ConnectionUI : BaseUI
{
    private ConnectionImage connectionImage;
    private Vector2 location;
    private NodeUI from;
    private NodeUI to;
    private ConnectionDirection dir;
    public ConnectionUI(Vector2 location, NodeUI from, NodeUI to, ConnectionDirection dir) : base(location)
    {
        this.location = location;
        this.dir = dir;
        this.from = from;
        this.to = to;
    }
    public ConnectionImage GetImage() => connectionImage;
    public void SetImage(ConnectionImage connectionImage)
    {
        this.connectionImage = connectionImage;
        from.GetNeigbhours()[dir].connectionImage = connectionImage;
        to.GetNeigbhours()[GraphMath.ReverseDirection(dir)].connectionImage = connectionImage;
    }
    public void SetImage(Texture2D image) => this.connectionImage.image = image;
    public NodeUI GetFrom() => from;
    public NodeUI GetTo() => to;
    public ConnectionDirection GetDirection() => dir;
    public ConnectionUI Clone()
    {
        ConnectionUI clone = new ConnectionUI(location, from, to, dir);
        clone.SetImage(connectionImage);
        return clone;
    }
}