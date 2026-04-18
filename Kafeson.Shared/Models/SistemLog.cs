#nullable disable
using System.Text.Json.Serialization;

namespace Kafeson.Shared.Models;

public class SistemLog
{
    [JsonPropertyName("id")] public long Id { get; set; }
    [JsonPropertyName("masa_no")] public int MasaNo { get; set; }
    [JsonPropertyName("personel_adi")] public string PersonelAdi { get; set; } = string.Empty;
    [JsonPropertyName("islem_turu")] public string IslemTuru { get; set; } = string.Empty;
    [JsonPropertyName("detay")] public string Detay { get; set; } = string.Empty;
    [JsonPropertyName("tarih")] public DateTime Tarih { get; set; } = DateTime.Now;
}