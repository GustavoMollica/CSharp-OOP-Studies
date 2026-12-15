using BankAccountWithdrawal.Exceptions;

namespace BankAccountWithdrawal.Entities;

public class Account
{
    public int Number {  get; }
    public string Holder { get; }
    public decimal Balance { get; private set; }
    public decimal WithdrawLimit { get; }

    public Account(int number, string holder, decimal balance, decimal withdrawLimit)
    {
        ValidateValues(number, holder, balance, withdrawLimit);

        Number = number;
        Holder = holder;
        Balance = balance;
        WithdrawLimit = withdrawLimit;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("Valor do deposito deve ser maior que zero");

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount > WithdrawLimit)
            throw new DomainException($"Valor para saque não pode ser maior do que o limite de {WithdrawLimit} reais permitido");
        else if (amount > Balance)
            throw new DomainException($"O saque nao pode ser maior que o saldo de {Balance} reais da conta");

        Balance -= amount;
    }

    private void ValidateValues(int number, string holder, decimal balance, decimal withdrawLimit)
    {
        if (number <= 0)
            throw new DomainException("Numero da conta deve ser maior que zero");
        else if (string.IsNullOrWhiteSpace(holder))
            throw new NullReferenceException($"Nome do titular nao foi preenchido, preencha corretamente");
        else if (balance < 0)
            throw new DomainException("Valor da conta nao pode ser negativo");
        else if (withdrawLimit < 0)
            throw new DomainException("Limite de saque nao pode ser negativo");
    }
}
