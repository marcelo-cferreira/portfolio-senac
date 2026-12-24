using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Projeto
{
    internal class Program
    {
        /******************************************************************************
        Nome da Struct: Contato
           Dt. Criação: 22/09/2026
            Observação: Usamos as propriedades Get e Set para facilitar Leitura e Escrita 
            Criado por: mFacine (Monstro)
        ******************************************************************************/
        public struct Contato
        {
            public string s_Nm { get; set; }
            public string s_Mail { get; set; }
            public string s_Cel { get; set; }
            public DateTime dt_Nasc { get; set; }
        }


        //istanciando do objeto de funçoes gerais aonde a instancia é static 
        static FuncGeral obj_FuncGeral = new FuncGeral();

        //instancia da struct Contato aonde a instancia é public e não static, pois a struct é um tipo de valor e não de referência.
        static Contato obj_Contato = new Contato();

        //Lista dos contatos
        static List<Contato> Lista_Contatos = new List<Contato>();

        //Criar o caminho do arquivo de texto para salvar os contatos(TXT) 
        //Vamos usar o BaseDirectory para funcionar em qualquer computador, pois ele pega o caminho do diretório base do projeto.

        static string s_Path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Contatos.txt");

        //Alecine/ToDo: Importar os dados do arquivo de texto para a lista de contatos, caso o arquivo exista ImportContatos();

        static string[] s_ItensMenu = {"Incluir",
                               "Alterar",
                               "Excluir",
                               "Buscar Todos",
                               "Buscar Um",
                               "Sair"};


        static void PopulaMenu(string[] ps_Itens)
        {


            Console.Clear();
            Console.WriteLine("Menu de Opções");

            // mostra o número de cada opção; "Sair" é o último item e usa o 0
            for (int i = 0; i < ps_Itens.Length - 1; i++)
            {
                Console.WriteLine("{0} - {1}", i + 1, ps_Itens[i]);
            }
            Console.WriteLine("0 - {0}", ps_Itens[ps_Itens.Length - 1]);
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            int i_Op = 0;

            ImportaDados(s_Path);

            do
            {
                PopulaMenu(s_ItensMenu);

                i_Op = obj_FuncGeral.PegaRange("Entre com sua opção (0, 1, 2, 3, 4 ou 5): ", 0, 5);

                switch (i_Op)
                {
                    case 0:
                        {
                            Console.Clear();

                            StreamWriter obj_SW = new StreamWriter(s_Path, false);

                            for (int i = 0; i < Lista_Contatos.Count; i++)
                            {
                                obj_Contato.s_Nm = Lista_Contatos[i].s_Nm;
                                obj_Contato.s_Cel = Lista_Contatos[i].s_Cel;
                                obj_Contato.s_Mail = Lista_Contatos[i].s_Mail;
                                obj_Contato.dt_Nasc = Lista_Contatos[i].dt_Nasc;

                                obj_SW.WriteLine(obj_Contato.s_Nm + "," +
                                                 obj_Contato.s_Cel + "," +
                                                 obj_Contato.s_Mail + "," +
                                                 obj_Contato.dt_Nasc.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture));
                            }

                            obj_SW.Close();
                            Environment.Exit(0);
                            break;
                        }
                    case 1:
                        {
                            do
                            {
                                Tela_Contato();
                                Console.SetCursorPosition(9, 3);
                                obj_Contato.s_Nm = obj_FuncGeral.PegaString("");
                                Console.SetCursorPosition(12, 5);
                                obj_Contato.s_Cel = obj_FuncGeral.PegaString("");
                                Console.SetCursorPosition(11, 7);
                                obj_Contato.s_Mail = obj_FuncGeral.PegaString("");
                                Console.SetCursorPosition(18, 9);
                                obj_Contato.dt_Nasc = obj_FuncGeral.PegaDateTime("");
                                Console.SetCursorPosition(1, 12);

                                Lista_Contatos.Add(obj_Contato);

                            } while (obj_FuncGeral.PegaString("Deseja incluir outro contato(S/N)?").ToUpper() == "S");

                            Console.ReadLine();


                            break;
                        }

                    case 2:
                        {
                            // ALTERAR: busca pelo nome, pergunta campo a campo e grava a alteração na lista
                            do
                            {
                                Console.Clear();
                                string s_Nome = string.Empty;
                                bool b_Encontra = false;

                                s_Nome = obj_FuncGeral.PegaString("Digite o nome do contato que deseja alterar: ");

                                for (int i = 0; i < Lista_Contatos.Count; i++)
                                {
                                    if (Lista_Contatos[i].s_Nm.ToUpper() == s_Nome.ToUpper())
                                    {
                                        MostraContato(Lista_Contatos[i]);
                                        b_Encontra = true;

                                        // obj_Contato é uma cópia (struct), por isso no final ela volta para a lista
                                        obj_Contato = Lista_Contatos[i];

                                        if (obj_FuncGeral.PegaString("Deseja alterar o nome (S/N)").ToUpper() == "S")
                                        {
                                            Console.SetCursorPosition(9, 3);
                                            Console.Write(new string(' ', 25));
                                            Console.SetCursorPosition(9, 3);
                                            obj_Contato.s_Nm = obj_FuncGeral.PegaString("");
                                        }
                                        LimpaLinha(11);
                                        if (obj_FuncGeral.PegaString("Deseja alterar o Celular (S/N)").ToUpper() == "S")
                                        {
                                            Console.SetCursorPosition(12, 5);
                                            Console.Write(new string(' ', 22));
                                            Console.SetCursorPosition(12, 5);
                                            obj_Contato.s_Cel = obj_FuncGeral.PegaString("");
                                        }
                                        LimpaLinha(11);
                                        if (obj_FuncGeral.PegaString("Deseja alterar o Email (S/N)").ToUpper() == "S")
                                        {
                                            Console.SetCursorPosition(11, 7);
                                            Console.Write(new string(' ', 23));
                                            Console.SetCursorPosition(11, 7);
                                            obj_Contato.s_Mail = obj_FuncGeral.PegaString("");
                                        }
                                        LimpaLinha(11);
                                        if (obj_FuncGeral.PegaString("Deseja alterar a Data de Nascimento (S/N)").ToUpper() == "S")
                                        {
                                            Console.SetCursorPosition(18, 9);
                                            Console.Write(new string(' ', 16));
                                            Console.SetCursorPosition(18, 9);
                                            obj_Contato.dt_Nasc = obj_FuncGeral.PegaDateTime("");
                                        }

                                        Lista_Contatos[i] = obj_Contato;   // grava a alteração na lista

                                        LimpaLinha(11);
                                        Console.WriteLine("Contato alterado!");
                                        break;
                                    }
                                }

                                if (!b_Encontra)
                                {
                                    Console.WriteLine("Contato não encontrado!");
                                }

                            } while (obj_FuncGeral.PegaString("Deseja alterar outro contato(S/N)?").ToUpper() == "S");

                            break;
                        }

                    case 3:
                        {
                            // EXCLUIR: busca pelo nome, mostra o contato e remove da lista depois da confirmação
                            do
                            {
                                Console.Clear();
                                string s_Nome = string.Empty;
                                bool b_Encontra = false;

                                s_Nome = obj_FuncGeral.PegaString("Digite o nome do contato que deseja excluir: ");

                                for (int i = 0; i < Lista_Contatos.Count; i++)
                                {
                                    if (Lista_Contatos[i].s_Nm.ToUpper() == s_Nome.ToUpper())
                                    {
                                        MostraContato(Lista_Contatos[i]);
                                        b_Encontra = true;

                                        if (obj_FuncGeral.PegaString("Confirma a exclusão deste contato (S/N)?").ToUpper() == "S")
                                        {
                                            Lista_Contatos.RemoveAt(i);
                                            LimpaLinha(11);
                                            Console.WriteLine("Contato excluído!");
                                        }
                                        else
                                        {
                                            LimpaLinha(11);
                                            Console.WriteLine("Exclusão cancelada.");
                                        }
                                        break;
                                    }
                                }

                                if (!b_Encontra)
                                {
                                    Console.WriteLine("Contato não encontrado!");
                                }

                            } while (obj_FuncGeral.PegaString("Deseja excluir outro contato(S/N)?").ToUpper() == "S");

                            break;
                        }

                    case 4:
                        {
                            // BUSCAR TODOS: mostra um contato por vez
                            Console.Clear();

                            if (Lista_Contatos.Count == 0)
                            {
                                Console.WriteLine("Nenhum contato cadastrado.");
                                Console.ReadLine();
                                break;
                            }

                            for (int i = 0; i < Lista_Contatos.Count; i++)
                            {
                                MostraContato(Lista_Contatos[i]);
                                Console.Write("Contato {0} de {1}. Aperte Enter para continuar.", i + 1, Lista_Contatos.Count);
                                Console.ReadLine();
                            }
                            break;
                        }

                    case 5:
                        {
                            // BUSCAR UM: só mostra o contato, sem mudar a lista
                            do
                            {
                                Console.Clear();
                                string s_Nome = string.Empty;
                                bool b_Encontra = false;

                                s_Nome = obj_FuncGeral.PegaString("Digite o nome do contato que deseja buscar: ");

                                for (int i = 0; i < Lista_Contatos.Count; i++)
                                {
                                    if (Lista_Contatos[i].s_Nm.ToUpper() == s_Nome.ToUpper())
                                    {
                                        MostraContato(Lista_Contatos[i]);
                                        b_Encontra = true;
                                        break;
                                    }
                                }
                                if (!b_Encontra)
                                {
                                    Console.WriteLine("Contato não encontrado!");
                                }
                            } while (obj_FuncGeral.PegaString("Deseja buscar outro contato(S/N)?").ToUpper() == "S");

                            break;
                        }

                }
            } while (true);
        }

        // Mostra os dados de um contato dentro da moldura da Tela_Contato
        static void MostraContato(Contato p_Contato)
        {
            Tela_Contato();
            Console.SetCursorPosition(9, 3);
            Console.Write(p_Contato.s_Nm);
            Console.SetCursorPosition(12, 5);
            Console.Write(p_Contato.s_Cel);
            Console.SetCursorPosition(11, 7);
            Console.Write(p_Contato.s_Mail);
            Console.SetCursorPosition(18, 9);
            Console.Write(p_Contato.dt_Nasc.ToString("dd/MM/yyyy"));
            Console.SetCursorPosition(0, 11);
        }

        // Apaga o texto de uma linha da tela e deixa o cursor no começo dela
        static void LimpaLinha(int pi_Linha)
        {
            Console.SetCursorPosition(0, pi_Linha);
            Console.Write(new string(' ', 60));
            Console.SetCursorPosition(0, pi_Linha);
        }


               

        public static void ImportaDados(string ps_Path)
        {
            if (File.Exists(ps_Path))
            {
                string s_Line = string.Empty;



                StreamReader obj_SR = new StreamReader(ps_Path);
                while (!obj_SR.EndOfStream)
                {

                    Contato obj_Contato = new Contato();

                    s_Line = obj_SR.ReadLine();
                    string[] s_Dados = s_Line.Split(',');


                    obj_Contato.s_Nm = s_Dados[0];
                    obj_Contato.s_Cel = s_Dados[1];
                    obj_Contato.s_Mail = s_Dados[2];
                    // lê a data no mesmo formato em que ela foi gravada (dd/MM/yyyy)
                    obj_Contato.dt_Nasc = DateTime.ParseExact(s_Dados[3], "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

                    Lista_Contatos.Add(obj_Contato);
                }
                obj_SR.Close();

                Console.WriteLine("Dados importados com sucesso!");
                Console.ReadLine();

            }
            else
            {
                // na primeira execução ainda não existe o arquivo: a lista começa vazia
                Console.WriteLine("Nenhum contato salvo ainda. A lista começa vazia.");
                Console.ReadLine();
            }
        }

        static void Tela_Contato()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║              CONTATO             ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine("║ NOME:                            ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine("║ CELULAR:                         ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine("║ EMAIL:                           ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine("║ DT NASCIMENTO                    ║");
            Console.WriteLine("╚══════════════════════════════════╝");




        }


                
                        /* Setas    * Sombras     * Linha Única    * Linha Dupla
             * ↑ 24     * ░ 176       * ┤ 180          * ╣ 185
             * ↓ 25     * ▒ 177       * │ 179          * ║ 186
             * → 26     * ▓ 178       * ┐ 191          * ╗ 187
             * ← 27                   * ┘ 217          * ╝ 188
             * ▲ 30                   * └ 192          * ╚ 200
             * ▼ 31                   * ┌ 218          * ╔ 201
                                      * ┴ 193          * ╩ 202
                                      * ┬ 194          * ╦ 203
                                      * ├ 195          * ╠ 204
                                      * ─ 196          * ═ 205
                                      * ┼ 197          * ╬ 206         */

        
    }
}