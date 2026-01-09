using System.Collections.Generic;
using System.Linq;
using Sketchpad.Core.Ring;
using Xunit;

namespace Sketchpad.Tests;

public class RingOperationsTests
{
    [Fact]
    public void PutRight_InsertsToRightOfHen()
    {
        var hen = new RingNode(null, "hen");
        var a = new RingNode(null, "a");
        var b = new RingNode(null, "b");

        RingOps.PutRight(a, hen);
        RingOps.PutRight(b, hen);

        var order = RingOps.IterateRight(hen).Select(n => n.Name).ToList();
        Assert.Equal(new[] { "b", "a" }, order);
    }

    [Fact]
    public void PutLeft_InsertsAsLast()
    {
        var hen = new RingNode(null, "hen");
        var a = new RingNode(null, "a");
        var b = new RingNode(null, "b");
        var c = new RingNode(null, "c");

        RingOps.PutRight(a, hen);
        RingOps.PutRight(b, hen);
        RingOps.PutLeft(c, hen);

        var order = RingOps.IterateRight(hen).Select(n => n.Name).ToList();
        Assert.Equal(new[] { "b", "a", "c" }, order);
    }

    [Fact]
    public void Take_RemovesNodeAndLeavesItAlone()
    {
        var hen = new RingNode(null, "hen");
        var a = new RingNode(null, "a");
        var b = new RingNode(null, "b");
        var c = new RingNode(null, "c");

        RingOps.PutRight(a, hen);
        RingOps.PutLeft(b, hen);
        RingOps.PutLeft(c, hen);

        RingOps.Take(b);

        Assert.True(b.IsAlone);
        var order = RingOps.IterateRight(hen).Select(n => n.Name).ToList();
        Assert.Equal(new[] { "a", "c" }, order);
    }

    [Fact]
    public void CombineRight_MovesSequenceAndEmptiesSource()
    {
        var targetHen = new RingNode(null, "target");
        var a = new RingNode(null, "a");
        var b = new RingNode(null, "b");

        RingOps.PutRight(a, targetHen);
        RingOps.PutLeft(b, targetHen);

        var sourceHen = new RingNode(null, "source");
        var d = new RingNode(null, "d");
        var e = new RingNode(null, "e");
        RingOps.PutRight(d, sourceHen);
        RingOps.PutLeft(e, sourceHen);

        RingOps.CombineRight(sourceHen, targetHen);

        Assert.True(sourceHen.IsAlone);
        var order = RingOps.IterateRight(targetHen).Select(n => n.Name).ToList();
        Assert.Equal(new[] { "d", "e", "a", "b" }, order);
    }
}
