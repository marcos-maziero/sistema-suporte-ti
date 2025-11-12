using System.Configuration;
using System.Data;
using System.Windows;

namespace SuporteWpfCliente;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        // Capturar TODAS as exceções não tratadas
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            var ex = args.ExceptionObject as Exception;
            MessageBox.Show(
                $"ERRO FATAL NÃO TRATADO:\n\n{ex?.Message}\n\n{ex?.StackTrace}",
                "ERRO CRÍTICO",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        };
        
        DispatcherUnhandledException += (sender, args) =>
        {
            MessageBox.Show(
                $"ERRO NO DISPATCHER:\n\n{args.Exception.Message}\n\n{args.Exception.StackTrace}",
                "ERRO CRÍTICO",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true; // Não fechar o app
        };
    }
}

