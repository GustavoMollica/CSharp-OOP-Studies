using TaxPayerAbstraction.Entities;
using TaxPayerAbstraction.Entities.Enums;

Console.WriteLine("Entre com a quantidade de contribuintes:");
int taxPayerCount;
while (!int.TryParse(Console.ReadLine(), out taxPayerCount) || taxPayerCount <= 0)
{
    Console.WriteLine("Valor digitado invalido, digite uma quantidade valida:");
}

var taxPayers = new List<TaxPayer>();
for (int i = 0; i < taxPayerCount; i++)
{
    TaxPayerTypeEnum taxPayerType;
    Console.WriteLine("Digite a opcao correspondente ao tipo de contribuinte:\n" +
        "0 - Pessoa fisica\n" +
        "1 - Pessoa juridica");
    while (!Enum.TryParse(Console.ReadLine(), ignoreCase: true, out taxPayerType) || !Enum.IsDefined(taxPayerType))
    {
        Console.WriteLine("Valor digitado invalido, digite uma opcao valida:");
    }

    Console.WriteLine($"Digite o nome do {i + 1}º contribuinte:");
    var name = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Valor digitado invalido, digite um nome valido:");
        name = Console.ReadLine();
    }

    decimal annualIncome;
    Console.WriteLine("Digite a renda anual:");
    while (!decimal.TryParse(Console.ReadLine(), out annualIncome) || annualIncome < 0)
    {
        Console.WriteLine("Valor digitado invalido, digite uma renda anual valida para o contribuinte:");
    }

    if (taxPayerType == TaxPayerTypeEnum.Individual)
    {
        decimal healthExpenses;
        Console.WriteLine("Digite o gasto total com saude:");
        while (!decimal.TryParse(Console.ReadLine(), out healthExpenses) || healthExpenses < 0)
        {
            Console.WriteLine("Valor digitado invalido, digite valor valido:");
        }

        var individual = new Individual(name, annualIncome, healthExpenses);
        taxPayers.Add(individual);
    }
    else
    {
        int employeeCount;
        Console.WriteLine("Digite a quantidade de funcionarios desta empresa:");
        while (!int.TryParse(Console.ReadLine(), out employeeCount) || employeeCount < 0)
        {
            Console.WriteLine("Valor digitado invalido, digite valor valido:");
        }

        var company = new Company(name, annualIncome, employeeCount);
        taxPayers.Add(company);
    }
}

decimal totalTax = 0;
Console.WriteLine("\nIMPOSTOS PAGOS:");
foreach (var taxPayer in taxPayers)
{
    var tax = taxPayer.CalculateTax();
    totalTax += tax;
    Console.WriteLine($"{taxPayer.Name}: $ {tax:F2}");
}

Console.WriteLine($"TOTAL DE IMPOSTOS: $ {totalTax:F2}");