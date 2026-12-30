using System.Text.Json.Serialization;

namespace NefosDesk.Core;

public sealed class ProdukDto
{
    [JsonPropertyName("kodeProduk")] public string KodeProduk { get; set; } = "";
    [JsonPropertyName("SKU")] public string? Sku { get; set; }
    [JsonPropertyName("namaProduk")] public string NamaProduk { get; set; } = "";
    [JsonPropertyName("harga")] public decimal Harga { get; set; }
    [JsonPropertyName("kodeKategori")] public string KodeKategori { get; set; } = "";
    [JsonPropertyName("namaKategori")] public string? NamaKategori { get; set; }
    [JsonPropertyName("gambar")] public string Gambar { get; set; } = "";
    [JsonPropertyName("kodeGrupAddOn")] public string? KodeGrupAddOn { get; set; }
    [JsonPropertyName("asAddOn")] public string? AsAddOn { get; set; }
}