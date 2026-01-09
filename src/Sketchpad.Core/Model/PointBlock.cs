using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class PointBlock : Block
{
    public RingNode Type { get; }
    public RingNode Attacher { get; }
    public RingNode PictureOwner { get; }
    public RingNode Order { get; }
    public RingNode FlowConstraints { get; }
    public RingNode Constraints { get; }
    public RingNode Lines { get; }
    public RingNode InstancePointConstraints { get; }

    public double X { get; set; }
    public double Y { get; set; }

    public PointBlock(int id)
        : base(id, BlockKind.Point)
    {
        Type = new RingNode(this, "TYPE");
        Attacher = new RingNode(this, "ATATAP");
        PictureOwner = new RingNode(this, "BWHOS");
        Order = new RingNode(this, "VORD");
        FlowConstraints = new RingNode(this, "VFLW");
        Constraints = new RingNode(this, "VCON");
        Lines = new RingNode(this, "PLS");
        InstancePointConstraints = new RingNode(this, "IPCOTP");
    }
}
