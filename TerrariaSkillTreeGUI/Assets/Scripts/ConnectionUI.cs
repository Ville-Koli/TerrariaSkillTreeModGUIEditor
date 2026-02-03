using Runeforge.Content.SkillTree;
using UnityEngine;

public class ConnectionUI : BaseUI
{
    private ConnectionImage connectionImage;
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
    public ConnectionImage GetImage() => connectionImage;
    public void SetImage(ConnectionImage connectionImage) => this.connectionImage = connectionImage;
    public int GetFrom() => idFrom;
    public int GetTo() => idTo;
    public ConnectionDirection GetDirection() => dir;
    public ConnectionUI Clone()
    {
        return new ConnectionUI(location, idFrom, idTo, dir);
    }
}