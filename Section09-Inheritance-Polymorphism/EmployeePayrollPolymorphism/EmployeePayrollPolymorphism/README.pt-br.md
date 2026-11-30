🇧🇷 Português | 🇺🇸 [English](README.md)

# Folha de Pagamento com Polimorfismo

Aplicação console simples em C# para praticar herança e polimorfismo: uma classe derivada que estende uma classe base e sobrepõe o seu comportamento, com objetos de tipos diferentes tratados por uma única lista do tipo base.

## Visão Geral

Este exercício modela a folha de pagamento de uma empresa com dois tipos de funcionários: internos e terceirizados. Todo funcionário tem nome, horas trabalhadas e valor por hora. Os terceirizados também têm uma despesa adicional e recebem um bônus de 110% dessa despesa. O usuário cadastra N funcionários, e a aplicação mostra o nome e o pagamento de cada um, na mesma ordem em que foram digitados.

## Funcionalidades

- Herança: `OutsourcedEmployee` deriva de `Employee` e adiciona a propriedade `AdditionalCharge`
- Polimorfismo: `Payment()` é `virtual` na classe base e sobreposto em `OutsourcedEmployee`, que reaproveita o cálculo da base com `base.Payment()`
- `sealed override` em `OutsourcedEmployee.Payment()`, impedindo novas sobreposições em classes derivadas mais abaixo na hierarquia
- Todos os funcionários armazenados em uma única `List<Employee>` (upcasting), com cada objeto executando a sua própria versão de `Payment()` em tempo de execução
- Encapsulamento com construtores (encadeamento com `: base(...)`) e propriedades somente leitura (`{ get; }`), tornando os objetos imutáveis após a criação
- Taxa do bônus mantida como constante de domínio (`BonusRate`), evitando número mágico
- `EmployeeTypeEnum` para escolher o tipo de funcionário, validado com `Enum.TryParse` + `Enum.IsDefined`
- Sobreposição de `ToString()` para exibir o nome do funcionário
- Validação de entrada usando `TryParse` + laços de repetição com mensagens de erro específicas de cada campo, evitando exceções não tratadas em dados inválidos vindos do console
- Valores monetários tratados com `decimal` e pagamentos exibidos com duas casas decimais

## Tecnologias

- C# / .NET 10
- Aplicação Console

## Regras de Negócio

- O pagamento de um funcionário é a quantidade de horas trabalhadas multiplicada pelo valor por hora
- O pagamento de um funcionário terceirizado inclui também um bônus de 110% da despesa adicional
- A quantidade de funcionários deve ser maior que zero
- O tipo de funcionário deve ser `0` (interno) ou `1` (terceirizado)
- O nome não pode ser vazio nem conter apenas espaços
- Horas, valor por hora e despesa adicional não podem ser negativos
- Valores decimais seguem a cultura da máquina (em sistemas `pt-BR`, a vírgula é o separador, ex: `15,50`)

## Exemplo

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

## Estrutura do Projeto

```
EmployeePayrollPolymorphism/
├── Program.cs
└── Entities/
    ├── Employee.cs
    ├── OutsourcedEmployee.cs
    └── Enums/
        └── EmployeeTypeEnum.cs
```

## Como Executar

```bash
dotnet run
```

## Autor

Gustavo Mollica
