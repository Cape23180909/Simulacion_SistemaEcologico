namespace Simulacion_SistemaEcologico.Models;

public class EstadoEcosistema
{
    public int Dia { get; set; } = 0;
    public double Zorros { get; set; }
    public double Conejos { get; set; }
    public double Zanahorias { get; set; }

    public HistorialEcosistema Historial { get; set; } = new HistorialEcosistema();
    public bool EnEjecucion { get; set; } = false;
    public int VelocidadAnimacion { get; set; } = 200;
    public string TipoGrafico { get; set; } = "linea"; // linea, barras, pastel

    public List<string> Alertas { get; set; } = new List<string>();
    public List<string> Analisis { get; set; } = new List<string>();

    public EstadoEcosistema(ParametrosEcosistema parametros)
    {
        Zorros = parametros.ZorrosIniciales;
        Conejos = parametros.ConejosIniciales;
        Zanahorias = parametros.ZanahoriasIniciales;
    }

    public void Reiniciar(ParametrosEcosistema parametros)
    {
        Dia = 0;
        Zorros = parametros.ZorrosIniciales;
        Conejos = parametros.ConejosIniciales;
        Zanahorias = parametros.ZanahoriasIniciales;
        Historial = new HistorialEcosistema();
        Alertas.Clear();
        Analisis.Clear();
    }
}