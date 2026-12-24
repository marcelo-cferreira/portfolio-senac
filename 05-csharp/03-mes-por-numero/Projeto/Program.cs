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

            int i_NrMes = 0;

            // repete a leitura até o usuário digitar um número de 1 a 12
            do
            {
                Console.Write("Digite o numero do mês (1 a 12): ");
                int.TryParse(Console.ReadLine(), out i_NrMes);
            } while (i_NrMes < 1 || i_NrMes > 12);

            // o vetor começa na posição 0, por isso o mês 1 fica em s_NmMes[0]
            Console.WriteLine("O mês correspondente é: {0}", s_NmMes[i_NrMes - 1]);
            Console.ReadLine();
        }
    }
}
