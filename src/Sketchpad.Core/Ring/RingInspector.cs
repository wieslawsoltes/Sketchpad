namespace Sketchpad.Core.Ring;

public static class RingInspector
{
    public static int CountMembers(RingNode hen)
    {
        var count = 0;
        foreach (var _ in RingOps.IterateRight(hen))
        {
            count++;
        }

        return count;
    }

    public static bool IsWellFormed(RingNode hen, int maxSteps = 10000)
    {
        if (hen.Left is null || hen.Right is null)
        {
            return false;
        }

        var steps = 0;
        var current = hen.Right!;
        while (!ReferenceEquals(current, hen))
        {
            if (current.Left is null || current.Right is null)
            {
                return false;
            }

            if (!ReferenceEquals(current.Right!.Left, current))
            {
                return false;
            }

            if (!ReferenceEquals(current.Left!.Right, current))
            {
                return false;
            }

            steps++;
            if (steps > maxSteps)
            {
                return false;
            }

            current = current.Right!;
        }

        return true;
    }
}
