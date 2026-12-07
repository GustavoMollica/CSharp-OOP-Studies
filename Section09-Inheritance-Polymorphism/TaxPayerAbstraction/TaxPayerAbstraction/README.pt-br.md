🇧🇷 Português | 🇺🇸 [English](README.md)

# Contribuintes com Abstração

Aplicação console simples em C# para praticar classes e métodos abstratos: uma classe abstrata de contribuinte cujas classes derivadas implementam, cada uma, as suas próprias regras de cálculo de imposto.

## Visão Geral

Este exercício modela contribuintes que podem ser pessoas físicas ou jurídicas. Todo contribuinte tem nome e renda anual. Pessoas físicas também têm gastos com saúde, e pessoas jurídicas têm um número de funcionários. O usuário cadastra N contribuintes, e a aplicação mostra o imposto pago por cada um e o total de impostos arrecadado.

## Funcionalidades

- Classe abstrata: `TaxPayer` é `abstract`, então não pode ser instanciada, e o seu construtor é `protected`, usado apenas pelas classes derivadas
- Método abstrato: `CalculateTax()` não tem implementação em `TaxPayer`, obrigando `Individual` e `Company` a implementar as próprias regras
- `sealed override` nas duas implementações de `CalculateTax()`, impedindo novas sobreposições em classes derivadas mais abaixo na hierarquia
- Todos os contribuintes armazenados em uma única `List<TaxPayer>` (upcasting), com cada objeto executando a sua própria versão de `CalculateTax()` em tempo de execução
- Alíquotas definidas como propriedades calculadas privadas (`TaxRate`), mantendo a regra de cada classe dentro da própria classe
- Constantes de domínio (`IncomeThreshold`, `EmployeeCountThreshold`, `HealthExpenseDeductionRate`), evitando números mágicos
- Encapsulamento com construtores (encadeamento com `: base(...)`) e propriedades somente leitura (`{ get; }`), tornando os objetos imutáveis após a criação
- `TaxPayerTypeEnum` para o menu do console, validado com `Enum.TryParse` + `Enum.IsDefined`
- Imposto calculado uma única vez por contribuinte no laço de saída, reaproveitado na exibição e no total
- Valores monetários tratados com `decimal` e exibidos com duas casas decimais
- Validação de entrada usando `TryParse` + laços de repetição com mensagens de erro específicas de cada campo, evitando exceções não tratadas em dados inválidos vindos do console

## Tecnologias

- C# / .NET 10
- Aplicação Console

## Regras de Negócio

- Pessoas físicas com renda anual abaixo de 20000,00 pagam 15% de imposto; a partir de 20000,00, pagam 25%
- Se a pessoa física teve gastos com saúde, 50% desses gastos são abatidos do imposto
- O imposto da pessoa física nunca é negativo: se o abatimento for maior que o imposto, o imposto é zero
- Pessoas jurídicas pagam 16% de imposto, ou 14% se tiverem mais de 10 funcionários
- A quantidade de contribuintes deve ser maior que zero
- O tipo de contribuinte deve ser `0` (pessoa física) ou `1` (pessoa jurídica)
- O nome não pode ser vazio nem conter apenas espaços
- Renda anual, gastos com saúde e número de funcionários não podem ser negativos
- Valores decimais seguem a cultura da máquina (em sistemas `pt-BR`, a vírgula é o separador, ex: `50000,00`)

## Exemplo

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

## Estrutura do Projeto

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

## Como Executar

```bash
dotnet run
```

## Autor

Gustavo Mollica
