namespace Sketchpad.Core.Display;

public sealed class DisplayFile
{
    private readonly List<DisplaySpot> _spots = new();

    public IReadOnlyList<DisplaySpot> Spots => _spots;

    public void Clear() => _spots.Clear();

    public void EnsureCapacity(int capacity) => _spots.Capacity = Math.Max(_spots.Capacity, capacity);

    public void Add(DisplaySpot spot) => _spots.Add(spot);

    public void AddRange(IEnumerable<DisplaySpot> spots)
    {
        foreach (var spot in spots)
        {
            _spots.Add(spot);
        }
    }

    public void TwinkleScramble(Random random)
    {
        for (var i = 0; i < _spots.Count; i++)
        {
            var j = random.Next(_spots.Count);
            (_spots[i], _spots[j]) = (_spots[j], _spots[i]);
        }
    }

    public IEnumerable<DisplaySpot> EnumerateInterlaced(int frameIndex, int stride)
    {
        if (stride <= 1)
        {
            return _spots;
        }

        var offset = ((frameIndex % stride) + stride) % stride;
        return _spots.Where((_, index) => index % stride == offset);
    }
}
