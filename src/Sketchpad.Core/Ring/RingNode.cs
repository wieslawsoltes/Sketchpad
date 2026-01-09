namespace Sketchpad.Core.Ring;

public sealed class RingNode
{
    public RingNode? Left { get; internal set; }
    public RingNode? Right { get; internal set; }
    public object? Owner { get; }
    public string? Name { get; }

    public RingNode(object? owner, string? name = null)
    {
        Owner = owner;
        Name = name;
        Left = this;
        Right = this;
    }

    public bool IsAlone => Left == this && Right == this;

    public override string ToString() => Name ?? base.ToString() ?? string.Empty;
}
