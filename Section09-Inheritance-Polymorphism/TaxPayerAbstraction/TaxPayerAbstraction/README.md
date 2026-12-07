🇺🇸 English | 🇧🇷 [Português](README.pt-br.md)

# Tax Payer Abstraction

A simple console application built in C# to practice abstract classes and abstract methods: an abstract taxpayer class whose derived classes each implement their own tax calculation rules.

## Overview

This exercise models taxpayers that can be individuals or companies. Every taxpayer has a name and an annual income. Individuals also have health expenses, and companies have a number of employees. The user registers N taxpayers, and the application shows the tax paid by each one and the total tax collected.

## Features

- Abstract class: `TaxPayer` is `abstract`, so it cannot be instantiated, and its constructor is `protected`, used only by derived classes
- Abstract method: `CalculateTax()` has no implementation in `TaxPayer`, forcing `Individual` and `Company` to implement their own rules
- `sealed override` on both `CalculateTax()` implementations, preventing further overrides in deeper derived classes
- All taxpayers stored in a single `List<TaxPayer>` (upcasting), with each object running its own `CalculateTax()` version at runtime
- Tax rates defined as private computed properties (`TaxRate`), keeping each class's rule inside the class itself
- Domain constants (`IncomeThreshold`, `EmployeeCountThreshold`, `HealthExpenseDeductionRate`), avoiding magic numbers
- Encapsulation with constructors (`: base(...)` chaining) and get-only properties (`{ get; }`), making the objects immutable after creation
- `TaxPayerTypeEnum` for the console menu, validated with `Enum.TryParse` + `Enum.IsDefined`
- Each tax calculated once per taxpayer in the output loop, reused for both the display and the total
- Monetary values handled with `decimal` and displayed with two decimal places
- Input validation using `TryParse` + retry loops with field-specific error messages, avoiding unhandled exceptions on invalid console input

## Technologies

- C# / .NET 10
- Console Application

## Business Rules

- Individuals with an annual income below 20000.00 pay 15% tax; from 20000.00 on, they pay 25%
- If an individual has health expenses, 50% of them are deducted from the tax
- An individual's tax is never negative: if the deduction exceeds the tax, the tax is zero
- Companies pay 16% tax, or 14% if they have more than 10 employees
- The number of taxpayers must be greater than zero
- The taxpayer type must be `0` (individual) or `1` (company)
- The name cannot be empty or contain only spaces
- Annual income, health expenses and number of employees cannot be negative
- Decimal values follow the machine culture (on `pt-BR` systems, a comma is the separator, e.g. `50000,00`)

## Example

```
Entre com a quantidade de contribuintes:
3
Digite a opcao correspondente ao tipo de contribuinte:
0 - Pessoa fisica
1 - Pessoa juridica
0
Digite o nome do 1º contribuinte:
Alex
Digite a renda anual:
50000,00
Digite o gasto total com saude:
2000,00
Digite a opcao correspondente ao tipo de contribuinte:
0 - Pessoa fisica
1 - Pessoa juridica
1
Digite o nome do 2º contribuinte:
SoftTech
Digite a renda anual:
400000,00
Digite a quantidade de funcionarios desta empresa:
25
Digite a opcao correspondente ao tipo de contribuinte:
0 - Pessoa fisica
1 - Pessoa juridica
0
Digite o nome do 3º contribuinte:
Bob
Digite a renda anual:
120000,00
Digite o gasto total com saude:
-500
Valor digitado invalido, digite valor valido:
1000,00

IMPOSTOS PAGOS:
Alex: $ 11500,00
SoftTech: $ 56000,00
Bob: $ 29500,00
TOTAL DE IMPOSTOS: $ 97000,00
```

## Project Structure

```
TaxPayerAbstraction/
├── Program.cs
└── Entities/
    ├── TaxPayer.cs
    ├── Individual.cs
    ├── Company.cs
    └── Enums/
        └── TaxPayerTypeEnum.cs
```

## How to Run

```bash
dotnet run
```

## Author

Gustavo Mollica
