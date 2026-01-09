using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class ScalarBlock : Block
{
    public RingNode Type { get; }
    public RingNode Attacher { get; }
    public RingNode PictureOwner { get; }
    public RingNode Order { get; }
    public RingNode Variables { get; }
    public RingNode Constraints { get; }
    public RingNode Digits { get; }

    public double Value { get; set; }

    public ScalarBlock(int id)
        : base(id, BlockKind.Scalar)
    {
        Type = new RingNode(this, "TYPE");
        Attacher = new RingNode(this, "ATATAP");
        PictureOwner = new RingNode(this, "BWHOS");
        Order = new RingNode(this, "VORD");
        Variables = new RingNode(this, "VFINI");
        Constraints = new RingNode(this, "VCON");
        Digits = new RingNode(this, "SSHOW");
    }
}
