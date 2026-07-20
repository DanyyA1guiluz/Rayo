using Avalonia.Controls;
using Avalonia.Input;
using Rayo.ViewModels;

namespace Rayo.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();

        // Asignamos el ViewModel directamente a la vista
        DataContext = new MainViewModel();
    }

    private void OnEmpezar(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainViewModel vm) vm.Empezar();
    }

    private void OnTocar(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainViewModel vm) vm.Tocar();
    }

    private void OnOtraVez(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainViewModel vm) vm.OtraVez();
    }
}