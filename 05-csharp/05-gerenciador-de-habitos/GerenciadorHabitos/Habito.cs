namespace GerenciadorDeHabitos
{
    // A classe Habito representa um único hábito cadastrado.
    public class Habito
    {
        // Guarda o nome do hábito.
        public string Nome { get; set; }

        // Guarda uma descrição opcional do hábito.
        public string Descricao { get; set; }

        // Indica se o hábito foi concluído.
        // false = não concluído; true = concluído.
        public bool Concluido { get; set; }

        // Construtor: define os valores iniciais de um hábito.
        public Habito(string nome, string descricao)
        {
            Nome = nome;
            Descricao = descricao;
            Concluido = false;
        }
    }
}
