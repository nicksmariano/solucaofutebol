using System;

namespace JogoDeFutebol
{
    public class Juiz
    {
        public string Nome { get; set; }

        public Juiz(string nome)
        {
            Nome = nome;
        }

        public void IniciarPartida()
        {
            Console.WriteLine($"{Nome} apita e a partida começa!");
        }

        public void MarcarGol(Time time)
        {
            Console.WriteLine($"GOOOOL do {time.Nome}! A torcida vibra!");
        }

        public void FinalizarPartida(Time santos, Time corinthians)
        {
            Console.WriteLine($"\n⏱️ Fim de jogo! {santos.Nome} 1 x 0 {corinthians.Nome}");
            Console.WriteLine($"Vitória do {santos.Nome}! 🏆");
        }
    }
}

