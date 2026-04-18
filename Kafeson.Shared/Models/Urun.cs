#nullable disable
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Kafeson.Shared.Models;

public class Urun : INotifyPropertyChanged
{
    [JsonPropertyName("id")] public long Id { get; set; }
    [JsonPropertyName("ad")] public string Ad { get; set; } = string.Empty;
    [JsonPropertyName("fiyat")] public double Fiyat { get; set; }
    [JsonPropertyName("kategori")] public string Kategori { get; set; } = string.Empty;
    [JsonPropertyName("resim")] public string Resim { get; set; } = string.Empty;
    [JsonPropertyName("masa_no")] public int? MasaNo { get; set; }

    private int _miktar;
    [JsonPropertyName("miktar")]
    public int Miktar
    {
        get => _miktar;
        set
        {
            if (_miktar != value)
            {
                _miktar = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ToplamFiyat));
            }
        }
    }

    [JsonIgnore]
    public double ToplamFiyat => Miktar * Fiyat;

    private int _odenecekAdet;
    [JsonIgnore]
    public int OdenecekAdet
    {
        get => _odenecekAdet;
        set
        {
            if (_odenecekAdet != value)
            {
                _odenecekAdet = value;
                OnPropertyChanged();
            }
        }
    }

    private bool _isSecili;
    [JsonIgnore]
    public bool IsSecili
    {
        get => _isSecili;
        set
        {
            if (_isSecili != value)
            {
                _isSecili = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}