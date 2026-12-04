using ShapeAreaAbstraction.Entities.Enums;

namespace ShapeAreaAbstraction.Entities;

public class Rectangle : Shape
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height, ShapeColorEnum color) : base(color)
    {
        Width = width;
        Height = height;
    }

    public sealed override double Area()
    {
        return Width * Height;
    }
}
