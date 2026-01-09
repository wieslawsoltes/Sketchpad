using Sketchpad.Core.Geometry;

namespace Sketchpad.Core.Display;

public sealed class ScopeView
{
    public PagePoint Center { get; set; }
    public double HalfSize { get; set; }

    public ScopeView(PagePoint center, double halfSize)
    {
        Center = center;
        HalfSize = halfSize;
    }

    public ScopePoint PageToScope(PagePoint page)
    {
        var dx = page.X - Center.X;
        var dy = page.Y - Center.Y;
        return new ScopePoint(dx / HalfSize, dy / HalfSize);
    }

    public PagePoint ScopeToPage(ScopePoint scope)
    {
        return new PagePoint(scope.X * HalfSize + Center.X, scope.Y * HalfSize + Center.Y);
    }

    public bool IsOnScope(PagePoint page)
    {
        var dx = Math.Abs(page.X - Center.X);
        var dy = Math.Abs(page.Y - Center.Y);
        return dx <= HalfSize && dy <= HalfSize;
    }
}
