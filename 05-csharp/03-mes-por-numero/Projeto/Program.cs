using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto
{
    internal class Program
    {
        static void Main(string[] args)
        {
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
                                     * ┼ 197          * ╬ 206

             */

            //Console.WriteLine("╔══════╦══════════════╗");
            //Console.WriteLine("║ Data ║ {0} ║                    ║");
            //Console.WriteLine("╚══════╩══════════════╝");



            string[] s_NmMes = {"JANEIRO",
                                "FEVEREIRO",
                                "MARÇO",
                                "ABRIL",
                                "MAIO",
                                "JUNHO",
                                "JULHO",
                                "AGOSTO",
                                "SETEMBRO",
                                "OUTUBRO",
                                "NOVEMBRO",
                                "DEZEMBRO"};

            Console.WriteLine("Digite o numero ");
            i_NrMes = Convert.ToInt16](Console.ReadLine());

            Console.Write("Omês correspondente é: ");
        }
    }
}
