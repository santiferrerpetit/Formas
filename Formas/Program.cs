namespace Formas;
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Figuras> formas = new List<Figuras>();
            formas.Add(new Rectangulo(7, 3));
            formas.Add(new Cuadrado(4));
            formas.Add(new Circulo(5));
            formas.Add(new Triangulo(6, 8));

            foreach (Figuras forma in formas)
            {
                forma.MostrarInformacion();
            }
        }
    }
