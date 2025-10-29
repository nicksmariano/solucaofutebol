using System.Collections.Generic;

namespace JogoDeFutebol
{
    public class Time
    {
        public string Nome { get; set; }
        public List<Jogador> Jogadores { get; set; }

       
        public Tecnico? Tecnico { get; set; }

        public Time(string nome)
        {
            Nome = nome;
            Jogadores = new List<Jogador>();
        }

        public void AdicionarJogador(Jogador jogador)
        {
            Jogadores.Add(jogador);
        }
    }
}
