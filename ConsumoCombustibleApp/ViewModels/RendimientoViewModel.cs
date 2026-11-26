using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ConsumoCombustibleApp.Models;

namespace ConsumoCombustibleApp.ViewModels;

public class RendimientoViewModel : INotifyPropertyChanged
{
    private readonly RendimientoModel _model = new();

    private string _kilometrosTexto = string.Empty;
    private string _litrosTexto = string.Empty;
    private string _rendimientoTexto = "-- km/L";
    private string _nivelTexto = "--";
    private string _mensajeError = string.Empty;

    public string KilometrosTexto
    {
        get => _kilometrosTexto;
        set { _kilometrosTexto = value; OnPropertyChanged(); }
    }

    public string LitrosTexto
    {
        get => _litrosTexto;
        set { _litrosTexto = value; OnPropertyChanged(); }
    }

    public string RendimientoTexto
    {
        get => _rendimientoTexto;
        set { _rendimientoTexto = value; OnPropertyChanged(); }
    }

    public string NivelTexto
    {
        get => _nivelTexto;
        set { _nivelTexto = value; OnPropertyChanged(); }
    }

    public string MensajeError
    {
        get => _mensajeError;
        set
        {
            _mensajeError = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TieneError));
        }
    }

    public bool TieneError => !string.IsNullOrWhiteSpace(MensajeError);

    public ICommand CalcularRendimientoCommand { get; }

    public RendimientoViewModel()
    {
        CalcularRendimientoCommand = new Command(EjecutarCalculo);
    }

    private void EjecutarCalculo()
    {
        if (!TryParseMayorQueCero(KilometrosTexto, "Kilómetros recorridos", out double km, out string errorKm))
        {
            MostrarError(errorKm);
            return;
        }

        if (!TryParseMayorQueCero(LitrosTexto, "Litros consumidos", out double litros, out string errorLitros))
        {
            MostrarError(errorLitros);
            return;
        }

        if (litros <= 0.0)
        {
            MostrarError("Los litros consumidos deben ser mayores que cero para evitar dividir entre cero.");
            return;
        }

        _model.Kilometros = km;
        _model.Litros = litros;

        double rendimientoExacto = _model.CalcularRendimiento();
        string nivel = _model.DeterminarNivel(rendimientoExacto);

        MensajeError = string.Empty;
        RendimientoTexto = $"{rendimientoExacto.ToString("0.00", CultureInfo.InvariantCulture)} km/L";
        NivelTexto = nivel;
    }

    private static bool TryParseMayorQueCero(string texto, string nombreCampo, out double valor, out string mensajeError)
    {
        valor = 0;
        mensajeError = string.Empty;

        if (string.IsNullOrWhiteSpace(texto))
        {
            mensajeError = $"{nombreCampo} no puede estar vacío.";
            return false;
        }

        string normalizado = texto.Trim().Replace(',', '.');
        if (!double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out double numero) ||
            double.IsNaN(numero) || double.IsInfinity(numero))
        {
            mensajeError = $"{nombreCampo} debe ser un número válido.";
            return false;
        }

        if (numero <= 0.0)
        {
            mensajeError = $"{nombreCampo} debe ser mayor que cero.";
            return false;
        }

        valor = numero;
        return true;
    }

    private void MostrarError(string mensaje)
    {
        MensajeError = mensaje;
        RendimientoTexto = "-- km/L";
        NivelTexto = "--";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
