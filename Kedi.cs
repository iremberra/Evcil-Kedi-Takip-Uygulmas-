using System;
using System.Collections.Generic;

namespace KediTakip
{
    public class Kedi
    {
    
        public string Ad { get; set; }
        public string Cins { get; set; }
        public string FotografYolu { get; set; }
        public DateTime SonMamaZamani { get; private set; }
        public DateTime SonSuZamani { get; private set; }
        public DateTime SonrakiKontrolTarihi { get;set; }
        public List<string> IslemGecmisi { get; private set; }
        public List<string> GunlukNotlari { get; private set; } = new List<string>();
        public Kedi(string ad, string cins)
        {
            this.Ad = ad;
            this.Cins = cins;
            this.IslemGecmisi = new List<string>();
            this.SonMamaZamani = DateTime.Now;
            this.SonrakiKontrolTarihi = DateTime.Now;
            this.SonSuZamani = DateTime.Now;
            this.GunlukNotlari = new List<string>();
        }

        public string MamaVer()
        {
            SonMamaZamani = DateTime.Now;
            return $"{Ad} mamayı afiyetle yedi! ({SonMamaZamani.ToShortTimeString()})";
        }

        public string SuVer()
        {
            SonSuZamani = DateTime.Now;
            return $"{Ad} taze suyunu içti.";
        }

        public void İslemEkle(string islemadi)
        {
            string kayit = $"{islemadi} - Tarih: {DateTime.Now.ToShortDateString()}";
            IslemGecmisi.Add(kayit);
        }

        public string KontrolDurumuSorgula()
        {
            if (SonrakiKontrolTarihi.Date == DateTime.Now.Date)
                return "DİKKAT: Bugün sağlık kontrolü günü!";
            else if (SonrakiKontrolTarihi < DateTime.Now)
                return "UYARI: Kontrol tarihi geçmiş!";
            else
                return $"Bir sonraki kontrole {(SonrakiKontrolTarihi - DateTime.Now).Days} gün var.";
        }
        public void NotEkle(string not)
        {
            string yeniNot = $"{DateTime.Now.ToShortTimeString()} - {not}";
            GunlukNotlari.Add(yeniNot);
        }
    }
}
