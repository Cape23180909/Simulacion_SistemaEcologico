namespace Simulacion_SistemaEcologico.Models;

public class HistorialEcosistema
{
    public List<int> Dias { get; set; } = new List<int>();
    public List<double> Zorros { get; set; } = new List<double>();
    public List<double> Conejos { get; set; } = new List<double>();
    public List<double> Zanahorias { get; set; } = new List<double>();
}