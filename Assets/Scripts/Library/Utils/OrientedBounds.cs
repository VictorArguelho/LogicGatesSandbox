using UnityEngine;

public readonly struct OrientedBounds
{
    public readonly Vector2 Center { get; }
    public readonly Vector2 AxisX { get; }
    public readonly Vector2 AxisY { get; }
    public readonly Vector2 HalfExtents { get; }

    public OrientedBounds(
        Vector2 center,
        Vector2 axisX,
        Vector2 axisY,
        Vector2 halfExtents
    )
    {
        Center = center;
        AxisX = axisX.normalized;
        AxisY = axisY.normalized;
        HalfExtents = halfExtents;
    }

    public OrientedBounds(Bounds bounds)
    {
        Center = bounds.center;
        AxisX = Vector2.right;
        AxisY = Vector2.up;
        HalfExtents = bounds.extents;
    }

    public static implicit operator OrientedBounds(Bounds bounds)
    {
        return new OrientedBounds(bounds);
    }

    public bool ContainsPoint(Vector2 point)
    {
        Vector2 relative = point - Center;

        float x = Mathf.Abs(Vector2.Dot(relative, AxisX));
        float y = Mathf.Abs(Vector2.Dot(relative, AxisY));

        return x <= HalfExtents.x &&
               y <= HalfExtents.y;
    }

    public bool Intersects(OrientedBounds other)
    {
        return OverlapsOnAxis(this, other, AxisX) &&
               OverlapsOnAxis(this, other, AxisY) &&
               OverlapsOnAxis(this, other, other.AxisX) &&
               OverlapsOnAxis(this, other, other.AxisY);
    }

    public bool Intersects(Bounds bounds)
    {
        return Intersects(new OrientedBounds(bounds));
    }

    private static bool OverlapsOnAxis(
        OrientedBounds a,
        OrientedBounds b,
        Vector2 axis
    )
    {
        Vector2 difference = b.Center - a.Center;

        float distance = Mathf.Abs(Vector2.Dot(difference, axis));

        float radiusA =
            a.HalfExtents.x * Mathf.Abs(Vector2.Dot(a.AxisX, axis)) +
            a.HalfExtents.y * Mathf.Abs(Vector2.Dot(a.AxisY, axis));

        float radiusB =
            b.HalfExtents.x * Mathf.Abs(Vector2.Dot(b.AxisX, axis)) +
            b.HalfExtents.y * Mathf.Abs(Vector2.Dot(b.AxisY, axis));

        return distance <= radiusA + radiusB;
    }
}