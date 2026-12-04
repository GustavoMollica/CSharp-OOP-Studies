using ShapeAreaAbstraction.Entities.Enums;

namespace ShapeAreaAbstraction.Entities;

public class Circle : Shape
{
    public double Radius { get; }

    public Circle(double radius, ShapeColorEnum color) : base(color)
    {
        Radius = radius;
    }

    public sealed override double Area()
    {
        return Math.PI * Math.Pow(Radius, 2);
    }
}
