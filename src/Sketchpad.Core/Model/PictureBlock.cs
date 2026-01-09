using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class PictureBlock : Block
{
    public RingNode Type { get; }
    public RingNode PictureBlocks { get; }
    public RingNode Parts { get; }
    public RingNode PictureOwner { get; }
    public RingNode MovingParts { get; }
    public RingNode Attachers { get; }
    public RingNode Instances { get; }

    public double Size { get; set; }
    public string? Name { get; set; }
    public Transform4 SavedTransform { get; set; }

    public PictureBlock(int id)
        : base(id, BlockKind.Picture)
    {
        Type = new RingNode(this, "TYPE");
        PictureBlocks = new RingNode(this, "PICBLKS");
        Parts = new RingNode(this, "PPART");
        PictureOwner = new RingNode(this, "PWHOS");
        MovingParts = new RingNode(this, "PPARTM");
        Attachers = new RingNode(this, "PATAP");
        Instances = new RingNode(this, "PINS");
    }
}
