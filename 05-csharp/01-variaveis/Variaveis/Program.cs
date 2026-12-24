using System;

namespace Didatica
{
    class Program
    {
        static void Main(string[] args)
        {
            Variaveis obj_Variaveis = new Variaveis();
            TelaVariaveis obj_TelaVariaveis = new TelaVariaveis();

            Console.WriteLine("                    Nome: {0}",obj_Variaveis.s_NmAluno);
            Console.WriteLine("                   Idade: {0}" , obj_Variaveis.i_Idade+" anos");
            Console.WriteLine("                  Altura: {0} m" , obj_Variaveis.d_Alt);
            Console.WriteLine("               Matricula: {0}" , obj_Variaveis.b_Matriculado ? "SIM" : "NÃO");
            Console.WriteLine("                   Turma: {0}" , obj_Variaveis.c_Turma);
            Console.WriteLine("                  Faltas: {0}" , obj_Variaveis.i_QtdFaltas);
            Console.WriteLine("                     CPF: {0}" , obj_Variaveis.s_CPF);
            Console.WriteLine("              Nota Final: {0}" , obj_Variaveis.d_NtFinal);
            Console.WriteLine("                 Salario: {0:C}" , obj_Variaveis.d_Sal);
            Console.WriteLine("      Data de Nascimento: {0}" , obj_Variaveis.dt_Nasc.ToString("dd/MM/yyyy"));
            Console.WriteLine("         Hora de Entrada: {0}" , obj_Variaveis.h_Entrada);
            Console.WriteLine("    Quantidade de Alunos: {0}" , obj_Variaveis.i_QuantAlun);
            Console.WriteLine("       Código do Produto: {0}" , obj_Variaveis.s_CodProd);
            Console.WriteLine("              Disponivel: {0}" , obj_Variaveis.b_Dispnivel);
            Console.WriteLine("         Peso do Produto: {0}" , obj_Variaveis.d_PesoProd+"Kg");
            Console.WriteLine("                Telefone: {0}" , obj_Variaveis.s_Tel);
            Console.WriteLine("                  Gênero: {0}" , obj_Variaveis.c_Gen);
            Console.WriteLine("       Desconto Aplicado: {0}%" , obj_Variaveis.d_DescAplic);
            Console.WriteLine("                  Número: {0}" , obj_Variaveis.s_Num);
            Console.WriteLine("                   Email: {0}" , obj_Variaveis.s_Mail);
            Console.WriteLine("  Temperatura Registrada: {0}" , obj_Variaveis.d_TempReg);
            Console.WriteLine("                     Ano: {0}" , obj_Variaveis.i_Ano);
            Console.WriteLine("                   Tecla: {0}" , obj_Variaveis.c_Tecla);
            Console.WriteLine("                    Path: {0}" , obj_Variaveis.s_Path);
            Console.WriteLine("                 Aprovada:{0}", obj_Variaveis.b_Aprovado);
            Console.WriteLine("    Distância Percorrida: {0}" , obj_Variaveis.d_DistPerc);
            Console.WriteLine("        Código de Acesso: {0}" , obj_Variaveis.i_CodAcess);
            Console.WriteLine("Quantidade de Habitantes: {0}" , obj_Variaveis.i_QtdeHab);
            Console.WriteLine("             Valor Total: {0}" , obj_Variaveis.d_VlrTot);
            Console.WriteLine("    Descrição do Produto: {0}" , obj_Variaveis.s_DescProd);


            Console.WriteLine("**************************************");
            Console.WriteLine("Aluno\n Exemplo");
            //Console.WriteLine(obj_Variaveis.s_NmAluno);
            Console.WriteLine("**************************************");
            Console.ReadLine();
        }
    }
}
