using BankAccountWithdrawal.Entities;
using BankAccountWithdrawal.Exceptions;

try
{
    Console.WriteLine("Entre com os dados da sua conta:");

    Console.WriteLine("Digite o numero da conta:");
    int number;
    while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
    {
        Console.WriteLine("Valor digitado invalido, digite um numero de conta valido:");
    }

    Console.WriteLine("Digite o nome do titular:");
    var holder = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(holder))
    {
        Console.WriteLine("Valor digitado invalido, digite um nome valido:");
        holder = Console.ReadLine();
    }

    Console.WriteLine("Digite o saldo inicial:");
    decimal initialBalance;
    while (!decimal.TryParse(Console.ReadLine(), out initialBalance) || initialBalance < 0)
    {
        Console.WriteLine("Valor digitado invalido, digite um saldo valido:");
    }

    Console.WriteLine("Digite o valor limite do saque:");
    decimal withdrawalLimit;
    while (!decimal.TryParse(Console.ReadLine(), out withdrawalLimit) || withdrawalLimit < 0)
    {
        Console.WriteLine("Valor digitado invalido, digite um limite valido:");
    }

    var account = new Account(number, holder, initialBalance, withdrawalLimit);

    Console.WriteLine("Digite o valor do saque:");
    decimal amount;
    while (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
    {
        Console.WriteLine("Valor digitado invalido, digite um valor de saque valido:");
    }

    account.Withdraw(amount);
    Console.WriteLine($"Saldo atualizado com sucesso: {account.Balance:F2}");
}
catch (DomainException ex)
{
    Console.WriteLine($"\nErro: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"\nErro inesperado: {ex.Message}");
}
