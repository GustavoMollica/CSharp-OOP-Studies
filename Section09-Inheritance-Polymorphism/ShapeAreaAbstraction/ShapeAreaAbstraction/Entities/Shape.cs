using ShapeAreaAbstraction.Entities.Enums;

namespace ShapeAreaAbstraction.Entities;

public abstract class Shape
{
    public ShapeColorEnum Color { get; }

    protected Shape(ShapeColorEnum color)
    {
        Color = color;
    }

    public abstract double Area();
}
