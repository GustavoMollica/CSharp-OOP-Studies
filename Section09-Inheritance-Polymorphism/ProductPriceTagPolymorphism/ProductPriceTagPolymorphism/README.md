🇺🇸 English | 🇧🇷 [Português](README.pt-br.md)

# Product Price Tag Polymorphism

A simple console application built in C# to practice inheritance and polymorphism: a base class with two derived classes, each one overriding the same method to build its own price tag.

## Overview

This exercise models a store with three kinds of products: common, used and imported. Every product has a name and a price. Used products also have a manufacture date, and imported products have a customs fee that is added to the final price. The user registers N products, and the application shows the price tag of each one in the same order they were entered.

## Features

- Inheritance: `UsedProduct` and `ImportedProduct` derive from `Product`, adding `ManufactureDate` and `CustomsFee`
- Polymorphism: `PriceTag()` is `virtual` in the base class and overridden in both derived classes, each one building its own tag
- `sealed override` on the derived `PriceTag()` methods, preventing further overrides in deeper derived classes
- `ImportedProduct.TotalPrice()` adds the customs fee to the base price and is used inside its own price tag
- All products stored in a single `List<Product>` (upcasting), with each object running its own `PriceTag()` version at runtime
- Encapsulation with constructors (`: base(...)` chaining) and get-only properties (`{ get; }`), making the objects immutable after creation
- `ProductTypeEnum` to choose the product type, validated with `Enum.TryParse` + `Enum.IsDefined`
- Price tags built with string interpolation, prices displayed with two decimal places and dates as `dd/MM/yyyy`
- Manufacture date parsed with `DateOnly.TryParseExact` and a fixed `dd/MM/yyyy` format, independent of the machine culture
- Input validation using `TryParse` + retry loops with field-specific error messages, avoiding unhandled exceptions on invalid console input

## Technologies

- C# / .NET 10
- Console Application

## Business Rules

- A common product's tag shows its name and price
- A used product's tag shows its name, the `(usado)` marker, its price and its manufacture date
- An imported product's final price is its price plus the customs fee, and its tag shows the final price and the fee
- The number of products must be greater than zero
- The product type must be `0` (common), `1` (used) or `2` (imported)
- The name cannot be empty or contain only spaces
- Price and customs fee cannot be negative
- The manufacture date uses the `DD/MM/YYYY` format
- Decimal values follow the machine culture (on `pt-BR` systems, a comma is the separator, e.g. `260,50`)

## Example

```
Quantos produtos serao inseridos?
3

Tipo do 1º produto:
0 - Comum
1 - Usado
2 - Importado
1
Digite o nome do produto:
Notebook
Digite o preco do produto:
1100,00
Digite a data de fabricacao (DD/MM/YYYY):
2022-03-15
Data invalida, digite no formato DD/MM/YYYY.
15/03/2022

Tipo do 2º produto:
0 - Comum
1 - Usado
2 - Importado
0
Digite o nome do produto:
Smart TV
Digite o preco do produto:
1800,00

Tipo do 3º produto:
0 - Comum
1 - Usado
2 - Importado
2
Digite o nome do produto:
Tablet
Digite o preco do produto:
240,00
Digite a taxa de alfandega:
20,00


ETIQUETAS DE PRECO:
Notebook (usado) $ 1100,00 (Data de fabricacao: 15/03/2022)
Smart TV $ 1800,00
Tablet $ 260,00 (Taxa de alfandega: $ 20,00)
```

## Project Structure

```
ProductPriceTagPolymorphism/
├── Program.cs
└── Entities/
    ├── Product.cs
    ├── UsedProduct.cs
    ├── ImportedProduct.cs
    └── Enums/
        └── ProductTypeEnum.cs
```

## How to Run

```bash
dotnet run
```

## Author

Gustavo Mollica
