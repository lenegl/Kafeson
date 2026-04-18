using System.Text.Json.Serialization;

namespace Kafeson.Shared.Models;

public class MutfakSiparisi
{
    [JsonPropertyName("id")] public long Id { get; set; }
    [JsonPropertyName("masa_no")] public int MasaNo { get; set; }
    [JsonPropertyName("urun_ad")] public string UrunAd { get; set; } = string.Empty;
    [JsonPropertyName("miktar")] public int Miktar { get; set; }

    // Hata veren özellik buydu, şimdi ekliyoruz:
    [JsonPropertyName("siparis_zamani")] public DateTime SiparisZamani { get; set; }

    [JsonPropertyName("durum")] public string Durum { get; set; } = "Bekliyor";

    // Ekranda sadece saati (Örn: 14:30) göstermek için yardımcı:
    [JsonIgnore]
    public string SaatMetni => SiparisZamani.ToString("HH:mm");
}