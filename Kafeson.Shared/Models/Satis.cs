using System;
using System.Collections.Generic;

namespace Kafeson.Shared.Models;

public class Satis
{
    public int SiraNo { get; set; }
    public int MasaNo { get; set; }
    public DateTime? AcilisZamani { get; set; }
    public DateTime KapanisZamani { get; set; }
    public double ToplamTutar { get; set; }
    public double NakitTutari { get; set; }
    public double KartTutari { get; set; }
    public List<Urun> Urunler { get; set; } = new List<Urun>();
}