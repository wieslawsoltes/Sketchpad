using Sketchpad.Core.Model;
using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Scene;

public sealed class SketchpadScene
{
    public BlockStore Store { get; } = new();
    public PictureBlock CurrentPicture { get; }

    public SketchpadScene()
    {
        CurrentPicture = Store.Create(id => new PictureBlock(id));
    }

    public PointBlock CreatePoint(double x, double y)
    {
        var point = Store.Create(id => new PointBlock(id) { X = x, Y = y });
        RingBinder.AddToPicture(CurrentPicture, point);
        return point;
    }

    public LineBlock CreateLine(PointBlock start, PointBlock end)
    {
        var line = Store.Create(id => new LineBlock(id));
        RingBinder.AttachLineStart(line, start);
        RingBinder.AttachLineEnd(line, end);
        RingBinder.AddToPicture(CurrentPicture, line);
        return line;
    }

    public CircleBlock CreateCircle(PointBlock center, PointBlock start, PointBlock end, double sweepRadians)
    {
        var circle = Store.Create(id => new CircleBlock(id)
        {
            ArcAngle = sweepRadians
        });

        RingBinder.AttachCircleCenter(circle, center);
        RingBinder.AttachCircleStart(circle, start);
        RingBinder.AttachCircleEnd(circle, end);
        RingBinder.AddToPicture(CurrentPicture, circle);
        return circle;
    }

    public static SketchpadScene CreateDemo()
    {
        var scene = new SketchpadScene();
        var p1 = scene.CreatePoint(-0.8, -0.4);
        var p2 = scene.CreatePoint(0.8, -0.4);
        var p3 = scene.CreatePoint(0.0, 0.6);

        scene.CreateLine(p1, p2);
        scene.CreateLine(p2, p3);
        scene.CreateLine(p3, p1);

        var center = scene.CreatePoint(0.0, 0.0);
        var start = scene.CreatePoint(0.0, 0.75);
        scene.CreateCircle(center, start, start, Math.PI * 2.0);

        return scene;
    }
}
