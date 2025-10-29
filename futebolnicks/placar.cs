namespace JogoDeFutebol
{
    public class Placar
    {
        public int GolsTimeA { get; private set; }
        public int GolsTimeB { get; private set; }

        public void MarcarGolTimeA() => GolsTimeA++;
        public void MarcarGolTimeB() => GolsTimeB++;

        public string MostrarPlacar()
        {
            return $"Placar: Santos {GolsTimeA} x {GolsTimeB} Corinthians";
        }
    }
}