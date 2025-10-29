using System;
using JogoDeFutebol;

namespace JogoDeFutebol
{
    class Program
    {
        static void Main(string[] args)
        {
            Bola bola = new Bola();

            
            Time santos = new Time("Santos");
            santos.AdicionarJogador(new Goleiro("Brazao"));
            santos.AdicionarJogador(new Atacante("Neymar"));
            santos.Tecnico = new Tecnico("Juan Pablo");

            Time corinthians = new Time("Corinthians");
            corinthians.AdicionarJogador(new Goleiro("Hugo Souza"));
            corinthians.AdicionarJogador(new Atacante("Yuri Alberto"));
            corinthians.Tecnico = new Tecnico("Dorival Junior");

           
            Juiz juiz = new Juiz("Enrico Luiz");

            Console.WriteLine("Início do jogo entre Santos e Corinthians!\n");

            juiz.IniciarPartida();

            Atacante atacanteSantos = (Atacante)santos.Jogadores[1];
            Goleiro goleiroCorinthians = (Goleiro)corinthians.Jogadores[0];
            atacanteSantos.Chutar(bola);
            goleiroCorinthians.Defender(bola);

            atacanteSantos.Chutar(bola);
            juiz.MarcarGol(santos);

            Atacante atacanteCorinthians = (Atacante)corinthians.Jogadores[1];
            Goleiro goleiroSantos = (Goleiro)santos.Jogadores[0];
            atacanteCorinthians.Chutar(bola);
            goleiroSantos.Defender(bola);

            juiz.FinalizarPartida(santos, corinthians);
        }
    }
}
