namespace Formas
{
    public class Figuras
    {
        private string _nombre = "";
        public Figuras() { }
        public virtual double CalcularArea() { return 0; }

        public virtual double CalcularPerimetro() { return 0; }

        public void MostrarInformacion() 
        {
            Console.WriteLine($"{_nombre}: Área = {CalcularArea()}, Perímetro = {CalcularPerimetro()}");
        }
    }
}