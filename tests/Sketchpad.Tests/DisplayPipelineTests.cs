using System;
using System.Linq;
using Sketchpad.Core.Display;
using Xunit;

namespace Sketchpad.Tests;

public class DisplayPipelineTests
{
    [Fact]
    public void GetFrameSpots_InterlaceFiltersByStride()
    {
        var file = new DisplayFile();
        for (var i = 0; i < 10; i++)
        {
            file.Add(new DisplaySpot(i, 0, i + 1, false));
        }

        var settings = new DisplaySettings { InterlaceStride = 3 };
        var pipeline = new DisplayPipeline();
        var frame = pipeline.GetFrameSpots(file, settings, frameIndex: 1, new Random(1));

        var owners = frame.Select(s => s.OwnerId).ToArray();
        Assert.Equal(new[] { 2, 5, 8 }, owners);
    }

    [Fact]
    public void GetFrameSpots_TwinkleShufflesButPreservesElements()
    {
        var file = new DisplayFile();
        for (var i = 0; i < 6; i++)
        {
            file.Add(new DisplaySpot(i, 0, i + 1, false));
        }

        var settings = new DisplaySettings { TwinkleEnabled = true };
        var pipeline = new DisplayPipeline();
        var frame = pipeline.GetFrameSpots(file, settings, frameIndex: 0, new Random(123));

        var owners = frame.Select(s => s.OwnerId).OrderBy(id => id).ToArray();
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, owners);
    }
}
