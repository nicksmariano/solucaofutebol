using System;

namespace JogoDeFutebol
{
    public class Goleiro : Jogador
    {
        public Goleiro(string nome) : base(nome) { }

        public void Defender(Bola bola)
        {
            Console.WriteLine($"{Nome} defende a bola com categoria!");
        }

        public override string Acao()
        {
            return $"{Nome} está atento no gol.";
        }
    }
}
