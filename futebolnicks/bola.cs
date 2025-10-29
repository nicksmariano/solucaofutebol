namespace JogoDeFutebol
{
    public class Bola
    {
        public string Cor { get; set; } = "Branca";
        public string Marca { get; set; } = "Nike";

        public string Rolar()
        {
            return "A bola está rolando!";
        }
    }
}
