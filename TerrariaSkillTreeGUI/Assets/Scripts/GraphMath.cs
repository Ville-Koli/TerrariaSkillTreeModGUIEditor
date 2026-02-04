using Runeforge.Content.SkillTree;
using UnityEngine;

public static class GraphMath
{
    public static ConnectionDirection[] inverse =
    {
        ConnectionDirection.DOWN,
        ConnectionDirection.UP,
        ConnectionDirection.LEFT,
        ConnectionDirection.RIGHT,
        ConnectionDirection.DIAGONAL_BOTTOM_LEFT,
        ConnectionDirection.DIAGONAL_BOTTOM_RIGHT,
        ConnectionDirection.DIAGONAL_TOP_LEFT,
        ConnectionDirection.DIAGONAL_TOP_RIGHT
    };

    public static void UpdateElement(GraphImage image, Vector2 baseLocation, float scalar, Vector2 panned, Vector2 mouseDelta)
    {
        image.style.width = image.baseWidth * scalar;
        image.style.height = image.baseHeight * scalar;

        image.style.left = scalar * baseLocation.x + panned.x + mouseDelta.x;
        image.style.top = scalar * baseLocation.y + panned.y + mouseDelta.y;
    }

    public static Vector2 GetLocation(ConnectionDirection direction, Vector2 location)
    {
        (int x, int y)[] matrix =
        {
            (0, -1),
            (0, 1),
            (1, 0),
            (-1, 0),
            (1, -1),
            (-1, -1),
            (1, 1),
            (-1, 1)
        };

        (int x, int y) coefficients = matrix[(int)direction];
        int multiplier = 200;

        return location + new Vector2(coefficients.x, coefficients.y) * multiplier;
    }


    public static ConnectionDirection ReverseDirection(ConnectionDirection direction)
    {
        return inverse[(int)direction];
    }
}