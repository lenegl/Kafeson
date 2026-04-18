using System.Collections.Generic;

namespace Kafeson.Shared.Models;

public class KasaPaketi
{
    public List<Masa> Masalar { get; set; } = new();
    public List<Urun> Urunler { get; set; } = new();
    public List<Kullanici> Kullanicilar { get; set; } = new();
    public List<MutfakSiparisi> MutfakSiparisleri { get; set; } = new();
}