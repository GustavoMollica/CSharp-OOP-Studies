🇧🇷 Português | 🇺🇸 [English](README.md)

# Saque em Conta Bancária

Aplicação console simples em C# para praticar tratamento de exceções: uma entidade de conta bancária que valida os próprios dados e as regras de saque lançando uma exceção personalizada, e um fluxo de console que a captura e mostra o motivo ao usuário.

**Origem:** exercício do curso — *C# COMPLETO Programação Orientada a Objetos + Projetos* (Nélio Alves), Seção 10

## Visão Geral

Este exercício modela uma conta bancária com número, titular, saldo e limite de saque. O usuário informa os dados da conta e, em seguida, o valor de um saque. Se o saque for permitido, a aplicação mostra o novo saldo; caso contrário, mostra qual regra o impediu.

## Funcionalidades

- Exceção personalizada: `DomainException` herda de `Exception` e repassa a mensagem para a classe base com `: base(message)`
- Regras de negócio validadas dentro da entidade `Account`, tanto na criação (`ValidateAccountData`) quanto em cada operação (`Deposit`, `Withdraw`), de modo que a conta nunca fica em um estado inválido
- Mensagens de erro que descrevem a regra violada, incluindo os valores envolvidos (ex: o limite de saque ou o saldo atual)
- `try/catch` no fluxo do console: a `DomainException` mostra a mensagem da regra, enquanto o `catch (Exception)` funciona como rede de segurança para erros inesperados
- Encapsulamento com construtor, propriedades somente leitura para os dados da conta e saldo com `private set`, alterado apenas por meio de `Deposit()` e `Withdraw()`
- Valores monetários tratados com `decimal` e exibidos com duas casas decimais
- Validação de entrada usando `TryParse` + laços de repetição com mensagens de erro específicas de cada campo, evitando exceções não tratadas em dados inválidos vindos do console

## Tecnologias

- C# / .NET 10
- Aplicação Console

## Regras de Negócio

- O número da conta deve ser maior que zero
- O nome do titular é obrigatório (não pode ser vazio nem conter apenas espaços)
- O saldo inicial e o limite de saque não podem ser negativos
- Os valores de depósito e de saque devem ser maiores que zero
- Um saque não pode ultrapassar o limite de saque da conta
- Um saque não pode ultrapassar o saldo atual
- Valores decimais seguem a cultura da máquina (em sistemas `pt-BR`, a vírgula é o separador, ex: `500,00`)

## Exemplo

**Saque realizado**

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

**Saque acima do limite**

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

**Saque acima do saldo**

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

## Estrutura do Projeto

```
BankAccountWithdrawal/
├── Program.cs
├── Entities/
│   └── Account.cs
└── Exceptions/
    └── DomainException.cs
```

## Como Executar

```bash
cd BankAccountWithdrawal
dotnet run
```

## Autor

Gustavo Mollica
