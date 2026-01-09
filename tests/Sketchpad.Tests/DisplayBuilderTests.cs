using Sketchpad.Core.Display;
using Sketchpad.Core.Geometry;
using Sketchpad.Core.Scene;
using Xunit;

namespace Sketchpad.Tests;

public class DisplayBuilderTests
{
    [Fact]
    public void Build_GeneratesSpotsForScene()
    {
        var scene = SketchpadScene.CreateDemo();
        var builder = new DisplayBuilder();
        var file = new DisplayFile();
        var scope = new ScopeView(new PagePoint(0, 0), 1.0);

        builder.Build(scene.CurrentPicture, scope, file);

        Assert.NotEmpty(file.Spots);
        Assert.Contains(file.Spots, spot => spot.OwnerId > 0);
    }
}
