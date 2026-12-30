using System.Windows;
using NefosDesk.Core;

namespace NefosDesk.App;

public partial class LoginWindow : Window
{
    private readonly SupabaseRpcClient _rpc;
    private LoginRpcResponse? _pendingLogin;

    public UserSession? Session { get; private set; }

    public LoginWindow(SupabaseRpcClient rpc)
    {
        InitializeComponent();
        _rpc = rpc;
    }

    private async void BtnMasuk_Click(object sender, RoutedEventArgs e)
    {
        TxtStatus.Text = "";

        if (_pendingLogin is not null && CmbCabang.Visibility == Visibility.Visible)
        {
            if (CmbCabang.SelectedItem is not CabangDto cabangDipilih)
            {
                TxtStatus.Text = "Silakan pilih cabang terlebih dahulu.";
                return;
            }

            SelesaikanLogin(_pendingLogin, cabangDipilih);
            return;
        }

        var email = TxtEmail.Text.Trim();
        var password = TxtPassword.Password;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
        {
            TxtStatus.Text = "Email dan password wajib diisi.";
            return;
        }

        BtnMasuk.IsEnabled = false;
        try
        {
            var res = await _rpc.CallAsync<LoginRpcResponse>("login_akun", new
            {
                p_email = email
            });

            if (res is null)
            {
                TxtStatus.Text = "Respons login kosong.";
                return;
            }

            if (res.Status != "success")
            {
                TxtStatus.Text = res.Message ?? "Login gagal.";
                return;
            }

            if (!VerifikasiPassword(password, res.PasswordHash))
            {
                TxtStatus.Text = "Password salah.";
                return;
            }

            var cabangs = res.CabangDiizinkan ?? [];
            if (cabangs.Count == 0)
            {
                TxtStatus.Text = "Akun belum memiliki cabang yang diizinkan.";
                return;
            }

            if (cabangs.Count == 1)
            {
                SelesaikanLogin(res, cabangs[0]);
                return;
            }

            _pendingLogin = res;
            CmbCabang.ItemsSource = cabangs;
            CmbCabang.SelectedIndex = 0;
            LblCabang.Visibility = Visibility.Visible;
            CmbCabang.Visibility = Visibility.Visible;
            BtnMasuk.Content = "Lanjutkan ke Aplikasi";
        }
        catch (Exception ex)
        {
            TxtStatus.Text = ex.Message;
        }
        finally
        {
            BtnMasuk.IsEnabled = true;
        }
    }

    private static bool VerifikasiPassword(string input, string storedHash)
    {
        if (string.IsNullOrEmpty(storedHash))
            return false;

        if (storedHash.StartsWith("$2a$") || storedHash.StartsWith("$2b$") || storedHash.StartsWith("$2y$"))
            return BCrypt.Net.BCrypt.Verify(input, storedHash);

        return input == storedHash;
    }

    private void SelesaikanLogin(LoginRpcResponse res, CabangDto cabang)
    {
        Session = new UserSession
        {
            KodePengguna = res.KodePengguna,
            KodePerusahaan = res.KodePerusahaan,
            NamaPerusahaan = res.NamaPerusahaan,
            NamaLengkap = res.NamaLengkap,
            Jabatan = res.Jabatan,
            CabangAktif = cabang,
            DaftarCabang = res.CabangDiizinkan ?? [cabang]
        };

        DialogResult = true;
        Close();
    }
}