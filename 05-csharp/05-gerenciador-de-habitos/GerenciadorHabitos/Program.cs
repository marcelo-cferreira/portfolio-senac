
using System;
using System.Collections.Generic;

namespace GerenciadorDeHabitos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Cria uma lista vazia que pode guardar vários objetos Habito.
            List<Habito> habitos = new List<Habito>();

            // Cria o primeiro hábito.
            Habito habito1 = new Habito(
                "Estudar C#",
                "Praticar programação"
            );

            // Adiciona o primeiro hábito à lista.
            habitos.Add(habito1);

            // Cria o segundo hábito.
            Habito habito2 = new Habito(
                "Correr",
                "Treinar durante 30 minutos"
            );

            // Adiciona o segundo hábito à lista.
            habitos.Add(habito2);

            // Mostra quantos hábitos estão cadastrados.
            Console.WriteLine("Total de hábitos: " + habitos.Count);

            // Percorre a lista e mostra o nome de cada hábito.
            foreach (Habito habito in habitos)
            {
                Console.WriteLine(habito.Nome);
            }

            Console.ReadKey();
        }
    }
}
