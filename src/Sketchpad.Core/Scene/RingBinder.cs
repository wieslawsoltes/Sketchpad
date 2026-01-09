using Sketchpad.Core.Model;
using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Scene;

public static class RingBinder
{
    public static void AddToPicture(PictureBlock picture, Block part)
    {
        var node = part switch
        {
            LineBlock line => line.PictureOwner,
            CircleBlock circle => circle.PictureOwner,
            PointBlock point => point.PictureOwner,
            InstanceBlock instance => instance.PictureOwner,
            TextBlock text => text.PictureOwner,
            DigitsBlock digits => digits.PictureOwner,
            DummyBlock dummy => dummy.PictureOwner,
            ConstraintBlock constraint => constraint.PictureOwner,
            ScalarBlock scalar => scalar.PictureOwner,
            _ => throw new InvalidOperationException($"Unsupported part {part.Kind}")
        };

        RingOps.PutRight(node, picture.Parts);
    }

    public static void AttachLineStart(LineBlock line, PointBlock point)
    {
        line.StartPointRef = point;
        RingOps.PutRight(line.StartPoint, point.Lines);
    }

    public static void AttachLineEnd(LineBlock line, PointBlock point)
    {
        line.EndPointRef = point;
        RingOps.PutRight(line.EndPoint, point.Lines);
    }

    public static void AttachCircleStart(CircleBlock circle, PointBlock point)
    {
        circle.StartPointRef = point;
        RingOps.PutRight(circle.StartPoint, point.Lines);
    }

    public static void AttachCircleEnd(CircleBlock circle, PointBlock point)
    {
        circle.EndPointRef = point;
        RingOps.PutRight(circle.EndPoint, point.Lines);
    }

    public static void AttachCircleCenter(CircleBlock circle, PointBlock point)
    {
        circle.CenterPointRef = point;
        RingOps.PutRight(circle.CenterPoint, point.Lines);
    }
}
