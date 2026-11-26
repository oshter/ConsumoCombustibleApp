namespace ConsumoCombustibleApp.Models;

public class RendimientoModel
{
    public double Kilometros { get; set; }
    public double Litros { get; set; }

    public double CalcularRendimiento()
    {
        return Kilometros / Litros;
    }

    public string DeterminarNivel(double rendimiento)
    {
        if (rendimiento < 10.0)
            return "Bajo";
        if (rendimiento < 15.0)
            return "Medio";

        return "Alto";
    }
}
