namespace Sketchpad.Core.Model;

public sealed class BlockStore
{
    private readonly List<Block> _blocks = new();

    public IReadOnlyList<Block> Blocks => _blocks;

    public T Create<T>(Func<int, T> factory) where T : Block
    {
        var id = _blocks.Count + 1;
        var block = factory(id);
        _blocks.Add(block);
        return block;
    }

    public Block Get(int id)
    {
        if (id < 1 || id > _blocks.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        return _blocks[id - 1];
    }
}
