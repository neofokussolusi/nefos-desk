using System.Windows;
using Microsoft.Extensions.Configuration;

namespace NefosDesk.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show(
                args.Exception.ToString(),
                "Unhandled UI Exception",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
        };

        base.OnStartup(e);

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        try
        {
            var cfg = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var rpc = new SupabaseRpcClient(
                cfg["Supabase:Url"]!,
                cfg["Supabase:AnonKey"]!);

            var loginWindow = new LoginWindow(rpc);
            var ok = loginWindow.ShowDialog();

            if (ok != true || loginWindow.Session is null)
            {
                Shutdown();
                return;
            }

            var mainWindow = new MainWindow(rpc, loginWindow.Session);
            MainWindow = mainWindow;
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.ToString(),
                "Gagal Membuka Halaman Utama",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown();
        }
    }
}