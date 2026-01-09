namespace Sketchpad.Core.Display;

public sealed class DisplaySettings
{
    public bool TwinkleEnabled { get; set; }
    public int InterlaceStride { get; set; } = 1;
    public bool ShowMoving { get; set; } = true;
    public bool ShowStatic { get; set; } = true;
}
