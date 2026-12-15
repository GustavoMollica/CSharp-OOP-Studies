🇺🇸 English | 🇧🇷 [Português](README.pt-br.md)

# Bank Account Withdrawal

A simple console application built in C# to practice exception handling: a bank account entity that validates its own data and withdrawal rules by throwing a custom exception, and a console flow that catches it and shows the reason to the user.

**Source:** course exercise — *C# COMPLETO Programação Orientada a Objetos + Projetos* (Nélio Alves), Section 10

## Overview

This exercise models a bank account with a number, a holder, a balance and a withdrawal limit. The user enters the account data and then a withdrawal amount. If the withdrawal is allowed, the application shows the new balance; otherwise, it shows which rule prevented it.

## Features

- Custom exception: `DomainException` inherits from `Exception` and passes the message to the base class with `: base(message)`
- Business rules validated inside the `Account` entity, both on creation (`ValidateAccountData`) and on each operation (`Deposit`, `Withdraw`), so the account never reaches an invalid state
- Error messages describing the rule that was violated, including the values involved (e.g. the withdrawal limit or the current balance)
- `try/catch` in the console flow: `DomainException` shows the rule message, while `catch (Exception)` works as a safety net for unexpected errors
- Encapsulation with a constructor, get-only properties for the account data and a `private set` balance, changed only through `Deposit()` and `Withdraw()`
- Monetary values handled with `decimal` and displayed with two decimal places
- Input validation using `TryParse` + retry loops with field-specific error messages, avoiding unhandled exceptions on invalid console input

## Technologies

- C# / .NET 10
- Console Application

## Business Rules

- The account number must be greater than zero
- The holder name is required (it cannot be empty or contain only spaces)
- The initial balance and the withdrawal limit cannot be negative
- Deposit and withdrawal amounts must be greater than zero
- A withdrawal cannot exceed the account's withdrawal limit
- A withdrawal cannot exceed the current balance
- Decimal values follow the machine culture (on `pt-BR` systems, a comma is the separator, e.g. `500,00`)

## Example

**Successful withdrawal**

```
Entre com os dados da sua conta:
Digite o numero da conta:
8021
Digite o nome do titular:
Bob Brown
Digite o saldo inicial:
500,00
Digite o valor limite do saque:
300,00
Digite o valor do saque:
abc
Valor digitado invalido, digite um valor de saque valido:
100,00
Saldo atualizado com sucesso: 400,00
```

**Withdrawal above the limit**

```
Entre com os dados da sua conta:
Digite o numero da conta:
8021
Digite o nome do titular:
Bob Brown
Digite o saldo inicial:
500,00
Digite o valor limite do saque:
300,00
Digite o valor do saque:
400,00

Erro: Valor do saque nao pode ser maior que o limite de saque de 300,00
```

**Withdrawal above the balance**

```
Entre com os dados da sua conta:
Digite o numero da conta:
8021
Digite o nome do titular:
Bob Brown
Digite o saldo inicial:
200,00
Digite o valor limite do saque:
300,00
Digite o valor do saque:
250,00

Erro: Valor do saque nao pode ser maior que o saldo de 200,00
```

## Project Structure

```
BankAccountWithdrawal/
├── Program.cs
├── Entities/
│   └── Account.cs
└── Exceptions/
    └── DomainException.cs
```

## How to Run

```bash
cd BankAccountWithdrawal
dotnet run
```

## Author

Gustavo Mollica
