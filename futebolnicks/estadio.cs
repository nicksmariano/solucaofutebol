namespace JogoDeFutebol
{
    public class Estadio
    {
        public string Nome { get; set; }
        private Placar placar; 

        public Estadio(string nome)
        {
            Nome = nome;
            placar = new Placar(); 
        }

        public void GolTimeA() => placar.MarcarGolTimeA();
        public void GolTimeB() => placar.MarcarGolTimeB();
        public string MostrarPlacar() => placar.MostrarPlacar();
    }
}