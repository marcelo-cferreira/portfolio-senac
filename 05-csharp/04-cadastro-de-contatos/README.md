# Cadastro de contatos (C#)

Agenda de contatos em modo console, feita em setembro e outubro de 2026. É o maior projeto em C# do curso até agora.

Cada contato tem nome, celular, e-mail e data de nascimento. Os dados ficam numa lista enquanto o programa roda e são gravados no arquivo `Contatos.txt` ao sair.

## Menu

```
1 - Incluir
2 - Alterar
3 - Excluir
4 - Buscar Todos
5 - Buscar Um
0 - Sair
```

- **Incluir:** preenche os campos dentro de uma moldura desenhada com caracteres (`╔ ═ ╗`), usando `Console.SetCursorPosition`.
- **Alterar:** busca pelo nome (sem diferenciar maiúsculas) e pergunta campo a campo o que mudar.
- **Excluir:** mostra o contato e pede confirmação antes de remover.
- **Buscar Todos:** mostra um contato por vez.
- **Buscar Um:** mostra o contato procurado.
- **Sair:** grava a lista em `Contatos.txt` (um contato por linha, campos separados por vírgula). Na próxima execução o arquivo é importado.

## O que o código usa

- `struct Contato` com propriedades `get; set;`.
- `List<Contato>` para guardar os contatos.
- Classe `FuncGeral` com funções de leitura que repetem a pergunta até a resposta ser válida: `PegaInt`, `PegaDouble`, `PegaDateTime`, `PegaString` e `PegaRange` (número dentro de um intervalo, usado no menu).
- `StreamWriter` e `StreamReader` para gravar e ler o arquivo texto.

## Como executar

Abra `FuncGeral.slnx` no Visual Studio 2022 ou mais novo e aperte F5. O arquivo `Contatos.txt` é criado na pasta do executável (`bin/Debug` ou `bin/Release`).

## Limitações conhecidas

- A lista só é gravada no arquivo quando você escolhe **0 - Sair**. Fechar a janela pelo X perde as alterações.
- Os campos são separados por vírgula, então um nome com vírgula quebra a leitura do arquivo.
- A data deve ser digitada como `dd/mm/aaaa`.

## Correções feitas na revisão (24/12/2026)

| Problema | O que estava errado | Correção |
|---|---|---|
| Não compilava (`CS1513`) | Faltava a chave que fecha o `Main` | Chave incluída |
| **Alterar** não salvava | `obj_Contato` é uma cópia da `struct`: mudar a cópia não muda a lista | A cópia volta para a lista com `Lista_Contatos[i] = obj_Contato` |
| Pergunta errada em Alterar | A 4ª pergunta dizia "Email", mas alterava a data | Texto corrigido para "Data de Nascimento" |
| **Excluir** não excluía | Só mostrava o contato, e um `break` fazia o laço rodar uma vez só | Exclusão com confirmação, usando `RemoveAt` |
| **Buscar Um** estragava dados | Copiava o último contato editado por cima do contato encontrado | Agora só mostra |
| **Buscar Todos** sobrepunha a tela | Cada contato era escrito mais abaixo, mas a tela era limpa a cada um | Um contato por vez, com "Contato X de N" |
| Menu sem números | Os itens apareciam sem o número da opção | Números de 1 a 5, e 0 para Sair |
| Mensagem de erro no primeiro uso | Sem `Contatos.txt` aparecia "o arquivo não existe, verifique o caminho" | Mensagem de lista vazia |
| Data dependia da configuração do Windows | `DateTime.Parse` muda conforme o idioma do sistema | Leitura e gravação no formato fixo `dd/MM/yyyy` |

## Testes

Feitos em 24/12/2026, com o programa compilado e respostas digitadas por um arquivo de entrada:

1. Primeira execução, sem arquivo: incluiu Ana, Bruno e Carla. Alterou o celular e a data de Bruno. Excluiu Carla. Buscou um nome que não existe. Usou Buscar Um em Ana e Buscar Todos. Saiu.
   - `Contatos.txt` ficou com Ana sem mudanças e Bruno com celular e data novos. Carla não aparece.
2. Segunda execução: importou o arquivo, excluiu Ana e saiu.
   - `Contatos.txt` ficou só com Bruno.
