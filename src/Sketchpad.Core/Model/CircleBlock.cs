using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class CircleBlock : Block
{
    public RingNode Type { get; }
    public RingNode Attacher { get; }
    public RingNode PictureOwner { get; }
    public RingNode Order { get; }
    public RingNode StartPoint { get; }
    public RingNode EndPoint { get; }
    public RingNode CenterPoint { get; }

    public PointBlock? StartPointRef { get; set; }
    public PointBlock? EndPointRef { get; set; }
    public PointBlock? CenterPointRef { get; set; }

    public double ArcAngle { get; set; }
    public double Radius { get; set; }

    public CircleBlock(int id)
        : base(id, BlockKind.Circle)
    {
        Type = new RingNode(this, "TYPE");
        Attacher = new RingNode(this, "ATATAP");
        PictureOwner = new RingNode(this, "BWHOS");
        Order = new RingNode(this, "VORD");
        StartPoint = new RingNode(this, "CSP");
        EndPoint = new RingNode(this, "CEP");
        CenterPoint = new RingNode(this, "CIRCEN");
    }
}
