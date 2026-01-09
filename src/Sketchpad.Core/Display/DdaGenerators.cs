using Sketchpad.Core.Geometry;

namespace Sketchpad.Core.Display;

public static class DdaGenerators
{
    public const int DefaultStepsPerUnit = 512;

    public static IEnumerable<DisplaySpot> GenerateLine(
        ScopePoint start,
        ScopePoint end,
        int ownerId,
        bool isMoving,
        int stepsPerUnit = DefaultStepsPerUnit)
    {
        var dx = end.X - start.X;
        var dy = end.Y - start.Y;
        var length = Math.Max(Math.Abs(dx), Math.Abs(dy));
        var steps = Math.Max(1, (int)Math.Ceiling(length * stepsPerUnit));

        for (var i = 0; i <= steps; i++)
        {
            var t = (double)i / steps;
            var x = start.X + dx * t;
            var y = start.Y + dy * t;
            yield return new DisplaySpot(x, y, ownerId, isMoving);
        }
    }

    public static IEnumerable<DisplaySpot> GenerateCircleArc(
        ScopePoint center,
        ScopePoint start,
        double sweepRadians,
        int ownerId,
        bool isMoving,
        int stepsPerUnit = DefaultStepsPerUnit)
    {
        var radius = Math.Sqrt(
            (start.X - center.X) * (start.X - center.X) +
            (start.Y - center.Y) * (start.Y - center.Y));

        var arcLength = Math.Abs(sweepRadians) * radius;
        var steps = Math.Max(1, (int)Math.Ceiling(arcLength * stepsPerUnit));
        var step = sweepRadians / steps;

        var x = start.X;
        var y = start.Y;

        for (var i = 0; i <= steps; i++)
        {
            yield return new DisplaySpot(x, y, ownerId, isMoving);

            var dx = (y - center.Y) / Math.Max(radius, double.Epsilon);
            x += dx * step;
            var dy = (x - center.X) / Math.Max(radius, double.Epsilon);
            y -= dy * step;
        }
    }
}
