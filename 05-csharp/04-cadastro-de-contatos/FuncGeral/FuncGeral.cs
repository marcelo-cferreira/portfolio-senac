using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto
{
    public class FuncGeral
    {
        /******************************************************************************
         Nome da Função: PegaInt
             Parametros: string
                Retorno: int
            Dt. Criação: 22/09/2026
             Observação: Esta função é responsável por receber uma string e validar como
                         um inteiro
             Criado por: mFacine (Monstro)
        ******************************************************************************/
        public int PegaInt(string ps_Msg)
        {
            int i_Result = 0;
            bool b_Valida = false;

            do
            {
                Console.Write(ps_Msg);
                b_Valida = int.TryParse(Console.ReadLine(), out i_Result);
            } while (!b_Valida);

            return i_Result;
        }

        /******************************************************************************
        Nome da Função: PegaDouble
            Parametros: string
               Retorno: double
           Dt. Criação: 22/09/2026
            Observação: Esta função é responsável por receber uma string e validar como
                        um double
            Criado por: mFacine (Monstro)
        ******************************************************************************/
        public double PegaDouble(string ps_Msg)
        {
            double d_Result = 0;
            bool b_Valida = false;

            do
            {
                Console.Write(ps_Msg);
                b_Valida = double.TryParse(Console.ReadLine(), out d_Result);
            } while (!b_Valida);

            return d_Result;
        }

        /******************************************************************************
        Nome da Função: PegaDateTime
            Parametros: string
               Retorno: DateTime
           Dt. Criação: 22/09/2026
            Observação: Esta função é responsável por receber uma string e validar como
                        um DateTime
            Criado por: mFacine (Monstro)
        ******************************************************************************/
        public DateTime PegaDateTime(string ps_Msg)
        {
            DateTime dt_Result = DateTime.MinValue;
            bool b_Valida = false;

            do
            {
                Console.Write(ps_Msg);
                b_Valida = DateTime.TryParse(Console.ReadLine(), out dt_Result);
            } while (!b_Valida);

            return dt_Result;
        }

        /******************************************************************************
        Nome da Função: PegaString
            Parametros: string
               Retorno: string
           Dt. Criação: 22/09/2026
            Observação: Esta função é responsável por receber uma string e retornar uma 
                        string
            Criado por: mFacine (Monstro)
        ******************************************************************************/
        public string PegaString(string ps_Msg)
        {
            Console.Write(ps_Msg);
            return Console.ReadLine();
        }

        /******************************************************************************
         Nome da Função: PegaRange
             Parametros: string, int, int
                Retorno: int
            Dt. Criação: 22/09/2026
             Observação: Esta função é responsável por receber uma string e validar como
                         um inteiro entre um Range
             Criado por: mFacine (Monstro)
        ******************************************************************************/
        public int PegaRange(string ps_Msg, int pi_Min, int pi_Max)
        {
            int i_Result = 0;
            bool b_Valida = false;

            do
            {
                Console.Write(ps_Msg);
                b_Valida = int.TryParse(Console.ReadLine(), out i_Result) && i_Result >= pi_Min && i_Result <= pi_Max;
            } while (!b_Valida);

            return i_Result;
        }
    }
}