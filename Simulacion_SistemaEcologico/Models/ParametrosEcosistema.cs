namespace Simulacion_SistemaEcologico.Models;

public class ParametrosEcosistema
{
    public int ZorrosIniciales { get; set; } = 10;
    public int ConejosIniciales { get; set; } = 50;
    public int ZanahoriasIniciales { get; set; } = 200;
    public double ConejosPorZorroPorDia { get; set; } = 0.5;
    public double ZanahoriasPorConejoPorDia { get; set; } = 2.0;
    public double TasaCrecimientoZanahorias { get; set; } = 15;
    public double TasaMuerteZorros { get; set; } = 0.05;
    public double TasaMuerteConejos { get; set; } = 0.03;
    public double TasaNacimientoConejos { get; set; } = 0.1;
    public int MaxZanahorias { get; set; } = 500;
}