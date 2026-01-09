namespace Sketchpad.Core.Model;

public abstract class Block
{
    public int Id { get; }
    public BlockKind Kind { get; }

    protected Block(int id, BlockKind kind)
    {
        Id = id;
        Kind = kind;
    }
}
