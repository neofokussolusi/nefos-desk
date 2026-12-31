using System.Text.Json.Serialization;

namespace NefosDesk.Core;

public sealed class CabangDto
{
    [JsonPropertyName("kode")] public string Kode { get; set; } = "";
    [JsonPropertyName("nama")] public string Nama { get; set; } = "";
    [JsonPropertyName("alamatCabang")] public string AlamatCabang { get; set; } = "";
    [JsonPropertyName("pesanAkhirCetakan")] public string PesanAkhirCetakan { get; set; } = "";
    [JsonPropertyName("isStokMinus")] public bool IsStokMinus { get; set; }
    [JsonPropertyName("isTampilProdukAddOn")] public bool IsTampilProdukAddOn { get; set; }
    [JsonPropertyName("pajak")] public decimal Pajak { get; set; }
}

public sealed class LoginRpcResponse
{
    [JsonPropertyName("status")] public string Status { get; set; } = "";
    [JsonPropertyName("message")] public string? Message { get; set; }
    [JsonPropertyName("tgl_jatuh_tempo")] public string? TanggalJatuhTempo { get; set; }
    [JsonPropertyName("kodePengguna")] public string KodePengguna { get; set; } = "";
    [JsonPropertyName("kodePerusahaan")] public string KodePerusahaan { get; set; } = "";
    [JsonPropertyName("namaPerusahaan")] public string NamaPerusahaan { get; set; } = "";
    [JsonPropertyName("namaLengkap")] public string NamaLengkap { get; set; } = "";
    [JsonPropertyName("jabatan")] public string Jabatan { get; set; } = "";
    [JsonPropertyName("password_hash")] public string PasswordHash { get; set; } = "";
    [JsonPropertyName("cabang_diizinkan")] public List<CabangDto>? CabangDiizinkan { get; set; }
}

public sealed class RegisterRpcResponse
{
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("message")] public string? Message { get; set; }
    [JsonPropertyName("kodePerusahaan")] public string? KodePerusahaan { get; set; }
    [JsonPropertyName("kodePengguna")] public string? KodePengguna { get; set; }
}

public sealed class UserSession
{
    public required string KodePengguna { get; init; }
    public required string KodePerusahaan { get; init; }
    public required string NamaPerusahaan { get; init; }
    public required string NamaLengkap { get; init; }
    public required string Jabatan { get; init; }
    public required CabangDto CabangAktif { get; init; }
    public required IReadOnlyList<CabangDto> DaftarCabang { get; init; }
}