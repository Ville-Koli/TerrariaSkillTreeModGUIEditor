using System;
using UnityEngine;
using UnityEngine.UIElements;

public class GraphImage : Image
{
    public float baseWidth;
    public float baseHeight;
    public Vector3 previousPosition;
    private bool baseCalculated = false;

    public virtual void Resize(Vector2 distance)
    {
        throw new NotSupportedException("Not supported operation!");
    }

    public void CalculateBase(Vector2 baseLocation, float scalar, Vector2 panned)
    {
        if (!baseCalculated)
        {
            baseWidth = resolvedStyle.width;
            baseHeight = resolvedStyle.height;
            Debug.Log("[Node Image] base calculated: "+  baseWidth + " ," + baseHeight + " | " + previousPosition);  
            baseCalculated = true; 
            GraphMath.UpdateElement(this, baseLocation, scalar, panned, Vector2.zero);
        }
    }
}