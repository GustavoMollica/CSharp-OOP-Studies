using System.Globalization;
using ProductPriceTagPolymorphism.Entities;
using ProductPriceTagPolymorphism.Entities.Enums;

Console.WriteLine("Quantos produtos serao inseridos?");
int productCount;
while (!int.TryParse(Console.ReadLine(), out productCount) || productCount <= 0)
{
    Console.WriteLine("Valor invalido, insira uma quantidade valida.");
}

List<Product> products = new();
for (int i = 0; i < productCount; i++)
{
    Console.WriteLine($"\nTipo do {i + 1}º produto:\n" +
        "0 - Comum\n" +
        "1 - Usado\n" +
        "2 - Importado");
    ProductTypeEnum productType;
    while (!Enum.TryParse(Console.ReadLine(), out productType) || !Enum.IsDefined(productType))
    {
        Console.WriteLine("Valor invalido, digite uma opcao valida.");
    }

    Console.WriteLine("Digite o nome do produto:");
    var name = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Valor invalido, digite um nome valido.");
        name = Console.ReadLine();
    }

    Console.WriteLine("Digite o preco do produto:");
    decimal price;
    while (!decimal.TryParse(Console.ReadLine(), out price) || price < 0)
    {
        Console.WriteLine("Valor invalido, digite um preco valido.");
    }

    if (productType == ProductTypeEnum.Imported)
    {
        Console.WriteLine("Digite a taxa de alfandega:");
        decimal customsFee;
        while (!decimal.TryParse(Console.ReadLine(), out customsFee) || customsFee < 0)
        {
            Console.WriteLine("Valor invalido, digite uma taxa valida.");
        }

        var importedProduct = new ImportedProduct(name, price, customsFee);
        products.Add(importedProduct);
    }
    else if (productType == ProductTypeEnum.Used)
    {
        Console.WriteLine("Digite a data de fabricacao (DD/MM/YYYY):");
        DateOnly manufactureDate;
        while (!DateOnly.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out manufactureDate))
        {
            Console.WriteLine("Data invalida, digite no formato DD/MM/YYYY.");
        }

        var usedProduct = new UsedProduct(name, price, manufactureDate);
        products.Add(usedProduct);
    }
    else
    {
        var commonProduct = new Product(name, price);
        products.Add(commonProduct);
    }
}

Console.WriteLine("\n\nETIQUETAS DE PRECO:");
foreach (var product in products)
{
    Console.WriteLine(product.PriceTag());
}