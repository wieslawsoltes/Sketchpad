using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class LineBlock : Block
{
    public RingNode Type { get; }
    public RingNode Attacher { get; }
    public RingNode PictureOwner { get; }
    public RingNode Order { get; }
    public RingNode StartPoint { get; }
    public RingNode EndPoint { get; }

    public PointBlock? StartPointRef { get; set; }
    public PointBlock? EndPointRef { get; set; }

    public LineBlock(int id)
        : base(id, BlockKind.Line)
    {
        Type = new RingNode(this, "TYPE");
        Attacher = new RingNode(this, "ATATAP");
        PictureOwner = new RingNode(this, "BWHOS");
        Order = new RingNode(this, "VORD");
        StartPoint = new RingNode(this, "LSP");
        EndPoint = new RingNode(this, "LEP");
    }
}
