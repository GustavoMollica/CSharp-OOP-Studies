🇧🇷 Português | 🇺🇸 [English](README.md)

# Etiquetas de Preço com Polimorfismo

Aplicação console simples em C# para praticar herança e polimorfismo: uma classe base com duas classes derivadas, cada uma sobrepondo o mesmo método para montar a sua própria etiqueta de preço.

## Visão Geral

Este exercício modela uma loja com três tipos de produtos: comuns, usados e importados. Todo produto tem nome e preço. Os produtos usados também têm data de fabricação, e os importados têm uma taxa de alfândega que é somada ao preço final. O usuário cadastra N produtos, e a aplicação mostra a etiqueta de preço de cada um, na mesma ordem em que foram digitados.

## Funcionalidades

- Herança: `UsedProduct` e `ImportedProduct` derivam de `Product`, adicionando `ManufactureDate` e `CustomsFee`
- Polimorfismo: `PriceTag()` é `virtual` na classe base e sobreposto nas duas classes derivadas, cada uma montando a própria etiqueta
- `sealed override` nos métodos `PriceTag()` das derivadas, impedindo novas sobreposições em classes derivadas mais abaixo na hierarquia
- `ImportedProduct.TotalPrice()` soma a taxa de alfândega ao preço base e é usado na própria etiqueta
- Todos os produtos armazenados em uma única `List<Product>` (upcasting), com cada objeto executando a sua própria versão de `PriceTag()` em tempo de execução
- Encapsulamento com construtores (encadeamento com `: base(...)`) e propriedades somente leitura (`{ get; }`), tornando os objetos imutáveis após a criação
- `ProductTypeEnum` para escolher o tipo de produto, validado com `Enum.TryParse` + `Enum.IsDefined`
- Etiquetas montadas com interpolação de string, preços exibidos com duas casas decimais e datas como `dd/MM/yyyy`
- Data de fabricação convertida com `DateOnly.TryParseExact` e o formato fixo `dd/MM/yyyy`, independente da cultura da máquina
- Validação de entrada usando `TryParse` + laços de repetição com mensagens de erro específicas de cada campo, evitando exceções não tratadas em dados inválidos vindos do console

## Tecnologias

- C# / .NET 10
- Aplicação Console

## Regras de Negócio

- A etiqueta de um produto comum mostra o nome e o preço
- A etiqueta de um produto usado mostra o nome, a marcação `(usado)`, o preço e a data de fabricação
- O preço final de um produto importado é o preço mais a taxa de alfândega, e a etiqueta mostra o preço final e a taxa
- A quantidade de produtos deve ser maior que zero
- O tipo de produto deve ser `0` (comum), `1` (usado) ou `2` (importado)
- O nome não pode ser vazio nem conter apenas espaços
- Preço e taxa de alfândega não podem ser negativos
- A data de fabricação usa o formato `DD/MM/AAAA`
- Valores decimais seguem a cultura da máquina (em sistemas `pt-BR`, a vírgula é o separador, ex: `260,50`)

## Exemplo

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

## Estrutura do Projeto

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

## Como Executar

```bash
dotnet run
```

## Autor

Gustavo Mollica
