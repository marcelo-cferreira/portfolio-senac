# Banco de dados (MySQL)

Funções (UDF) e consultas que escrevi nas aulas da UC4, em outubro de 2026. Tudo está em [`funcoes-e-consultas.sql`](funcoes-e-consultas.sql).

O banco usado é a `loja_teste` da TechStore Brasil, que faz parte do material do professor [Haroldo Curti](https://github.com/haroldocurti/TDS01-UC4). Ele não está copiado aqui.

## O que tem no arquivo

| Parte | O que pratica | Origem |
|---|---|---|
| `fn_situacao_estoque` | Função de uma linha com `CASE` | Exemplo da Aula 02, digitado acompanhando a aula |
| `fn_frete` | `BEGIN ... END`, `DECLARE`, `IF / ELSEIF` e `IN (...)` | Aula 02: o professor deu o esqueleto, e as regras são minhas |
| `fn_preco_com_imposto` | Cálculo com `ROUND` | Aula 05, exercício 1 |
| `fn_faixa_preco` | `CASE` com faixas de valor | Aula 05, exercício 2 |
| Consultas | Função dentro de `SELECT`, `WHERE`, `ORDER BY`, `LIMIT`, `GROUP BY`, `HAVING` e `AVG` | Aulas de consulta |

## Como executar

1. Crie a base `loja_teste` rodando o [`loja_teste_completo.sql`](https://github.com/haroldocurti/TDS01-UC4/blob/main/Data/loja_teste_completo.sql) do repositório do professor.
2. Rode o `funcoes-e-consultas.sql` no MySQL Workbench, no phpMyAdmin ou no terminal:

```
mysql -u root -p < funcoes-e-consultas.sql
```

## Testes

Executado em 24/12/2026 no MySQL 8.4.9, com a `loja_teste` original. Todos os resultados bateram com o esperado:

| Teste | Esperado | Obtido |
|---|---|---|
| `fn_frete` para SP, MG, RS e AM com R$ 100, e AM com R$ 300 | 15, 25, 30, 45, 0 | 15, 25, 30, 45, 0 |
| `fn_preco_com_imposto(100, 18)`, `(250, 18)`, `(80, 0)` | 118, 295, 80 | 118, 295, 80 |
| `fn_faixa_preco` de 49,99, 50, 199,99 e 1000 | Econômico, Intermediário, Intermediário, Luxo | igual |
| Produtos por faixa de preço | Econômico 24, Intermediário 28, Premium 15, Luxo 1 | igual |
| Produtos por situação de estoque | Ok 38, Atenção 17, Excesso 7, Repor 6 | igual |

## Correção feita na revisão

Na `fn_preco_com_imposto` eu tinha usado `//` para comentar. No MySQL o comentário de linha é `--`, então a função não era criada e a consulta que usava a função também falhava. Trocar `//` por `--` resolveu.
