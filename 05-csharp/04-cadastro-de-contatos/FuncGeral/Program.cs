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


            Console.WriteLine("Menu de Opções");
            for (int i = 0; i < ps_Itens.Length; i++)
            {
                Console.WriteLine(ps_Itens[i]);
            }
            Console.WriteLine();
            Console.Write("Digite a opção desejada: ");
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
                                                 obj_Contato.dt_Nasc.ToString("dd/MM/yyyy"));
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
                                        Console.Clear();
                                        Tela_Contato();
                                        Console.SetCursorPosition(9, 3);
                                        Console.Write(Lista_Contatos[i].s_Nm);
                                        Console.SetCursorPosition(12, 5);
                                        Console.Write(Lista_Contatos[i].s_Cel);
                                        Console.SetCursorPosition(11, 7);
                                        Console.Write(Lista_Contatos[i].s_Mail);
                                        Console.SetCursorPosition(18, 9);
                                        Console.Write(Lista_Contatos[i].dt_Nasc.ToString("dd/MM/yyyy"));
                                        Console.SetCursorPosition(0, 11);
                                        b_Encontra = true;

                                        obj_Contato = Lista_Contatos[i];


                                        if (obj_FuncGeral.PegaString("Deseja alterar o nome (S/N)").ToUpper() == "S")
                                        {
                                            Console.SetCursorPosition(9, 3);
                                            Console.Write(new string(' ', 34));
                                            Console.SetCursorPosition(9, 3);
                                            obj_Contato.s_Nm = obj_FuncGeral.PegaString("");

                                        }
                                        Console.SetCursorPosition(0, 11);
                                        Console.Write(new string(' ', 50));
                                        Console.SetCursorPosition(0, 11);
                                        if (obj_FuncGeral.PegaString("Deseja alterar o Celular  (S/N)").ToUpper() == "S")
                                        {
                                            Console.SetCursorPosition(12, 5);
                                            Console.Write(new string(' ', 30));
                                            Console.SetCursorPosition(12, 5);
                                            obj_Contato.s_Cel = obj_FuncGeral.PegaString("");

                                        }
                                        Console.SetCursorPosition(0, 11);
                                        Console.Write(new string(' ', 50));
                                        Console.SetCursorPosition(0, 11);
                                        if (obj_FuncGeral.PegaString("Deseja alterar o Email (S/N)").ToUpper() == "S")
                                        {
                                            Console.SetCursorPosition(11, 7);
                                            Console.Write(new string(' ', 31));
                                            Console.SetCursorPosition(11, 7);
                                            obj_Contato.s_Mail = obj_FuncGeral.PegaString("");

                                        }
                                        Console.SetCursorPosition(0, 11);
                                        Console.Write(new string(' ', 50));
                                        Console.SetCursorPosition(0, 11);
                                        if (obj_FuncGeral.PegaString("Deseja alterar o Email (S/N)").ToUpper() == "S")
                                        {

                                            Console.SetCursorPosition(1, 12);
                                            Console.Write(new string(' ', 25));
                                            Console.SetCursorPosition(1, 12);
                                            obj_Contato.dt_Nasc = obj_FuncGeral.PegaDateTime("");

                                        }

                                        Console.SetCursorPosition(0, 11);
                                        Console.Write(new string(' ', 50));
                                        Console.SetCursorPosition(0, 11);
                                        break;

                                    }
                                }

                                if (b_Encontra)
                                {
                                            Console.WriteLine();
                                }
                                        

                            } while (obj_FuncGeral.PegaString("Deseja Alterar outro contato(S/N)?").ToUpper() == "S");


                            break;
                        }

                    case 3:
                        {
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
                                        Console.Clear();
                                        Tela_Contato();
                                        Console.SetCursorPosition(9, 3);
                                        Console.Write(Lista_Contatos[i].s_Nm);
                                        Console.SetCursorPosition(12, 5);
                                        Console.Write(Lista_Contatos[i].s_Cel);
                                        Console.SetCursorPosition(11, 7);
                                        Console.Write(Lista_Contatos[i].s_Mail);
                                        Console.SetCursorPosition(18, 9);
                                        Console.Write(Lista_Contatos[i].dt_Nasc.ToString("dd/MM/yyyy"));
                                        Console.SetCursorPosition(0, 11);
                                        b_Encontra = true;
                                        break;
                                    }
                                }
                                if (!b_Encontra)
                                {
                                    Console.WriteLine("Contato não encontrado!");

                                }


                                break;
                            } while (obj_FuncGeral.PegaString("Deseja Alterar outro contato(S/N)?").ToUpper() == "S");

                            Console.ReadLine();

                            break;

                        }

                    case 4:
                                {

                                    Console.Clear();


                                    int i_Cont = 0;


                                    for (int i = 0; i < Lista_Contatos.Count; i++)
                                    {
                                        if (Lista_Contatos[i].s_Nm != string.Empty)
                                        {
                                            Tela_Contato();
                                            Console.SetCursorPosition(9, 3 + i_Cont);
                                            Console.Write(Lista_Contatos[i].s_Nm);
                                            Console.SetCursorPosition(12, 5 + i_Cont);
                                            Console.Write(Lista_Contatos[i].s_Cel);
                                            Console.SetCursorPosition(11, 7 + i_Cont);
                                            Console.Write(Lista_Contatos[i].s_Mail);
                                            Console.SetCursorPosition(18, 9 + i_Cont);
                                            Console.Write(Lista_Contatos[i].dt_Nasc.ToString("dd/MM/yyyy"));
                                            Console.SetCursorPosition(0, 11 + i_Cont);
                                            i_Cont += 11;
                                        }
                                        Console.ReadLine();
                                    }
                                    break;
                                }

                            case 5:
                                {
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
                                                Console.Clear();
                                                Tela_Contato();
                                                Console.SetCursorPosition(9, 3);
                                                Console.Write(Lista_Contatos[i].s_Nm);
                                                Console.SetCursorPosition(12, 5);
                                                Console.Write(Lista_Contatos[i].s_Cel);
                                                Console.SetCursorPosition(11, 7);
                                                Console.Write(Lista_Contatos[i].s_Mail);
                                                Console.SetCursorPosition(18, 9);
                                                Console.Write(Lista_Contatos[i].dt_Nasc.ToString("dd/MM/yyyy"));
                                                Console.SetCursorPosition(0, 11);
                                                b_Encontra = true;

                                        Lista_Contatos[i] = obj_Contato;

                                        break;
                                            }
                                        }
                                        if (!b_Encontra)
                                        {
                                            Console.WriteLine("Contato não encontrado!");

                                        }
                                    } while (obj_FuncGeral.PegaString("Deseja Buscar outro contato(S/N)?").ToUpper() == "S");


                                    break;
                                }

                            }
                        } while (true) ;

               

        public static void ImportaDados(string ps_Path)
        {
            if (File.Exists(ps_Path))
            {
                string s_Line = string.Empty;

                int i_Cont = 0;


                StreamReader obj_SR = new StreamReader(ps_Path);
                while (!obj_SR.EndOfStream)
                {

                    Contato obj_Contato = new Contato();

                    s_Line = obj_SR.ReadLine();
                    string[] s_Dados = s_Line.Split(',');


                    obj_Contato.s_Nm = s_Dados[0];
                    obj_Contato.s_Cel = s_Dados[1];
                    obj_Contato.s_Mail = s_Dados[2];
                    obj_Contato.dt_Nasc = DateTime.Parse(s_Dados[3]);

                    Lista_Contatos.Add(obj_Contato);
                }
                obj_SR.Close();

                Console.WriteLine("Dados importados com sucesso!");
                Console.ReadLine();

            }
            else
            {
                Console.WriteLine("O arquivo de importação não existe, \nverifique o caminho do arquivo");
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