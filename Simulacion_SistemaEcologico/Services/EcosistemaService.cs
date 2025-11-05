using Simulacion_SistemaEcologico.Models;

namespace Simulacion_SistemaEcologico.Services;

public class EcosistemaService
{
    private readonly ParametrosEcosistema _parametros;
    private EstadoEcosistema _estado;

    public EcosistemaService()
    {
        _parametros = new ParametrosEcosistema();
        _estado = new EstadoEcosistema(_parametros);
    }

    public ParametrosEcosistema ObtenerParametros() => _parametros;
    public EstadoEcosistema ObtenerEstado() => _estado;

    public void ActualizarParametros(ParametrosEcosistema nuevos)
    {
        _parametros.ZorrosIniciales = nuevos.ZorrosIniciales;
        _parametros.ConejosIniciales = nuevos.ConejosIniciales;
        _parametros.ZanahoriasIniciales = nuevos.ZanahoriasIniciales;
        _parametros.ConejosPorZorroPorDia = nuevos.ConejosPorZorroPorDia;
        _parametros.ZanahoriasPorConejoPorDia = nuevos.ZanahoriasPorConejoPorDia;
        _parametros.TasaCrecimientoZanahorias = nuevos.TasaCrecimientoZanahorias;
        _parametros.TasaMuerteZorros = nuevos.TasaMuerteZorros;
        _parametros.TasaMuerteConejos = nuevos.TasaMuerteConejos;
        _parametros.TasaNacimientoConejos = nuevos.TasaNacimientoConejos;
        _parametros.MaxZanahorias = nuevos.MaxZanahorias;
    }

    public void SimularDia()
    {
        // Guardar en historial
        _estado.Historial.Dias.Add(_estado.Dia);
        _estado.Historial.Zorros.Add(_estado.Zorros);
        _estado.Historial.Conejos.Add(_estado.Conejos);
        _estado.Historial.Zanahorias.Add(_estado.Zanahorias);

        // Calcular cambios
        double conejosComidos = Math.Min(_estado.Conejos, _estado.Zorros * _parametros.ConejosPorZorroPorDia);
        double zanahoriasComidas = Math.Min(_estado.Zanahorias, _estado.Conejos * _parametros.ZanahoriasPorConejoPorDia);

        // Actualizar poblaciones
        double supervivenciaZorros = Math.Max(0, conejosComidos - _estado.Zorros * _parametros.TasaMuerteZorros);
        _estado.Zorros = Math.Max(0, _estado.Zorros - _estado.Zorros * _parametros.TasaMuerteZorros + supervivenciaZorros * 0.1);

        _estado.Conejos = Math.Max(0, _estado.Conejos - conejosComidos +
            _estado.Conejos * _parametros.TasaNacimientoConejos -
            _estado.Conejos * _parametros.TasaMuerteConejos);

        _estado.Zanahorias = Math.Max(0, _estado.Zanahorias - zanahoriasComidas +
            _estado.Zanahorias * (_parametros.TasaCrecimientoZanahorias / 100));
        _estado.Zanahorias = Math.Min(_estado.Zanahorias, _parametros.MaxZanahorias);

        _estado.Dia++;

        ActualizarAlertas();
        ActualizarAnalisis();
    }

    private void ActualizarAlertas()
    {
        _estado.Alertas.Clear();

        if (_estado.Zorros <= 0)
            _estado.Alertas.Add("LOS ZORROS SE HAN EXTINGUIDO!");
        if (_estado.Conejos <= 0)
            _estado.Alertas.Add("LOS CONEJOS SE HAN EXTINGUIDO!");
        if (_estado.Zanahorias <= 0)
            _estado.Alertas.Add("NO QUEDAN ZANAHORIAS!");

        if (_estado.Historial.Dias.Count > 10)
        {
            var zorrosRecientes = _estado.Historial.Zorros.TakeLast(5);
            if (zorrosRecientes.All(z => z == 0))
                _estado.Alertas.Add("Los zorros llevan varios días extintos");

            var conejosRecientes = _estado.Historial.Conejos.TakeLast(5);
            if (conejosRecientes.All(c => c == 0))
                _estado.Alertas.Add("Los conejos llevan varios días extintos");
        }
    }

    private void ActualizarAnalisis()
    {
        _estado.Analisis.Clear();

        if (_estado.Historial.Dias.Count > 1)
        {
            string tendenciaZorros = _estado.Historial.Zorros[^1] > _estado.Historial.Zorros[^2] ? "↗ Aumentando" : "↘ Disminuyendo";
            string tendenciaConejos = _estado.Historial.Conejos[^1] > _estado.Historial.Conejos[^2] ? "↗ Aumentando" : "↘ Disminuyendo";
            string tendenciaZanahorias = _estado.Historial.Zanahorias[^1] > _estado.Historial.Zanahorias[^2] ? "↗ Aumentando" : "↘ Disminuyendo";

            _estado.Analisis.Add($"Tendencias: Zorros {tendenciaZorros} | Conejos {tendenciaConejos} | Zanahorias {tendenciaZanahorias}");
        }

        if (_estado.Zorros < 2)
            _estado.Analisis.Add("Población de zorros muy baja - riesgo de extinción");
        if (_estado.Conejos < 5)
            _estado.Analisis.Add("Población de conejos muy baja - los zorros podrían morir de hambre");
        if (_estado.Zanahorias < 50)
            _estado.Analisis.Add("Zanahorias insuficientes - los conejos podrían morir de hambre");

        if (_estado.Zorros > 100)
            _estado.Analisis.Add("Demasiados zorros - podrían agotar los conejos");
        if (_estado.Conejos > 200)
            _estado.Analisis.Add("Demasiados conejos - podrían agotar las zanahorias");

        if (!_estado.Analisis.Any())
            _estado.Analisis.Add("El ecosistema está en equilibrio. Todas las poblaciones son saludables.");
    }

    public void AlternarSimulacion() => _estado.EnEjecucion = !_estado.EnEjecucion;

    public void ReiniciarSimulacion()
    {
        _estado.EnEjecucion = false;
        _estado.Reiniciar(_parametros);
    }

    public void CambiarTipoGrafico(string tipo) => _estado.TipoGrafico = tipo;
}