🇧🇷 Português | 🇺🇸 [English](README.md)

# Reserva de Hotel

Aplicação console simples em C# para praticar tratamento de exceções: uma entidade de reserva de hotel que protege as próprias regras de negócio lançando uma exceção personalizada, e um menu de console que a captura e permite ao usuário tentar novamente.

**Origem:** exercício do curso — *C# COMPLETO Programação Orientada a Objetos + Projetos* (Nélio Alves), Seção 10

## Visão Geral

Este exercício modela uma reserva de hotel com número do quarto, data de entrada e data de saída. Por meio de um menu no console, o usuário pode criar, alterar e cancelar reservas, e cada reserva é exibida com a sua duração em dias. Reservas inválidas são recusadas de acordo com as regras de negócio, com uma mensagem clara explicando o motivo.

## Funcionalidades

- Exceção personalizada: `DomainException` herda de `Exception` e repassa a mensagem para a classe base com `: base(message)`
- Regras de negócio validadas dentro da entidade `Reservation`, que lança `DomainException` quando uma regra é violada, de modo que uma reserva nunca é criada nem alterada com datas inválidas
- `try/catch` dentro do laço do menu: a `DomainException` mostra a mensagem da regra e volta ao menu, enquanto o `catch (Exception)` funciona como rede de segurança para erros inesperados
- Métodos privados de validação (`ValidateCheckOutAfterCheckIn`, `ValidateUpdate`), mantendo cada regra em um único lugar
- Encapsulamento com construtor e propriedades com `private set`, permitindo alterar as datas apenas por meio de `UpdateDates()`
- Datas tratadas com `DateOnly`, e a duração calculada com `DayNumber`
- Sobrescrita de `ToString()` para exibir os dados da reserva
- Menu em laço `do-while` controlado pelo `MenuOptionEnum`, com `Exit` como opção explícita, validado com `Enum.TryParse` + `Enum.IsDefined`
- Reservas armazenadas em uma `List<Reservation>` e buscadas pelo número do quarto com LINQ (`Any`, `First`)
- Validação de entrada usando `TryParse` + laços de repetição com mensagens de erro específicas de cada campo, evitando exceções não tratadas em dados inválidos vindos do console

## Tecnologias

- C# / .NET 10
- Aplicação Console

## Regras de Negócio

- A data de saída deve ser posterior à data de entrada, tanto na criação quanto na alteração da reserva
- Alterações só podem ser feitas para datas futuras: a nova data de entrada deve ser posterior à data de hoje
- Uma reserva que já começou (data de entrada hoje ou antes) não pode ser alterada
- O número do quarto deve ser maior que zero, e cada quarto pode ter apenas uma reserva
- Alterar ou cancelar exige uma reserva existente; se não houver reservas, o usuário é avisado e volta ao menu
- As datas seguem a cultura da máquina (em sistemas `pt-BR`, o formato é `dd/MM/yyyy`)

## Exemplo

Executado em 11/12/2026:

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

## Estrutura do Projeto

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

## Como Executar

```bash
cd HotelReservation
dotnet run
```

## Autor

Gustavo Mollica
