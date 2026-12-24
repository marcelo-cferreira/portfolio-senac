# Correções feitas na revisão

Lista dos erros encontrados nos meus exercícios originais e do que foi feito em cada um. A revisão foi feita com ajuda de IA (Claude) em novembro e dezembro de 2026.

Além dos erros abaixo, as páginas ganharam um cabeçalho padrão (`lang`, `charset`, `viewport`), um estilo comum (`assets/estilo.css`) e o link de volta ao menu. Imagens externas viraram imagens locais. Nomes de colegas usados como exemplo foram trocados por nomes fictícios, e uma mensagem com palavrão foi reescrita.

## JavaScript: formulários e eventos

| Exercício | Erro no original | Correção |
|---|---|---|
| Par ou ímpar | `frm` e `resp` declarados duas vezes com `const`: o script não carregava | Declarações repetidas removidas |
| Situação do aluno | `queryselector` com "s" minúsculo; `media=4` atribuía em vez de comparar; aluno reprovado recebia "Parabéns" | `querySelector`, comparação `>= 4`, faixas aprovado, recuperação e reprovado |
| Caixa eletrônico | `e.preventDefault` sem `()` (a página recarregava); notas de 50 e 10 calculadas sobre o saque em vez do resto; todas as linhas diziam "R$ 100" | Chamada corrigida, cálculo sobre o resto, textos certos e limpeza do resultado anterior |
| Velocidade | Multa leve e grave estavam invertidas | Até 20% acima do limite é leve, acima disso é grave |
| Fuso horário | Ao passar da meia-noite usava `horaBrasil - 24` em vez de `horaFranca - 24` | Conta corrigida e teste `>= 24` |
| Parquímetro | Valor abaixo de R$ 1 mostrava 120 minutos com troco negativo | Mensagem de saldo insuficiente e troco com duas casas |
| Triângulo | A resposta anterior continuava na tela | Respostas limpas a cada envio |
| Revenda de veículos | Parcela sem duas casas decimais | `toFixed(2)` |

## JavaScript: laços de repetição

| Exercício | Erro no original | Correção |
|---|---|---|
| Contas do mês | `valTotal + valTotal + valor;` não guardava a soma, e o total ficava sempre 0 | `valTotal = valTotal + valor;` e exibição do número de contas |

## JavaScript: arrays

| Exercício | Situação no original | O que foi feito |
|---|---|---|
| Lista de compras | Incompleto: só existia `adicionarInicio()`, com erro, e os outros botões não tinham função | **Completado na revisão:** adicionar no início e no final, remover do início e do final, e contagem de itens |

## Node.js

| Programa | Erro no original | Correção |
|---|---|---|
| Parcelas | `for (...);` com ponto e vírgula deixava o laço vazio, e depois `i` não existia; a última parcela não somava o resto | Ponto e vírgula removido e última parcela com `valorfinal` |
| Veterinária | Dividia quilos por gramas | Peso convertido para gramas (`peso * 1000`) |
| Quadriênios | Contava quadriênios quebrados (2,5) | `Math.floor(tempo / 4)` |
| Copa do Mundo | Parênteses trocados na mensagem de 1942 e 1946 | Mensagem corrigida |

## Orientação a objetos

| Arquivo | Erro no original | Correção |
|---|---|---|
| Conta bancária | Com a senha errada avisava, mas **sacava mesmo assim** (faltava `return`) | `return` depois da senha incorreta |
| Lâmpada inteligente | `constructo` em vez de `constructor`: o brilho inicial era ignorado | Nome corrigido |
| Funcionário | Chamava `gerenciarEquipe()` no funcionário comum, que não tem esse método | Chamada feita no gerente |
| Livro | Parte do método `ler()` estava fora dele | Código movido para dentro do método |
| Processador de pagamento | O cartão de exemplo vencia em 31/12/2026 | Validade do exemplo em 2035 |

## C#

As correções do cadastro de contatos estão no [README do projeto](05-csharp/04-cadastro-de-contatos/README.md#correções-feitas-na-revisão-24122026). Nos outros:

| Projeto | Erro no original | Correção |
|---|---|---|
| Variáveis | `TelaVariaveis.cs` não estava no projeto e o programa não compilava; mostrava "True SIM : NÃO" e a data com hora | Arquivo incluído no `.csproj`, SIM/NÃO e data em `dd/MM/yyyy` |
| Mês por número | Erro de digitação (`ToInt16](`), variável não declarada e o mês nunca era mostrado | Leitura com validação de 1 a 12 e exibição do mês |

## Banco de dados (MySQL)

| Arquivo | Erro no original | Correção |
|---|---|---|
| `fn_preco_com_imposto` | Comentário com `//`, que o MySQL não aceita: a função não era criada | Comentário com `--` |
