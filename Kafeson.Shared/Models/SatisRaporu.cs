using System.Text.Json.Serialization;

namespace Kafeson.Shared.Models;

public class SatisRaporu
{
    [JsonPropertyName("id")] public long Id { get; set; }
    [JsonPropertyName("masa_no")] public int MasaNo { get; set; }
    [JsonPropertyName("tutar")] public double Tutar { get; set; }
    [JsonPropertyName("odeme_turu")] public string OdemeTuru { get; set; } = string.Empty;
    [JsonPropertyName("urun_detaylari")] public string UrunDetaylari { get; set; } = string.Empty;
    [JsonPropertyName("tarih")] public DateTime Tarih { get; set; } = DateTime.Now;

    private string? _personelAdi;
    [JsonPropertyName("personel_adi")]
    public string? PersonelAdi
    {
        get => string.IsNullOrWhiteSpace(_personelAdi) ? "Admin" : _personelAdi;
        set => _personelAdi = value;
    }
}