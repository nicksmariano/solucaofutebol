using System;

namespace JogoDeFutebol
{
    public class Atacante : Jogador
    {
        public Atacante(string nome) : base(nome) { }

        public void Chutar(Bola bola)
        {
            Console.WriteLine($"{Nome} chuta a bola com força!");
        }

        public override string Acao()
        {
            return $"{Nome} está pronto para atacar!";
        }
    }
}
