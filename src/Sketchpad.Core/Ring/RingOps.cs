namespace Sketchpad.Core.Ring;

public static class RingOps
{
    public static void Take(RingNode node)
    {
        if (node.IsAlone)
        {
            return;
        }

        var left = node.Left!;
        var right = node.Right!;
        left.Right = right;
        right.Left = left;
        node.Left = node;
        node.Right = node;
    }

    public static void PutLeft(RingNode node, RingNode member)
    {
        EnsureDetached(node);
        if (ReferenceEquals(node, member))
        {
            throw new InvalidOperationException("Cannot insert a node relative to itself.");
        }

        var left = member.Left!;
        left.Right = node;
        node.Left = left;
        node.Right = member;
        member.Left = node;
    }

    public static void PutRight(RingNode node, RingNode member)
    {
        EnsureDetached(node);
        if (ReferenceEquals(node, member))
        {
            throw new InvalidOperationException("Cannot insert a node relative to itself.");
        }

        var right = member.Right!;
        member.Right = node;
        node.Left = member;
        node.Right = right;
        right.Left = node;
    }

    public static void MoveLeft(RingNode node, RingNode member)
    {
        if (ReferenceEquals(node, member))
        {
            return;
        }

        Take(node);
        PutLeft(node, member);
    }

    public static void MoveRight(RingNode node, RingNode member)
    {
        if (ReferenceEquals(node, member))
        {
            return;
        }

        Take(node);
        PutRight(node, member);
    }

    public static void ChangeLeft(RingNode node, RingNode member) => MoveLeft(node, member);

    public static void ChangeRight(RingNode node, RingNode member) => MoveRight(node, member);

    public static void CombineLeft(RingNode henSource, RingNode memberTarget)
    {
        if (henSource.IsAlone)
        {
            return;
        }

        var first = henSource.Right!;
        var last = henSource.Left!;

        henSource.Left = henSource;
        henSource.Right = henSource;

        var targetLeft = memberTarget.Left!;
        targetLeft.Right = first;
        first.Left = targetLeft;
        last.Right = memberTarget;
        memberTarget.Left = last;
    }

    public static void CombineRight(RingNode henSource, RingNode memberTarget)
    {
        if (henSource.IsAlone)
        {
            return;
        }

        var first = henSource.Right!;
        var last = henSource.Left!;

        henSource.Left = henSource;
        henSource.Right = henSource;

        var targetRight = memberTarget.Right!;
        memberTarget.Right = first;
        first.Left = memberTarget;
        last.Right = targetRight;
        targetRight.Left = last;
    }

    public static IEnumerable<RingNode> IterateRight(RingNode hen)
    {
        if (hen.IsAlone)
        {
            yield break;
        }

        var current = hen.Right!;
        while (!ReferenceEquals(current, hen))
        {
            var next = current.Right!;
            yield return current;
            current = next;
        }
    }

    public static IEnumerable<RingNode> IterateLeft(RingNode hen)
    {
        if (hen.IsAlone)
        {
            yield break;
        }

        var current = hen.Left!;
        while (!ReferenceEquals(current, hen))
        {
            var next = current.Left!;
            yield return current;
            current = next;
        }
    }

    public static IEnumerable<RingNode> IterateRightInsertable(RingNode hen)
    {
        if (hen.IsAlone)
        {
            yield break;
        }

        var current = hen.Right!;
        while (!ReferenceEquals(current, hen))
        {
            yield return current;
            if (current.IsAlone)
            {
                throw new InvalidOperationException("Cannot delete the current node during insertable iteration.");
            }

            current = current.Right!;
        }
    }

    public static IEnumerable<RingNode> IterateLeftInsertable(RingNode hen)
    {
        if (hen.IsAlone)
        {
            yield break;
        }

        var current = hen.Left!;
        while (!ReferenceEquals(current, hen))
        {
            yield return current;
            if (current.IsAlone)
            {
                throw new InvalidOperationException("Cannot delete the current node during insertable iteration.");
            }

            current = current.Left!;
        }
    }

    private static void EnsureDetached(RingNode node)
    {
        if (!node.IsAlone)
        {
            throw new InvalidOperationException("Node already belongs to a ring.");
        }
    }
}
