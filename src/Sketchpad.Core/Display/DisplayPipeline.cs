namespace Sketchpad.Core.Display;

public sealed class DisplayPipeline
{
    public IReadOnlyList<DisplaySpot> GetFrameSpots(
        DisplayFile file,
        DisplaySettings settings,
        int frameIndex,
        Random random)
    {
        var filtered = FilterSpots(file, settings);
        if (filtered.Count == 0)
        {
            return Array.Empty<DisplaySpot>();
        }

        var ordered = settings.TwinkleEnabled
            ? Shuffle(filtered, random)
            : filtered;

        if (settings.InterlaceStride <= 1)
        {
            return ordered;
        }

        return Interlace(ordered, frameIndex, settings.InterlaceStride);
    }

    private static List<DisplaySpot> FilterSpots(DisplayFile file, DisplaySettings settings)
    {
        var result = new List<DisplaySpot>(file.Spots.Count);
        foreach (var spot in file.Spots)
        {
            if (spot.IsMoving && !settings.ShowMoving)
            {
                continue;
            }

            if (!spot.IsMoving && !settings.ShowStatic)
            {
                continue;
            }

            result.Add(spot);
        }

        return result;
    }

    private static IReadOnlyList<DisplaySpot> Shuffle(IReadOnlyList<DisplaySpot> input, Random random)
    {
        var list = input.ToList();
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        return list;
    }

    private static IReadOnlyList<DisplaySpot> Interlace(IReadOnlyList<DisplaySpot> input, int frameIndex, int stride)
    {
        var offset = ((frameIndex % stride) + stride) % stride;
        var result = new List<DisplaySpot>(input.Count / stride + 1);
        for (var i = 0; i < input.Count; i++)
        {
            if (i % stride == offset)
            {
                result.Add(input[i]);
            }
        }

        return result;
    }
}
