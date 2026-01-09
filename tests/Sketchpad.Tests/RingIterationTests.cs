using System.Collections.Generic;
using Sketchpad.Core.Ring;
using Xunit;

namespace Sketchpad.Tests;

public class RingIterationTests
{
    [Fact]
    public void IterateRight_AllowsDeletionOfCurrentNode()
    {
        var hen = new RingNode(null, "hen");
        var a = new RingNode(null, "a");
        var b = new RingNode(null, "b");
        var c = new RingNode(null, "c");

        RingOps.PutRight(a, hen);
        RingOps.PutLeft(b, hen);
        RingOps.PutLeft(c, hen);

        var visited = new List<string?>();
        foreach (var node in RingOps.IterateRight(hen))
        {
            visited.Add(node.Name);
            RingOps.Take(node);
        }

        Assert.True(hen.IsAlone);
        Assert.Equal(new[] { "a", "b", "c" }, visited);
    }

    [Fact]
    public void IterateRightInsertable_VisitsInsertedNodes()
    {
        var hen = new RingNode(null, "hen");
        var a = new RingNode(null, "a");
        var b = new RingNode(null, "b");
        var c = new RingNode(null, "c");

        RingOps.PutRight(a, hen);
        RingOps.PutLeft(b, hen);

        var visited = new List<string?>();
        foreach (var node in RingOps.IterateRightInsertable(hen))
        {
            visited.Add(node.Name);
            if (node.Name == "a")
            {
                RingOps.PutRight(c, node);
            }
        }

        Assert.Equal(new[] { "a", "c", "b" }, visited);
    }
}
