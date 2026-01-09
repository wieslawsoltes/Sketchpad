using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class DummyBlock : Block
{
    public RingNode Type { get; }
    public RingNode Attacher { get; }
    public RingNode PictureOwner { get; }
    public RingNode Order { get; }
    public RingNode FlowConstraints { get; }
    public RingNode Constraints { get; }

    public double X { get; set; }
    public double Y { get; set; }

    public DummyBlock(int id)
        : base(id, BlockKind.Dummy)
    {
        Type = new RingNode(this, "TYPE");
        Attacher = new RingNode(this, "ATATAP");
        PictureOwner = new RingNode(this, "BWHOS");
        Order = new RingNode(this, "VORD");
        FlowConstraints = new RingNode(this, "VFLW");
        Constraints = new RingNode(this, "VCON");
    }
}
