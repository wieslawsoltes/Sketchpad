using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using SkiaSharp;
using Sketchpad.Core.Display;
using Sketchpad.Core.Geometry;

namespace Sketchpad.App.Controls;

public sealed class SketchpadViewport : Control
{
    public static readonly StyledProperty<DisplayFile?> DisplayFileProperty =
        AvaloniaProperty.Register<SketchpadViewport, DisplayFile?>(nameof(DisplayFile));

    public static readonly StyledProperty<bool> TwinkleEnabledProperty =
        AvaloniaProperty.Register<SketchpadViewport, bool>(nameof(TwinkleEnabled));

    public static readonly StyledProperty<int> InterlaceStrideProperty =
        AvaloniaProperty.Register<SketchpadViewport, int>(nameof(InterlaceStride), 1);

    public static readonly StyledProperty<bool> ShowMovingProperty =
        AvaloniaProperty.Register<SketchpadViewport, bool>(nameof(ShowMoving), true);

    public static readonly StyledProperty<bool> ShowStaticProperty =
        AvaloniaProperty.Register<SketchpadViewport, bool>(nameof(ShowStatic), true);

    public static readonly StyledProperty<int> FrameIndexProperty =
        AvaloniaProperty.Register<SketchpadViewport, int>(nameof(FrameIndex));

    private readonly DisplayPipeline _pipeline = new();
    private readonly Random _random = new();
    private WriteableBitmap? _bitmap;
    private PixelSize _bitmapSize;
    private bool _penVisible;
    private ScopePoint _penScope;

    public event EventHandler<PenEventArgs>? PenMoved;
    public event EventHandler<PenEventArgs>? PenPressed;

    public DisplayFile? DisplayFile
    {
        get => GetValue(DisplayFileProperty);
        set => SetValue(DisplayFileProperty, value);
    }

    public bool TwinkleEnabled
    {
        get => GetValue(TwinkleEnabledProperty);
        set => SetValue(TwinkleEnabledProperty, value);
    }

    public int InterlaceStride
    {
        get => GetValue(InterlaceStrideProperty);
        set => SetValue(InterlaceStrideProperty, Math.Max(1, value));
    }

    public bool ShowMoving
    {
        get => GetValue(ShowMovingProperty);
        set => SetValue(ShowMovingProperty, value);
    }

    public bool ShowStatic
    {
        get => GetValue(ShowStaticProperty);
        set => SetValue(ShowStaticProperty, value);
    }

    public int FrameIndex
    {
        get => GetValue(FrameIndexProperty);
        set => SetValue(FrameIndexProperty, value);
    }

    static SketchpadViewport()
    {
        AffectsRender<SketchpadViewport>(DisplayFileProperty);
        AffectsRender<SketchpadViewport>(
            TwinkleEnabledProperty,
            InterlaceStrideProperty,
            ShowMovingProperty,
            ShowStaticProperty,
            FrameIndexProperty);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var width = Math.Max(1, (int)Math.Ceiling(Bounds.Width));
        var height = Math.Max(1, (int)Math.Ceiling(Bounds.Height));
        EnsureBitmap(width, height);

        var file = DisplayFile;
        using (var framebuffer = _bitmap!.Lock())
        {
            var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var surface = SKSurface.Create(info, framebuffer.Address, framebuffer.RowBytes);
            var canvas = surface.Canvas;

            canvas.Clear(SKColors.Black);

            if (file is not null && file.Spots.Count > 0)
            {
                var settings = new DisplaySettings
                {
                    TwinkleEnabled = TwinkleEnabled,
                    InterlaceStride = InterlaceStride,
                    ShowMoving = ShowMoving,
                    ShowStatic = ShowStatic
                };

                var spots = _pipeline.GetFrameSpots(file, settings, FrameIndex, _random);
                using var paint = new SKPaint
                {
                    Color = SKColors.Lime,
                    IsAntialias = false,
                    StrokeWidth = 1
                };

                foreach (var spot in spots)
                {
                    var x = (spot.X * 0.5 + 0.5) * width;
                    var y = (-spot.Y * 0.5 + 0.5) * height;
                    canvas.DrawPoint((float)x, (float)y, paint);
                }
            }

            if (_penVisible)
            {
                DrawPenOverlay(canvas, width, height, _penScope);
            }

            surface.Flush();
        }

        context.DrawImage(_bitmap!, 1.0, new Rect(_bitmap!.Size), Bounds);
    }

    private void EnsureBitmap(int width, int height)
    {
        var size = new PixelSize(width, height);
        if (_bitmap is not null && _bitmapSize == size)
        {
            return;
        }

        _bitmap?.Dispose();
        _bitmap = new WriteableBitmap(size, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        _bitmapSize = size;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var point = e.GetPosition(this);
        UpdatePen(point);
        PenMoved?.Invoke(this, new PenEventArgs(_penScope, point));
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _penVisible = true;
        UpdatePen(e.GetPosition(this));
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var point = e.GetPosition(this);
        UpdatePen(point);
        PenPressed?.Invoke(this, new PenEventArgs(_penScope, point));
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _penVisible = false;
        InvalidateVisual();
    }

    private void UpdatePen(Point point)
    {
        var width = Math.Max(1, Bounds.Width);
        var height = Math.Max(1, Bounds.Height);
        var x = (point.X / width) * 2.0 - 1.0;
        var y = -((point.Y / height) * 2.0 - 1.0);
        _penScope = new ScopePoint(x, y);
        InvalidateVisual();
    }

    private static void DrawPenOverlay(SKCanvas canvas, int width, int height, ScopePoint pen)
    {
        var px = (pen.X * 0.5 + 0.5) * width;
        var py = (-pen.Y * 0.5 + 0.5) * height;

        using var crossPaint = new SKPaint
        {
            Color = SKColors.White,
            IsAntialias = false,
            StrokeWidth = 1
        };

        const float cross = 6f;
        canvas.DrawLine((float)px - cross, (float)py, (float)px + cross, (float)py, crossPaint);
        canvas.DrawLine((float)px, (float)py - cross, (float)px, (float)py + cross, crossPaint);

        using var dotPaint = new SKPaint
        {
            Color = SKColors.Yellow,
            IsAntialias = false,
            StrokeWidth = 2
        };

        canvas.DrawPoint((float)px, (float)py, dotPaint);
    }
}

public sealed class PenEventArgs : EventArgs
{
    public ScopePoint Scope { get; }
    public Point Pixel { get; }

    public PenEventArgs(ScopePoint scope, Point pixel)
    {
        Scope = scope;
        Pixel = pixel;
    }
}
