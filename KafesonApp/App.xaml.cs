// 1. ADIM: Global using satırları dosyanın en üstünde, her şeyden önce olmalıdır.
global using Kafeson.Shared.Models; // Modeller (Masa, Urun, Kullanici vb.) buradan gelir
global using KafesonApp.Data;       // VeriServisi buradan gelir

using System.Collections.ObjectModel;

namespace KafesonApp;

public partial class App : Application
{
    // Global veri koleksiyonları
    public static Kullanici AktifKullanici { get; set; }
    public static ObservableCollection<Kullanici> Kullanicilar { get; set; } = new();
    public static ObservableCollection<Masa> Masalar { get; set; } = new();
    public static ObservableCollection<Urun> Urunler { get; set; } = new();
    public static ObservableCollection<MutfakSiparisi> MutfakSiparisleri { get; set; } = new();

    public App()
    {
        InitializeComponent();
        // Buradaki MainPage = ... satırı silindi, hata veren yer burasıydı.
    }

    // 2. ADIM: .NET 9 ve modern MAUI sürümlerinde uygulama bu metodla başlatılır.
    protected override Window CreateWindow(IActivationState? activationState)
    {
        // LoginPage başlangıç sayfası olarak ayarlandı
        return new Window(new NavigationPage(new LoginPage()));
    }

    // 3. ADIM: API'den verileri çeken metodun güvenli hali
    public static async Task ApiVerileriniCek()
    {
        try
        {
            var servis = new VeriServisi();
            // KasaPaketi üzerinden tüm veriler çekilir
            var paket = await servis.KasadanHerSeyiGetir();

            if (paket != null)
            {
                // UI güncellemeleri ana thread üzerinde yapılmalıdır
                await MainThread.InvokeOnMainThreadAsync(() => {
                    Kullanicilar.Clear();
                    foreach (var k in paket.Kullanicilar) Kullanicilar.Add(k);

                    Masalar.Clear();
                    foreach (var m in paket.Masalar) Masalar.Add(m);

                    Urunler.Clear();
                    foreach (var u in paket.Urunler) Urunler.Add(u);

                    MutfakSiparisleri.Clear();
                    foreach (var ms in paket.MutfakSiparisleri) MutfakSiparisleri.Add(ms);
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Veri çekme hatası: {ex.Message}");
        }
    }
}