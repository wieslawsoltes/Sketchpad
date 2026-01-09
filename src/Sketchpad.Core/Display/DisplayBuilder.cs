using Sketchpad.Core.Geometry;
using Sketchpad.Core.Model;
using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Display;

public sealed class DisplayBuilder
{
    public void Build(PictureBlock picture, ScopeView scope, DisplayFile file)
    {
        file.Clear();

        foreach (var node in RingOps.IterateRight(picture.Parts))
        {
            if (node.Owner is null)
            {
                continue;
            }

            switch (node.Owner)
            {
                case LineBlock line:
                    RenderLine(line, scope, file);
                    break;
                case CircleBlock circle:
                    RenderCircle(circle, scope, file);
                    break;
                case PointBlock point:
                    RenderPoint(point, scope, file);
                    break;
            }
        }
    }

    private static void RenderLine(LineBlock line, ScopeView scope, DisplayFile file)
    {
        if (line.StartPointRef is null || line.EndPointRef is null)
        {
            return;
        }

        var start = scope.PageToScope(new PagePoint(line.StartPointRef.X, line.StartPointRef.Y));
        var end = scope.PageToScope(new PagePoint(line.EndPointRef.X, line.EndPointRef.Y));

        foreach (var spot in DdaGenerators.GenerateLine(start, end, line.Id, false))
        {
            if (IsOnScope(spot))
            {
                file.Add(spot);
            }
        }
    }

    private static void RenderCircle(CircleBlock circle, ScopeView scope, DisplayFile file)
    {
        if (circle.CenterPointRef is null || circle.StartPointRef is null)
        {
            return;
        }

        var center = scope.PageToScope(new PagePoint(circle.CenterPointRef.X, circle.CenterPointRef.Y));
        var start = scope.PageToScope(new PagePoint(circle.StartPointRef.X, circle.StartPointRef.Y));
        var sweep = circle.ArcAngle == 0 ? Math.PI * 2.0 : circle.ArcAngle;

        foreach (var spot in DdaGenerators.GenerateCircleArc(center, start, sweep, circle.Id, false))
        {
            if (IsOnScope(spot))
            {
                file.Add(spot);
            }
        }
    }

    private static void RenderPoint(PointBlock point, ScopeView scope, DisplayFile file)
    {
        var scopePoint = scope.PageToScope(new PagePoint(point.X, point.Y));
        var spot = new DisplaySpot(scopePoint.X, scopePoint.Y, point.Id, false);
        if (IsOnScope(spot))
        {
            file.Add(spot);
        }
    }

    private static bool IsOnScope(DisplaySpot spot)
    {
        return spot.X >= -1 && spot.X <= 1 && spot.Y >= -1 && spot.Y <= 1;
    }
}
