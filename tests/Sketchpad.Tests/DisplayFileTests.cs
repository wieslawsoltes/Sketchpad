using System.Linq;
using Sketchpad.Core.Display;
using Sketchpad.Core.Geometry;
using Xunit;

namespace Sketchpad.Tests;

public class DisplayFileTests
{
    [Fact]
    public void TwinkleScramble_PreservesAllSpots()
    {
        var file = new DisplayFile();
        file.Add(new DisplaySpot(0, 0, 1, false));
        file.Add(new DisplaySpot(1, 0, 2, false));
        file.Add(new DisplaySpot(2, 0, 3, false));
        file.Add(new DisplaySpot(3, 0, 4, false));

        var original = file.Spots.ToArray();
        file.TwinkleScramble(new Random(42));
        var scrambled = file.Spots.ToArray();

        Assert.Equal(original.Length, scrambled.Length);
        Assert.True(original.OrderBy(s => s.OwnerId).SequenceEqual(scrambled.OrderBy(s => s.OwnerId)));
    }

    [Fact]
    public void GenerateLine_IncludesStartAndEnd()
    {
        var start = new ScopePoint(-1, -1);
        var end = new ScopePoint(1, 1);
        var spots = DdaGenerators.GenerateLine(start, end, 10, false).ToList();

        Assert.NotEmpty(spots);
        Assert.Equal(start.X, spots.First().X, 10);
        Assert.Equal(start.Y, spots.First().Y, 10);
        Assert.Equal(end.X, spots.Last().X, 10);
        Assert.Equal(end.Y, spots.Last().Y, 10);
    }
}
