🇺🇸 English | 🇧🇷 [Português](README.pt-br.md)

# Shape Area Abstraction

A simple console application built in C# to practice abstract classes and abstract methods: an abstract base class that cannot be instantiated and forces every derived class to implement its own area calculation.

## Overview

This exercise models geometric shapes: rectangles and circles. Every shape has a color, and each kind of shape calculates its area in a different way. The user registers N shapes, and the application shows the area of each one in the same order they were entered.

## Features

- Abstract class: `Shape` is `abstract`, so it cannot be instantiated, and its constructor is `protected`, used only by derived classes
- Abstract method: `Area()` has no implementation in `Shape`, forcing `Rectangle` and `Circle` to implement it
- `sealed override` on both `Area()` implementations, preventing further overrides in deeper derived classes
- All shapes stored in a single `List<Shape>` (upcasting), with each object running its own `Area()` version at runtime
- Encapsulation with constructors (`: base(...)` chaining) and get-only properties (`{ get; }`), making the objects immutable after creation
- Circle area calculated with `Math.PI` and `Math.Pow`, keeping full precision in the domain and formatting only in the output
- `ShapeTypeEnum` for the console menu and `ShapeColorEnum` for the shape color, both validated with `Enum.TryParse` + `Enum.IsDefined`
- Case-insensitive color input (`black`, `Black` and `BLACK` are all accepted)
- Input validation using `TryParse` + retry loops with field-specific error messages, avoiding unhandled exceptions on invalid console input

## Technologies

- C# / .NET 10
- Console Application

## Business Rules

- A rectangle's area is its width multiplied by its height
- A circle's area is π multiplied by the square of its radius
- Every shape has a color: `Black`, `Blue` or `Red`
- The number of shapes must be greater than zero
- The shape type must be `0` (rectangle) or `1` (circle)
- Width, height and radius must be greater than zero
- Areas are displayed with two decimal places
- Decimal values follow the machine culture (on `pt-BR` systems, a comma is the separator, e.g. `4,5`)

## Example

```
Quantas formas serao inseridas?
2
Digite o numero correspondente a forma que sera criada:
0 - Retangulo
1 - Circulo
0

Qual a cor? (Black/Blue/Red)
black
Digite a largura do retangulo:
4,0
Digite a altura do retangulo:
5,0
Digite o numero correspondente a forma que sera criada:
0 - Retangulo
1 - Circulo
1

Qual a cor? (Black/Blue/Red)
Green
Cor invalida, digite Black, Blue ou Red.
Red
Digite o raio do circulo:
3,0

AREA DAS FORMAS:
20,00
28,27
```

## Project Structure

```
ShapeAreaAbstraction/
├── Program.cs
└── Entities/
    ├── Shape.cs
    ├── Rectangle.cs
    ├── Circle.cs
    └── Enums/
        ├── ShapeColorEnum.cs
        └── ShapeTypeEnum.cs
```

## How to Run

```bash
dotnet run
```

## Author

Gustavo Mollica
