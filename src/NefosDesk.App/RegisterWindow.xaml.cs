using System.Net.Mail;
using System.Windows;
using System.Windows.Media;
using NefosDesk.Core;

namespace NefosDesk.App;

public partial class RegisterWindow : Window
{
    private readonly SupabaseRpcClient _rpc;
    private bool _isPasswordVisible;

    public string? RegisteredEmail { get; private set; }

    public RegisterWindow(SupabaseRpcClient rpc)
    {
        InitializeComponent();
        _rpc = rpc;
    }

    private async void BtnDaftar_Click(object sender, RoutedEventArgs e)
    {
        SetStatus("", isError: true);

        var namaLengkap = TxtNamaLengkap.Text.Trim();
        var namaUsaha = TxtNamaUsaha.Text.Trim();
        var email = TxtEmail.Text.Trim();
        var password = GetEnteredPassword();
        var konfirmasi = TxtKonfirmasiPassword.Password;

        AppLogger.Info("Register", $"Mulai registrasi email='{email}', usaha='{namaUsaha}'.");

        if (string.IsNullOrWhiteSpace(namaLengkap) ||
            string.IsNullOrWhiteSpace(namaUsaha) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrEmpty(password))
        {
            AppLogger.Error("Register", "Validasi gagal: ada field wajib yang kosong.");
            SetStatus("Nama lengkap, nama usaha, email, dan password wajib diisi.", isError: true);
            return;
        }

        if (!IsValidEmail(email))
        {
            AppLogger.Error("Register", $"Validasi gagal: format email tidak valid ('{email}').");
            SetStatus("Format email tidak valid.", isError: true);
            return;
        }

        if (password.Length < 5)
        {
            AppLogger.Error("Register", "Validasi gagal: password kurang dari 5 karakter.");
            SetStatus("Password minimal 5 karakter.", isError: true);
            return;
        }

        if (password != konfirmasi)
        {
            AppLogger.Error("Register", "Validasi gagal: konfirmasi password tidak sama.");
            SetStatus("Konfirmasi password tidak sama.", isError: true);
            return;
        }

        SetLoadingState(true);
        try
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
            AppLogger.Info("Register", "BCrypt hash berhasil dibuat. Memanggil RPC register_akun...");

            var res = await _rpc.CallAsync<RegisterRpcResponse>("register_akun", new
            {
                p_nama_lengkap = namaLengkap,
                p_email = email,
                p_password_hash = passwordHash,
                p_nama_usaha = namaUsaha
            });

            if (res is null)
            {
                AppLogger.Error("Register", "RPC register_akun mengembalikan null / respons kosong.");
                SetStatus($"Respons registrasi kosong. Cek log: {AppLogger.CurrentLogFile}", isError: true);
                return;
            }

            if (!string.Equals(res.Status, "success", StringComparison.OrdinalIgnoreCase))
            {
                AppLogger.Error(
                    "Register",
                    $"RPC gagal. status='{res.Status}', message='{res.Message}', kodePerusahaan='{res.KodePerusahaan}', kodePengguna='{res.KodePengguna}'.");
                SetStatus($"{res.Message ?? "Registrasi gagal."} (Log: {AppLogger.CurrentLogFile})", isError: true);
                return;
            }

            AppLogger.Info(
                "Register",
                $"Registrasi sukses. kodePerusahaan='{res.KodePerusahaan}', kodePengguna='{res.KodePengguna}'.");

            RegisteredEmail = email;
            MessageBox.Show(
                $"Registrasi berhasil!\n\nPerusahaan: {namaUsaha}\nKode Perusahaan: {res.KodePerusahaan}\nKode Pengguna: {res.KodePengguna}\n\nSilakan masuk menggunakan akun OWNER Anda.",
                "Nefos Desk",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            AppLogger.Error("Register", "Exception saat memanggil register_akun.", ex);
            SetStatus($"Gagal mendaftar: {ex.Message}\nLog: {AppLogger.CurrentLogFile}", isError: true);
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    private void BtnTogglePassword_Click(object sender, RoutedEventArgs e)
    {
        _isPasswordVisible = !_isPasswordVisible;

        if (_isPasswordVisible)
        {
            TxtPasswordVisible.Text = TxtPassword.Password;
            TxtPassword.Visibility = Visibility.Collapsed;
            TxtPasswordVisible.Visibility = Visibility.Visible;

            IconEyeOpen.Visibility = Visibility.Collapsed;
            IconEyeClosed.Visibility = Visibility.Visible;
            BtnTogglePassword.ToolTip = "Sembunyikan password";

            TxtPasswordVisible.Focus();
            TxtPasswordVisible.CaretIndex = TxtPasswordVisible.Text.Length;
        }
        else
        {
            TxtPassword.Password = TxtPasswordVisible.Text;
            TxtPasswordVisible.Visibility = Visibility.Collapsed;
            TxtPassword.Visibility = Visibility.Visible;

            IconEyeOpen.Visibility = Visibility.Visible;
            IconEyeClosed.Visibility = Visibility.Collapsed;
            BtnTogglePassword.ToolTip = "Tampilkan password";

            TxtPassword.Focus();
        }
    }

    private void BtnKembaliLogin_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private string GetEnteredPassword()
        => _isPasswordVisible ? TxtPasswordVisible.Text : TxtPassword.Password;

    private void SetLoadingState(bool loading)
    {
        BtnDaftar.IsEnabled = !loading;
        BtnKembaliLogin.IsEnabled = !loading;
        TxtNamaLengkap.IsEnabled = !loading;
        TxtNamaUsaha.IsEnabled = !loading;
        TxtEmail.IsEnabled = !loading;
        TxtPassword.IsEnabled = !loading;
        TxtPasswordVisible.IsEnabled = !loading;
        TxtKonfirmasiPassword.IsEnabled = !loading;
        BtnTogglePassword.IsEnabled = !loading;
        PrgLoading.Visibility = loading ? Visibility.Visible : Visibility.Collapsed;
        BtnDaftar.Content = loading ? "Mendaftarkan..." : "Daftar Sekarang";
    }

    private void SetStatus(string message, bool isError)
    {
        TxtStatus.Text = message;
        TxtStatus.Foreground = isError
            ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"))
            : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#15803D"));
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}