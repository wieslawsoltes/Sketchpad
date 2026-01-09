namespace Sketchpad.Core.Display;

public readonly record struct DisplaySpot(double X, double Y, int OwnerId, bool IsMoving);
