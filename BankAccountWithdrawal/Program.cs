using BankAccountWithdrawal.Entities;
using BankAccountWithdrawal.Exceptions;

try
{
    Console.WriteLine("Entre com os dados da sua conta:");

    Console.WriteLine("Digite o numero da conta:");
    var number = int.Parse(Console.ReadLine());

    Console.WriteLine("Digite o nome do titular:");
    var holder = Console.ReadLine();

    Console.WriteLine("Digite o saldo inicial:");
    var initialBalance = decimal.Parse(Console.ReadLine());

    Console.WriteLine("Digite o valor limite do saque:");
    var withdrawLimit = decimal.Parse(Console.ReadLine());

    var account = new Account(number, holder, initialBalance, withdrawLimit);

    Console.WriteLine("Digite o valor do saque:");
    var withdraw = decimal.Parse(Console.ReadLine());

    account.Withdraw(withdraw);
    Console.WriteLine($"Saldo atualizado com sucesso: {account.Balance}");
} 
catch (DomainException ex)
{
    Console.WriteLine("\nErro de saque: o valor excedeu o saque limite");
}
catch (Exception ex)
{
    Console.WriteLine($"\nErro inesperado: {ex.Message}");
}
