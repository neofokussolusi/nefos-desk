using System.Windows;
using NefosDesk.Core;

namespace NefosDesk.App;

public partial class MainWindow : Window
{
    private readonly SupabaseRpcClient? _rpc;
    private readonly UserSession? _session;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded_WithoutSession;
    }

    public MainWindow(SupabaseRpcClient rpc, UserSession session)
    {
        InitializeComponent();
        _rpc = rpc;
        _session = session;

        var namaCabang = _session.CabangAktif?.Nama ?? "-";
        Title = $"Nefos Desk - {_session.NamaPerusahaan} [{_session.KodePerusahaan}] ({namaCabang}) - {_session.NamaLengkap}";

        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded_WithoutSession(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "MainWindow dibuka tanpa sesi login.",
            "Nefos Desk",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await MuatProdukAsync("");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.ToString(),
                "Gagal Memuat Window",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async void BtnCari_Click(object sender, RoutedEventArgs e)
        => await MuatProdukAsync(TxtCari.Text.Trim());

    private async Task MuatProdukAsync(string kataCari)
    {
        if (_rpc is null || _session is null)
            return;

        try
        {
            var data = await _rpc.CallAsync<List<ProdukDto>>("get_produk", new
            {
                p_kode_perusahaan = _session.KodePerusahaan,
                p_kata_cari = kataCari
            }) ?? [];

            GridProduk.ItemsSource = data;
            Title = $"Nefos Desk - {_session.KodePerusahaan} ({data.Count} produk)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.ToString(),
                "Error RPC get_produk",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}