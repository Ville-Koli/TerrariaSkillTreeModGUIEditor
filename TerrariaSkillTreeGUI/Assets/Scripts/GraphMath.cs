using UnityEngine;

public static class GraphMath
{
    public static void UpdateElement(GraphImage image, Vector2 baseLocation, float scalar, Vector2 panned, Vector2 mouseDelta)
    {
        image.style.width = image.baseWidth * scalar;
        image.style.height = image.baseHeight * scalar;

        image.style.left = scalar * (baseLocation.x + panned.x) + mouseDelta.x;
        image.style.top = scalar * (baseLocation.y + panned.y) + mouseDelta.y;
    }    
}