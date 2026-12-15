using BankAccountWithdrawal.Exceptions;

namespace BankAccountWithdrawal.Entities;

public class Account
{
    public int Number { get; }
    public string Holder { get; }
    public decimal Balance { get; private set; }
    public decimal WithdrawalLimit { get; }

    public Account(int number, string holder, decimal balance, decimal withdrawalLimit)
    {
        ValidateAccountData(number, holder, balance, withdrawalLimit);

        Number = number;
        Holder = holder;
        Balance = balance;
        WithdrawalLimit = withdrawalLimit;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("Valor do deposito deve ser maior que zero");

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("Valor do saque deve ser maior que zero");
        else if (amount > WithdrawalLimit)
            throw new DomainException($"Valor do saque nao pode ser maior que o limite de saque de {WithdrawalLimit:F2}");
        else if (amount > Balance)
            throw new DomainException($"Valor do saque nao pode ser maior que o saldo de {Balance:F2}");

        Balance -= amount;
    }

    private void ValidateAccountData(int number, string holder, decimal balance, decimal withdrawalLimit)
    {
        if (number <= 0)
            throw new DomainException("Numero da conta deve ser maior que zero");
        else if (string.IsNullOrWhiteSpace(holder))
            throw new DomainException("Nome do titular nao foi preenchido, preencha corretamente");
        else if (balance < 0)
            throw new DomainException("Saldo inicial nao pode ser negativo");
        else if (withdrawalLimit < 0)
            throw new DomainException("Limite de saque nao pode ser negativo");
    }
}
