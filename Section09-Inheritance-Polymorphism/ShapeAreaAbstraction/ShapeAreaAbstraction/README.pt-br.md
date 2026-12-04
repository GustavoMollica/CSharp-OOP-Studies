🇧🇷 Português | 🇺🇸 [English](README.md)

# Área de Formas com Abstração

Aplicação console simples em C# para praticar classes e métodos abstratos: uma classe base abstrata que não pode ser instanciada e obriga cada classe derivada a implementar o seu próprio cálculo de área.

## Visão Geral

Este exercício modela formas geométricas: retângulos e círculos. Toda forma tem uma cor, e cada tipo de forma calcula a sua área de um jeito diferente. O usuário cadastra N formas, e a aplicação mostra a área de cada uma, na mesma ordem em que foram digitadas.

## Funcionalidades

- Classe abstrata: `Shape` é `abstract`, então não pode ser instanciada, e o seu construtor é `protected`, usado apenas pelas classes derivadas
- Método abstrato: `Area()` não tem implementação em `Shape`, obrigando `Rectangle` e `Circle` a implementá-lo
- `sealed override` nas duas implementações de `Area()`, impedindo novas sobreposições em classes derivadas mais abaixo na hierarquia
- Todas as formas armazenadas em uma única `List<Shape>` (upcasting), com cada objeto executando a sua própria versão de `Area()` em tempo de execução
- Encapsulamento com construtores (encadeamento com `: base(...)`) e propriedades somente leitura (`{ get; }`), tornando os objetos imutáveis após a criação
- Área do círculo calculada com `Math.PI` e `Math.Pow`, mantendo a precisão completa no domínio e formatando apenas na saída
- `ShapeTypeEnum` para o menu do console e `ShapeColorEnum` para a cor da forma, ambos validados com `Enum.TryParse` + `Enum.IsDefined`
- Entrada da cor sem diferenciar maiúsculas de minúsculas (`black`, `Black` e `BLACK` são aceitos)
- Validação de entrada usando `TryParse` + laços de repetição com mensagens de erro específicas de cada campo, evitando exceções não tratadas em dados inválidos vindos do console

## Tecnologias

- C# / .NET 10
- Aplicação Console

## Regras de Negócio

- A área de um retângulo é a largura multiplicada pela altura
- A área de um círculo é π multiplicado pelo quadrado do raio
- Toda forma tem uma cor: `Black`, `Blue` ou `Red`
- A quantidade de formas deve ser maior que zero
- O tipo de forma deve ser `0` (retângulo) ou `1` (círculo)
- Largura, altura e raio devem ser maiores que zero
- As áreas são exibidas com duas casas decimais
- Valores decimais seguem a cultura da máquina (em sistemas `pt-BR`, a vírgula é o separador, ex: `4,5`)

## Exemplo

```
Quantas formas serao inseridas?
2
Digite o numero correspondente a forma que sera criada:
0 - Retangulo
1 - Circulo
0

Qual a cor? (Black/Blue/Red)
black
Digite a largura do retangulo:
4,0
Digite a altura do retangulo:
5,0
Digite o numero correspondente a forma que sera criada:
0 - Retangulo
1 - Circulo
1

Qual a cor? (Black/Blue/Red)
Green
Cor invalida, digite Black, Blue ou Red.
Red
Digite o raio do circulo:
3,0

AREA DAS FORMAS:
20,00
28,27
```

## Estrutura do Projeto

```
ShapeAreaAbstraction/
├── Program.cs
└── Entities/
    ├── Shape.cs
    ├── Rectangle.cs
    ├── Circle.cs
    └── Enums/
        ├── ShapeColorEnum.cs
        └── ShapeTypeEnum.cs
```

## Como Executar

```bash
dotnet run
```

## Autor

Gustavo Mollica
