using EmployeePayrollPolymorphism.Entities;
using EmployeePayrollPolymorphism.Entities.Enums;

Console.WriteLine("Quantos funcionarios serao inseridos na folha de pagamento esse mes?");
int employeeCount;
while (!int.TryParse(Console.ReadLine(), out employeeCount) || employeeCount <= 0)
{
    Console.WriteLine("Valor invalido, insira uma quantidade valida.");
}

var employees = new List<Employee>();
for (int i = 0; i < employeeCount; i++)
{
    EmployeeTypeEnum employeeType;
    Console.WriteLine("\nDigite a opcao que corresponde ao tipo de funcionario:\n" +
        "0 - Funcionario interno\n" +
        "1 - Funcionario terceirizado");
    while (!Enum.TryParse(Console.ReadLine(), out employeeType) || !Enum.IsDefined(employeeType))
    {
        Console.WriteLine("Valor invalido, digite uma opcao valida.");
    }

    Console.WriteLine("Digite o nome do colaborador:");
    var name = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Valor invalido, digite um nome valido.");
        name = Console.ReadLine();
    }

    Console.WriteLine("Digite as horas trabalhadas:");
    int hours;
    while (!int.TryParse(Console.ReadLine(), out hours) || hours < 0)
    {
        Console.WriteLine("Valor invalido, digite uma quantidade de horas valida.");
    }

    Console.WriteLine("Digite o valor cobrado por hora:");
    decimal hourlyRate;
    while (!decimal.TryParse(Console.ReadLine(), out hourlyRate) || hourlyRate < 0)
    {
        Console.WriteLine("Valor invalido, digite um valor por hora valido.");
    }

    if (employeeType == EmployeeTypeEnum.Employee)
    {
        var employee = new Employee(name, hours, hourlyRate);
        employees.Add(employee);
    }
    else
    {
        Console.WriteLine("Adicione o valor da despesa adicional:");
        decimal additionalCharge;
        while (!decimal.TryParse(Console.ReadLine(), out additionalCharge) || additionalCharge < 0)
        {
            Console.WriteLine("Valor invalido, digite um valor de despesa valido.");
        }

        var outsourcedEmployee = new OutsourcedEmployee(name, hours, hourlyRate, additionalCharge);
        employees.Add(outsourcedEmployee);
    }
}

Console.WriteLine("\nPAYMENTS:");
foreach (var employee in employees)
{
    Console.WriteLine($"{employee} - $ {employee.Payment():F2}");
}
