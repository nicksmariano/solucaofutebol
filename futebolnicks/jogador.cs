namespace JogoDeFutebol
{
    public abstract class Jogador
    {
        public string Nome { get; set; }

        protected Jogador(string nome)
        {
            Nome = nome;
        }

        public abstract string Acao();
    }
}

