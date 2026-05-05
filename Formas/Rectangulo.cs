namespace Formas
{
    public class Rectangulo : Cuadrado
    {
        private float baseRectangulo { get; set; }
        private float alturaRectangulo { get; set; }

        public Rectangulo(float baseRectangulo, float alturaRectangulo) : base(baseRectangulo)
        {
            this.baseRectangulo = baseRectangulo;
            this.alturaRectangulo = alturaRectangulo;
        }
        public override double CalcularArea()
        {
            return baseRectangulo * alturaRectangulo;
        }

        public override double CalcularPerimetro()
        {
            return 2 * (baseRectangulo + alturaRectangulo);
        }
    }
}
