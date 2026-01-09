using System;
using Avalonia.Controls;
using Avalonia.Threading;
using Sketchpad.App.Controls;
using Sketchpad.Core.Display;
using Sketchpad.Core.Geometry;
using Sketchpad.Core.Model;
using Sketchpad.Core.Scene;
using Sketchpad.Core.Ring;

namespace Sketchpad.App;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly DisplayBuilder _builder = new();
    private readonly DisplayFile _file = new();
    private readonly ScopeView _scope = new(new PagePoint(0, 0), 1.0);
    private readonly SketchpadScene _scene;
    private bool _drawActive;
    private PointBlock? _drawStart;
    private PointBlock? _circleCenter;
    private PointBlock? _circleStart;
    private bool _deleteActive;
    private bool _moveActive;
    private PointBlock? _movingPoint;
    private const double AimTolerance = 0.05;
    private bool _hasPen;
    private ScopePoint _lastPenScope;

    public MainWindow()
    {
        InitializeComponent();
        _scene = SketchpadScene.CreateDemo();
        BuildDisplay();
        Viewport.DisplayFile = _file;
        WireControls();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        _timer.Tick += (_, _) => Viewport.FrameIndex++;
        _timer.Start();
    }

    private void BuildDisplay()
    {
        _builder.Build(_scene.CurrentPicture, _scope, _file);
        AppendPreview();
        Viewport.InvalidateVisual();
    }

    private void WireControls()
    {
        TwinkleToggle.Checked += (_, _) => Viewport.TwinkleEnabled = true;
        TwinkleToggle.Unchecked += (_, _) => Viewport.TwinkleEnabled = false;

        ShowStaticToggle.Checked += (_, _) => Viewport.ShowStatic = true;
        ShowStaticToggle.Unchecked += (_, _) => Viewport.ShowStatic = false;

        ShowMovingToggle.Checked += (_, _) => Viewport.ShowMoving = true;
        ShowMovingToggle.Unchecked += (_, _) => Viewport.ShowMoving = false;

        InterlaceStride.SelectionChanged += (_, _) =>
        {
            var selected = InterlaceStride.SelectedItem as ComboBoxItem;
            if (selected?.Content is string value && int.TryParse(value, out var stride))
            {
                Viewport.InterlaceStride = stride;
            }
        };

        Viewport.PenPressed += OnPenPressed;
        Viewport.PenMoved += OnPenMoved;

        DrawButton.Click += (_, _) =>
        {
            _drawActive = !_drawActive;
            DrawButton.Content = _drawActive ? "Draw (on)" : "Draw";
            if (!_drawActive)
            {
                _drawStart = null;
                _circleStart = null;
                _circleCenter = null;
            }
        };

        StopButton.Click += (_, _) =>
        {
            _drawStart = null;
            _circleStart = null;
            _circleCenter = null;
            _movingPoint = null;
            BuildDisplay();
        };

        DeleteButton.Click += (_, _) =>
        {
            _deleteActive = !_deleteActive;
            DeleteButton.Content = _deleteActive ? "Delete (on)" : "Delete";
        };

        MoveButton.Click += (_, _) =>
        {
            _moveActive = !_moveActive;
            MoveButton.Content = _moveActive ? "Move (on)" : "Move";
            if (!_moveActive)
            {
                _movingPoint = null;
                BuildDisplay();
            }
        };

        CircleCenterButton.Click += (_, _) =>
        {
            if (!_hasPen)
            {
                return;
            }

            var page = _scope.ScopeToPage(_lastPenScope);
            _circleCenter = FindNearestPoint(_lastPenScope) ?? _scene.CreatePoint(page.X, page.Y);
            _circleStart = null;
            BuildDisplay();
        };
    }

    private void OnPenPressed(object? sender, PenEventArgs e)
    {
        if (_deleteActive)
        {
            if (TryDeleteAt(e.Scope))
            {
                BuildDisplay();
            }

            return;
        }

        if (_moveActive && !_drawActive)
        {
            _movingPoint = FindNearestPoint(e.Scope);
            return;
        }

        if (!_drawActive)
        {
            return;
        }

        var page = _scope.ScopeToPage(e.Scope);
        var point = FindNearestPoint(e.Scope) ?? _scene.CreatePoint(page.X, page.Y);

        if (_circleCenter is not null)
        {
            if (_circleStart is null)
            {
                _circleStart = point;
            }
            else
            {
                var sweep = ComputeArcSweep(
                    new PagePoint(_circleCenter.X, _circleCenter.Y),
                    new PagePoint(_circleStart.X, _circleStart.Y),
                    new PagePoint(point.X, point.Y));
                _scene.CreateCircle(_circleCenter, _circleStart, point, sweep);
                _circleStart = null;
                _circleCenter = null;
            }

            BuildDisplay();
            return;
        }

        if (_drawStart is null)
        {
            _drawStart = point;
        }
        else
        {
            _scene.CreateLine(_drawStart, point);
            _drawStart = point;
        }

        BuildDisplay();
    }

    private void OnPenMoved(object? sender, PenEventArgs e)
    {
        _lastPenScope = e.Scope;
        _hasPen = true;
        if (_moveActive && _movingPoint is not null)
        {
            var page = _scope.ScopeToPage(e.Scope);
            _movingPoint.X = page.X;
            _movingPoint.Y = page.Y;
            BuildDisplay();
            return;
        }

        if (_drawActive || _drawStart is not null || _circleCenter is not null || _circleStart is not null)
        {
            BuildDisplay();
        }
    }

    private PointBlock? FindNearestPoint(ScopePoint scopePoint)
    {
        PointBlock? closest = null;
        var best = double.MaxValue;

        foreach (var block in _scene.Store.Blocks)
        {
            if (block is not PointBlock point)
            {
                continue;
            }

            if (point.PictureOwner.IsAlone)
            {
                continue;
            }

            var scope = _scope.PageToScope(new PagePoint(point.X, point.Y));
            var dx = scope.X - scopePoint.X;
            var dy = scope.Y - scopePoint.Y;
            var dist2 = dx * dx + dy * dy;
            if (dist2 < best)
            {
                best = dist2;
                closest = point;
            }
        }

        return best <= AimTolerance * AimTolerance ? closest : null;
    }

    private LineBlock? FindNearestLine(ScopePoint scopePoint, out double distance)
    {
        LineBlock? closest = null;
        var best = double.MaxValue;

        foreach (var block in _scene.Store.Blocks)
        {
            if (block is not LineBlock line)
            {
                continue;
            }

            if (line.PictureOwner.IsAlone || line.StartPointRef is null || line.EndPointRef is null)
            {
                continue;
            }

            var a = _scope.PageToScope(new PagePoint(line.StartPointRef.X, line.StartPointRef.Y));
            var b = _scope.PageToScope(new PagePoint(line.EndPointRef.X, line.EndPointRef.Y));
            var dist = DistanceToSegment(scopePoint, a, b);
            if (dist < best)
            {
                best = dist;
                closest = line;
            }
        }

        distance = best;
        return closest;
    }

    private bool TryDeleteAt(ScopePoint scopePoint)
    {
        var line = FindNearestLine(scopePoint, out var lineDistance);
        if (line is not null && lineDistance <= AimTolerance)
        {
            DeleteLine(line);
            return true;
        }

        var point = FindNearestPoint(scopePoint);
        if (point is not null)
        {
            DeletePoint(point);
            if (_drawStart == point)
            {
                _drawStart = null;
            }

            return true;
        }

        return false;
    }

    private void DeletePoint(PointBlock point)
    {
        if (_circleCenter == point)
        {
            _circleCenter = null;
        }

        if (_circleStart == point)
        {
            _circleStart = null;
        }

        foreach (var node in RingOps.IterateRight(point.Lines))
        {
            switch (node.Owner)
            {
                case LineBlock line:
                    DeleteLine(line);
                    break;
                case CircleBlock circle:
                    DeleteCircle(circle);
                    break;
            }
        }

        RingOps.Take(point.PictureOwner);
    }

    private void DeleteLine(LineBlock line)
    {
        RingOps.Take(line.StartPoint);
        RingOps.Take(line.EndPoint);
        RingOps.Take(line.PictureOwner);
        line.StartPointRef = null;
        line.EndPointRef = null;
    }

    private void DeleteCircle(CircleBlock circle)
    {
        RingOps.Take(circle.StartPoint);
        RingOps.Take(circle.EndPoint);
        RingOps.Take(circle.CenterPoint);
        RingOps.Take(circle.PictureOwner);
        circle.StartPointRef = null;
        circle.EndPointRef = null;
        circle.CenterPointRef = null;
    }

    private static double DistanceToSegment(ScopePoint p, ScopePoint a, ScopePoint b)
    {
        var vx = b.X - a.X;
        var vy = b.Y - a.Y;
        var wx = p.X - a.X;
        var wy = p.Y - a.Y;
        var c1 = wx * vx + wy * vy;
        if (c1 <= 0)
        {
            return Math.Sqrt(wx * wx + wy * wy);
        }

        var c2 = vx * vx + vy * vy;
        if (c2 <= c1)
        {
            var dx = p.X - b.X;
            var dy = p.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        var t = c1 / c2;
        var projX = a.X + t * vx;
        var projY = a.Y + t * vy;
        var px = p.X - projX;
        var py = p.Y - projY;
        return Math.Sqrt(px * px + py * py);
    }

    private static double ComputeArcSweep(PagePoint center, PagePoint start, PagePoint end)
    {
        var startAngle = Math.Atan2(start.Y - center.Y, start.X - center.X);
        var endAngle = Math.Atan2(end.Y - center.Y, end.X - center.X);
        var sweep = endAngle - startAngle;
        while (sweep < 0)
        {
            sweep += Math.PI * 2.0;
        }

        if (sweep < 1e-6)
        {
            sweep = Math.PI * 2.0;
        }

        return sweep;
    }

    private void AppendPreview()
    {
        if (!_hasPen)
        {
            return;
        }

        if (_circleCenter is not null)
        {
            var centerPage = new PagePoint(_circleCenter.X, _circleCenter.Y);
            var centerScope = _scope.PageToScope(centerPage);

            if (_circleStart is null)
            {
                _file.Add(new DisplaySpot(centerScope.X, centerScope.Y, -100, true));
                return;
            }

            var startPage = new PagePoint(_circleStart.X, _circleStart.Y);
            var endPage = _scope.ScopeToPage(_lastPenScope);
            var sweep = ComputeArcSweep(centerPage, startPage, endPage);
            var startScope = _scope.PageToScope(startPage);

            _file.AddRange(DdaGenerators.GenerateCircleArc(centerScope, startScope, sweep, -101, true));
            return;
        }

        if (_drawActive && _drawStart is not null)
        {
            var startScope = _scope.PageToScope(new PagePoint(_drawStart.X, _drawStart.Y));
            _file.AddRange(DdaGenerators.GenerateLine(startScope, _lastPenScope, -102, true));
        }
    }
}
