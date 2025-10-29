namespace JogoDeFutebol
{
    public class Trava
    {
        public string Material { get; set; }

        public Trava(string material)
        {
            Material = material;
        }

        public string Firmar()
        {
            return $"As travas de {Material} estão firmes no gramado!";
        }
    }
}