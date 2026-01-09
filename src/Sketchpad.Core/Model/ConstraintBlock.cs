using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class ConstraintBlock : Block
{
    public RingNode Type { get; }
    public RingNode Attacher { get; }
    public RingNode PictureOwner { get; }
    public RingNode SatisfyVariable { get; }
    public RingNode Var1 { get; }
    public RingNode Var2 { get; }
    public RingNode Var3 { get; }
    public RingNode Var4 { get; }

    public int Variation { get; set; }

    public ConstraintBlock(int id)
        : base(id, BlockKind.Constraint)
    {
        Type = new RingNode(this, "TYPE");
        Attacher = new RingNode(this, "ATATAP");
        PictureOwner = new RingNode(this, "BWHOS");
        SatisfyVariable = new RingNode(this, "CVTS");
        Var1 = new RingNode(this, "VAR1");
        Var2 = new RingNode(this, "VAR2");
        Var3 = new RingNode(this, "VAR3");
        Var4 = new RingNode(this, "VAR4");
    }
}
