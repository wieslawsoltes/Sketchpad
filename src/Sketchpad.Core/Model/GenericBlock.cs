using Sketchpad.Core.Ring;

namespace Sketchpad.Core.Model;

public sealed class GenericBlock : Block
{
    public RingNode Type { get; }
    public RingNode SpecB { get; }
    public string Name { get; set; }

    public Action<Block>? Display { get; set; }
    public Action<Block>? HowBig { get; set; }
    public Action<Block>? MoveIt { get; set; }

    public int Size { get; set; }
    public int KindCode { get; set; }
    public int TupleSize { get; set; }
    public int VarLoc { get; set; }

    public GenericBlock(int id, BlockKind kind, string name)
        : base(id, kind)
    {
        Name = name;
        Type = new RingNode(this, "TYPE");
        SpecB = new RingNode(this, "SPECB");
    }
}
