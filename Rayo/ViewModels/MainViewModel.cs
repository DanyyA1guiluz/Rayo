using System;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Rayo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private const double Duracion = 10.0;
    private readonly DispatcherTimer _reloj;
    private enum Modo { Cuenta, Juego }
    private Modo _modo = Modo.Cuenta;
    private double _acumulado;

    // --- Control de Pantallas (0: Inicio, 1: Cuenta, 2: Jugando, 3: Resultado) ---
    [ObservableProperty] private int _fase;
    public bool EsInicio => Fase == 0;
    public bool EsCuenta => Fase == 1;
    public bool EsJugando => Fase == 2;
    public bool EsFin => Fase == 3;

    // --- Datos del Juego ---
    [ObservableProperty] private int _toques;
    [ObservableProperty] private double _tiempoRestante = Duracion;
    [ObservableProperty] private int _cuenta = 3;
    [ObservableProperty] private int _mejor;
    [ObservableProperty] private bool _nuevoRecord;
    [ObservableProperty] private string _rango = "";
    [ObservableProperty] private string _rangoEmoji = "";

    // --- Colores Dinámicos ---
    [ObservableProperty] private IBrush _colorObjetivo = Brushes.DodgerBlue;
    [ObservableProperty] private IBrush _colorTiempo = Brushes.LimeGreen;

    public MainViewModel()
    {
        _reloj = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _reloj.Tick += Latido;
        ActualizarColor();
    }

    partial void OnFaseChanged(int value)
    {
        OnPropertyChanged(nameof(EsInicio));
        OnPropertyChanged(nameof(EsCuenta));
        OnPropertyChanged(nameof(EsJugando));
        OnPropertyChanged(nameof(EsFin));
    }

    // --- Acciones de la Interfaz ---
    public void Empezar()
    {
        Cuenta = 3;
        _acumulado = 0;
        _modo = Modo.Cuenta;
        Fase = 1;
        _reloj.Start();
    }

    public void Tocar()
    {
        if (Fase != 2) return;
        Toques++;
        ActualizarColor();
    }

    public void OtraVez() => Empezar();

    private void Latido(object? sender, EventArgs e)
    {
        if (_modo == Modo.Cuenta)
        {
            _acumulado += 0.05;
            if (_acumulado >= 0.8)
            {
                _acumulado = 0;
                Cuenta--;
                if (Cuenta <= 0) IniciarJuego();
            }
        }
        else
        {
            TiempoRestante -= 0.05;
            ColorTiempo = TiempoRestante > 5 ? Brushes.LimeGreen
                        : TiempoRestante > 2 ? Brushes.Gold
                        : Brushes.OrangeRed;

            if (TiempoRestante <= 0)
            {
                TiempoRestante = 0;
                Terminar();
            }
        }
    }

    private void IniciarJuego()
    {
        Toques = 0;
        TiempoRestante = Duracion;
        ColorTiempo = Brushes.LimeGreen;
        ActualizarColor();
        _modo = Modo.Juego;
        Fase = 2;
    }

    private void Terminar()
    {
        _reloj.Stop();
        NuevoRecord = Toques > Mejor;
        if (Toques > Mejor) Mejor = Toques;

        (RangoEmoji, Rango) =
              Toques >= 66 ? ("🔥", "¡SOBREHUMANO!")
            : Toques >= 51 ? ("🌩", "¡Relámpago!")
            : Toques >= 36 ? ("⚡", "¡Muy rápido!")
            : Toques >= 21 ? ("👍", "¡Vas bien!")
            : ("🐢", "A calentar motores");
        Fase = 3;
    }

    private void ActualizarColor()
    {
        var c = new HsvColor(1.0, (Toques * 8) % 360, 0.85, 1.0).ToRgb();
        ColorObjetivo = new SolidColorBrush(c);
    }
}