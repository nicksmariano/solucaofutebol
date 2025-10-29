namespace JogoDeFutebol
{
    public class Tecnico
    {
        public string Nome { get; set; }

        public Tecnico(string nome)
        {
            Nome = nome;
        }

        public string Orientar()
        {
            return $"{Nome} está passando instruções ao time.";
        }
    }
}
