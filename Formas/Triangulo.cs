namespace Formas;

public class Triangulo : Figuras
{
    private float baseTriangulo;
    public float BaseRectangulo
    {
        get { return baseTriangulo; }
        set { baseTriangulo = value; }
    }
    
    private float alturaTriangulo { get; set; }
    public float AlturaRectangulo
    {
        get { return alturaTriangulo; }
        set { alturaTriangulo = value; }
    }

    public Triangulo(float baseTriangulo, float alturaTriangulo)
    {
        this.baseTriangulo = baseTriangulo;
        this.alturaTriangulo = alturaTriangulo;
    }

    public override double CalcularArea()
    {
        return (baseTriangulo * alturaTriangulo) / 2 ;
    }


    public override double CalcularPerimetro()
    {
        float ladoLateral = (float)Math.Sqrt(Math.Pow(baseTriangulo / 2, 2) + Math.Pow(alturaTriangulo, 2));
        return baseTriangulo + (2 * ladoLateral);
    }
}