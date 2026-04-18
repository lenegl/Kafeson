#nullable disable
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Kafeson.Shared.Models;

public class Masa : INotifyPropertyChanged
{
    [JsonPropertyName("no")] public int No { get; set; }
    [JsonPropertyName("mekan")] public string Mekan { get; set; } = string.Empty;

    private bool _isDolu;
    [JsonPropertyName("is_dolu")]
    public bool IsDolu
    {
        get => _isDolu;
        set { _isDolu = value; OnPropertyChanged(); }
    }

    [JsonPropertyName("acilis_zamani")] public DateTime? AcilisZamani { get; set; }
    [JsonPropertyName("siparisler")] public ObservableCollection<Urun> Siparisler { get; set; } = new();

    [JsonIgnore] public ObservableCollection<Urun> Sepet { get; set; } = new();
    [JsonIgnore] public double ToplamTutar => Siparisler?.Sum(x => x.ToplamFiyat) ?? 0;
    [JsonIgnore] public double OdenmisTutar { get; set; }
    [JsonIgnore] public double KalanTutar => ToplamTutar - OdenmisTutar;

    [JsonIgnore] public List<Urun> KapanisUrunleri { get; set; } = new();
    [JsonIgnore] public double NakitBirikim { get; set; }
    [JsonIgnore] public double KartBirikim { get; set; }

    [JsonIgnore]
    public string GecenSure
    {
        get
        {
            if (!IsDolu || !AcilisZamani.HasValue || AcilisZamani.Value == DateTime.MinValue)
                return "";

            DateTime baslangicUtc = AcilisZamani.Value.ToUniversalTime();
            TimeSpan fark = DateTime.UtcNow - baslangicUtc;

            if (fark.TotalSeconds < 0) fark = TimeSpan.Zero;

            return $"{(int)fark.TotalHours:D2}:{fark.Minutes:D2}:{fark.Seconds:D2}";
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}