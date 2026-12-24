# C# (.NET)

Programas de console em C# feitos no Visual Studio, de julho a outubro de 2026.

| Projeto | O que pratica |
|---|---|
| [01-variaveis](01-variaveis/) | Tipos de dados (`int`, `double`, `bool`, `char`, `string`, `DateTime`, `TimeSpan`), classe com campos e saída formatada (`{0:C}`, `ToString("dd/MM/yyyy")`). |
| [02-caderno-de-exercicios](02-caderno-de-exercicios/) | Caderno das aulas de entrada e saída. Os exercícios ficam comentados e só o último está ativo. Detalhes abaixo. |
| [03-mes-por-numero](03-mes-por-numero/) | Vetor de `string`, leitura com validação (`int.TryParse` dentro de `do while`) e índice começando em 0. |
| [04-cadastro-de-contatos](04-cadastro-de-contatos/) | **Projeto principal do módulo.** Menu, `struct`, `List<T>`, classe de funções de validação e gravação em arquivo texto. |
| [05-gerenciador-de-habitos](05-gerenciador-de-habitos/) | Classe com propriedades e construtor, lista de objetos e `foreach` (.NET 10). |

## Caderno de exercícios

Em `02-caderno-de-exercicios/Entrada_Saida/Program.cs` estão, em ordem:

1. Tabuada escrita linha a linha.
2. Valor de laudas e parcelamento em 3 vezes.
3. Saudação com o nome digitado.
4. Nome e sobrenome: concatenação, `IndexOf` e `Substring` (algumas partes ficaram incompletas).
5. Situação do aluno pela média, com `if` aninhado.
6. Calculadora com menu de operações.
7. Validação de placa no padrão Mercosul, comparando os códigos ASCII de cada caractere.
8. Triângulo de asteriscos com `for` e `new string('*', i)`. É o exercício ativo.

Para rodar outro exercício, comente o atual e tire o comentário do que quiser testar.

## Como executar

Os projetos 01 a 04 usam .NET Framework 4.8 e o 05 usa .NET 10.

- **Visual Studio 2022 ou mais novo:** abra o arquivo `.slnx` da pasta e aperte F5.
- **Só o projeto 05, pelo terminal:** `dotnet run --project 05-gerenciador-de-habitos/GerenciadorHabitos`

## Testes feitos nesta revisão (24/12/2026)

- Os cinco projetos compilam sem erro.
- `03-mes-por-numero`: recusa 0, 13 e texto, e mostra JANEIRO (1), JULHO (7) e DEZEMBRO (12).
- `04-cadastro-de-contatos`: roteiro completo descrito no [README do projeto](04-cadastro-de-contatos/README.md#testes).
