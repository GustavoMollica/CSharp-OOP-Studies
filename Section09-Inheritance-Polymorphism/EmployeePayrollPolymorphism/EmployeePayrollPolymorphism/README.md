🇺🇸 English | 🇧🇷 [Português](README.pt-br.md)

# Employee Payroll Polymorphism

A simple console application built in C# to practice inheritance and polymorphism: a derived class that extends a base class and overrides its behavior, with objects of different types handled through a single base-type list.

## Overview

This exercise models a company payroll with two kinds of employees: internal and outsourced. Every employee has a name, worked hours and an hourly rate. Outsourced employees also have an additional charge and receive a bonus of 110% of that charge. The user registers N employees, and the application shows each one's name and payment in the same order they were entered.

## Features

- Inheritance: `OutsourcedEmployee` derives from `Employee` and adds the `AdditionalCharge` property
- Polymorphism: `Payment()` is `virtual` in the base class and overridden in `OutsourcedEmployee`, which reuses the base calculation with `base.Payment()`
- `sealed override` on `OutsourcedEmployee.Payment()`, preventing further overrides in deeper derived classes
- All employees stored in a single `List<Employee>` (upcasting), with each object running its own `Payment()` version at runtime
- Encapsulation with constructors (`: base(...)` chaining) and get-only properties (`{ get; }`), making the objects immutable after creation
- Bonus rate kept as a domain constant (`BonusRate`), avoiding a magic number
- `EmployeeTypeEnum` to choose the employee type, validated with `Enum.TryParse` + `Enum.IsDefined`
- `ToString()` override to display the employee name
- Input validation using `TryParse` + retry loops with field-specific error messages, avoiding unhandled exceptions on invalid console input
- Monetary values handled with `decimal` and payments displayed with two decimal places

## Technologies

- C# / .NET 10
- Console Application

## Business Rules

- An employee's payment is the worked hours multiplied by the hourly rate
- An outsourced employee's payment also includes a bonus of 110% of the additional charge
- The number of employees must be greater than zero
- The employee type must be `0` (internal) or `1` (outsourced)
- The name cannot be empty or contain only spaces
- Hours, hourly rate and additional charge cannot be negative
- Decimal values follow the machine culture (on `pt-BR` systems, a comma is the separator, e.g. `15,50`)

## Example

```
Quantos funcionarios serao inseridos na folha de pagamento esse mes?
2

Digite a opcao que corresponde ao tipo de funcionario:
0 - Funcionario interno
1 - Funcionario terceirizado
0
Digite o nome do colaborador:
Alex
Digite as horas trabalhadas:
50
Digite o valor cobrado por hora:
20,00

Digite a opcao que corresponde ao tipo de funcionario:
0 - Funcionario interno
1 - Funcionario terceirizado
3
Valor invalido, digite uma opcao valida.
1
Digite o nome do colaborador:
Bob
Digite as horas trabalhadas:
100
Digite o valor cobrado por hora:
15,00
Adicione o valor da despesa adicional:
200,00

PAYMENTS:
Alex - $ 1000,00
Bob - $ 1720,00
```

## Project Structure

```
EmployeePayrollPolymorphism/
├── Program.cs
└── Entities/
    ├── Employee.cs
    ├── OutsourcedEmployee.cs
    └── Enums/
        └── EmployeeTypeEnum.cs
```

## How to Run

```bash
dotnet run
```

## Author

Gustavo Mollica
