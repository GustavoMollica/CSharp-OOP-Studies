🇺🇸 English | 🇧🇷 [Português](README.pt-br.md)

# Hotel Reservation

A simple console application built in C# to practice exception handling: a hotel reservation entity that protects its own business rules by throwing a custom exception, and a console menu that catches it and lets the user try again.

**Source:** course exercise — *C# COMPLETO Programação Orientada a Objetos + Projetos* (Nélio Alves), Section 10

## Overview

This exercise models a hotel reservation with a room number, a check-in date and a check-out date. Through a console menu, the user can create, update and cancel reservations, and every reservation is shown with its duration in days. Invalid reservations are rejected according to the business rules, with a clear message explaining why.

## Features

- Custom exception: `DomainException` inherits from `Exception` and passes the message to the base class with `: base(message)`
- Business rules validated inside the `Reservation` entity, which throws `DomainException` when a rule is violated, so a reservation is never created or updated with invalid dates
- `try/catch` inside the menu loop: `DomainException` shows the rule message and returns to the menu, while `catch (Exception)` works as a safety net for unexpected errors
- Private validation methods (`ValidateCheckOutAfterCheckIn`, `ValidateUpdate`), keeping each rule in a single place
- Encapsulation with a constructor and `private set` properties, allowing date changes only through `UpdateDates()`
- Dates handled with `DateOnly`, and the duration calculated with `DayNumber`
- `ToString()` override to display the reservation data
- `do-while` menu loop driven by `MenuOptionEnum`, with `Exit` as an explicit option, validated with `Enum.TryParse` + `Enum.IsDefined`
- Reservations stored in a `List<Reservation>` and searched by room number with LINQ (`Any`, `First`)
- Input validation using `TryParse` + retry loops with field-specific error messages, avoiding unhandled exceptions on invalid console input

## Technologies

- C# / .NET 10
- Console Application

## Business Rules

- The check-out date must be after the check-in date, both when creating and when updating a reservation
- Updates can only be made to future dates: the new check-in date must be after today
- A reservation that has already started (check-in date today or earlier) cannot be updated
- The room number must be greater than zero, and each room can have only one reservation
- Updating or canceling requires an existing reservation; if there are no reservations, the user is informed and returns to the menu
- Dates follow the machine culture (on `pt-BR` systems, the format is `dd/MM/yyyy`)

## Example

Run on 12/11/2026:

```
Digite a opcao que deseja:
 0 - Fazer uma reserva
 1 - Alterar minha reserva (so pode ser alterada para datas futuras)
 2 - Cancelar minha reserva
 3 - Encerrar
0
Digite o numero do quarto:
101
Digite a data de entrada da reserva (dd/mm/aaaa):
10/01/2027
Digite a data de saida da reserva (dd/mm/aaaa):
15/01/2027
Reserva criada com sucesso: Quarto 101, entrada: 10/01/2027, saida: 15/01/2027, duracao da reserva: 5 dias
Digite a opcao que deseja:
 0 - Fazer uma reserva
 1 - Alterar minha reserva (so pode ser alterada para datas futuras)
 2 - Cancelar minha reserva
 3 - Encerrar
0
Digite o numero do quarto:
101
Esse quarto ja possui uma reserva, digite outro numero:
102
Digite a data de entrada da reserva (dd/mm/aaaa):
20/01/2027
Digite a data de saida da reserva (dd/mm/aaaa):
18/01/2027
Erro na reserva: A data de entrada deve ser menor que a data de saida
Digite a opcao que deseja:
 0 - Fazer uma reserva
 1 - Alterar minha reserva (so pode ser alterada para datas futuras)
 2 - Cancelar minha reserva
 3 - Encerrar
1
Digite o numero do quarto da reserva a ser alterada:
101
Reserva atual: Quarto 101, entrada: 10/01/2027, saida: 15/01/2027, duracao da reserva: 5 dias
Digite a nova data de entrada (dd/mm/aaaa):
01/12/2026
Digite a nova data de saida (dd/mm/aaaa):
05/12/2026
Erro na reserva: A alteracao so pode ser feita para datas futuras
Digite a opcao que deseja:
 0 - Fazer uma reserva
 1 - Alterar minha reserva (so pode ser alterada para datas futuras)
 2 - Cancelar minha reserva
 3 - Encerrar
1
Digite o numero do quarto da reserva a ser alterada:
101
Reserva atual: Quarto 101, entrada: 10/01/2027, saida: 15/01/2027, duracao da reserva: 5 dias
Digite a nova data de entrada (dd/mm/aaaa):
02/02/2027
Digite a nova data de saida (dd/mm/aaaa):
06/02/2027
Reserva alterada com sucesso: Quarto 101, entrada: 02/02/2027, saida: 06/02/2027, duracao da reserva: 4 dias
Digite a opcao que deseja:
 0 - Fazer uma reserva
 1 - Alterar minha reserva (so pode ser alterada para datas futuras)
 2 - Cancelar minha reserva
 3 - Encerrar
2
Digite o numero do quarto da reserva a ser cancelada:
999
Reserva nao encontrada, digite um numero de quarto valido:
101
Reserva cancelada com sucesso!
Digite a opcao que deseja:
 0 - Fazer uma reserva
 1 - Alterar minha reserva (so pode ser alterada para datas futuras)
 2 - Cancelar minha reserva
 3 - Encerrar
3
```

## Project Structure

```
HotelReservation/
├── Program.cs
├── Entities/
│   └── Reservation.cs
├── Enums/
│   └── MenuOptionEnum.cs
└── Exceptions/
    └── DomainException.cs
```

## How to Run

```bash
cd HotelReservation
dotnet run
```

## Author

Gustavo Mollica
