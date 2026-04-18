namespace Kafeson.Shared.Models; // Bu isim birebir aynı olmalı

public class Kullanici // Başında mutlaka "public" yazmalı! Gizli (internal) kalmış olabilir.
{
   
    public long Id { get; set; }
    public string KullaniciAdi { get; set; }
    public string Sifre { get; set; }
    public bool MasaYetkisi { get; set; }
    public bool RaporYetkisi { get; set; }
    public bool AyarlarYetkisi { get; set; }
}