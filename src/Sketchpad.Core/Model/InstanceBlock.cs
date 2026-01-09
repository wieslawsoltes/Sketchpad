using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class InstanceBlock : Block
{
    public RingNode Type { get; }
    public RingNode Attacher { get; }
    public RingNode PictureOwner { get; }
    public RingNode Order { get; }
    public RingNode FlowConstraints { get; }
    public RingNode Constraints { get; }
    public RingNode PictureRef { get; }

    public double SizeCos { get; set; }
    public double SizeSin { get; set; }
    public double X { get; set; }
    public double Y { get; set; }

    public InstanceBlock(int id)
        : base(id, BlockKind.Instance)
    {
        Type = new RingNode(this, "TYPE");
        Attacher = new RingNode(this, "ATATAP");
        PictureOwner = new RingNode(this, "BWHOS");
        Order = new RingNode(this, "VORD");
        FlowConstraints = new RingNode(this, "VFLW");
        Constraints = new RingNode(this, "VCON");
        PictureRef = new RingNode(this, "LWHAT");
    }
}
