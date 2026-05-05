namespace Formas;

public class Circulo : Figuras
{
    private float radioCirculo { get; set; }


    public Circulo(float radioCirculo)
    {
        this.radioCirculo = radioCirculo;
    }

    public override double CalcularArea()
    {
        return radioCirculo * radioCirculo * Single.Pi;
    }


    public override double CalcularPerimetro()
    {
        return radioCirculo * 2 * Single.Pi; 
    }
}