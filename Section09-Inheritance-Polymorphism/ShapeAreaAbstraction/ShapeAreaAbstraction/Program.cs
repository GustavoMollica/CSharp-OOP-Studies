using ShapeAreaAbstraction.Entities;
using ShapeAreaAbstraction.Entities.Enums;

Console.WriteLine("Quantas formas serao inseridas?");
int shapeCount;
while (!int.TryParse(Console.ReadLine(), out shapeCount) || shapeCount <= 0)
{
    Console.WriteLine("Valor invalido, digite uma quantidade valida.");
}

var shapes = new List<Shape>();
for (int i = 0; i < shapeCount; i++)
{
    Console.WriteLine("Digite o numero correspondente a forma que sera criada:\n" +
        "0 - Retangulo\n" +
        "1 - Circulo");
    ShapeTypeEnum shapeType;
    while (!Enum.TryParse(Console.ReadLine(), out shapeType) || !Enum.IsDefined(shapeType))
    {
        Console.WriteLine("Opcao invalida, digite 0 ou 1.");
    }

    Console.WriteLine("\nQual a cor? (Black/Blue/Red)");
    ShapeColorEnum shapeColor;
    while (!Enum.TryParse(Console.ReadLine(), ignoreCase: true, out shapeColor) || !Enum.IsDefined(shapeColor))
    {
        Console.WriteLine("Cor invalida, digite Black, Blue ou Red.");
    }

    if (shapeType == ShapeTypeEnum.Rectangle)
    {
        Console.WriteLine("Digite a largura do retangulo:");
        double width;
        while (!double.TryParse(Console.ReadLine(), out width) || width <= 0)
        {
            Console.WriteLine("Valor invalido, digite uma largura valida.");
        }

        Console.WriteLine("Digite a altura do retangulo:");
        double height;
        while (!double.TryParse(Console.ReadLine(), out height) || height <= 0)
        {
            Console.WriteLine("Valor invalido, digite uma altura valida.");
        }

        var rectangle = new Rectangle(width, height, shapeColor);
        shapes.Add(rectangle);
    }
    else
    {
        Console.WriteLine("Digite o raio do circulo:");
        double radius;
        while (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
        {
            Console.WriteLine("Valor invalido, digite um raio valido.");
        }

        var circle = new Circle(radius, shapeColor);
        shapes.Add(circle);
    }
}

Console.WriteLine("\nAREA DAS FORMAS:");
foreach (var shape in shapes)
{
    Console.WriteLine($"{shape.Area():F2}");
}