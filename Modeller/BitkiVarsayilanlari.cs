using System;
using System.Collections.Generic;

namespace BahceYonetim.Models
{
    public static class BitkiVarsayilanlari
    {
        public static readonly Dictionary<BitkiTuru, (double Nem, double Sicaklik, string Sulama)> Degerler
            = new()
            {
                { BitkiTuru.Elma, (60, 20, "Haftada 2 kez") },
                { BitkiTuru.Kiraz, (65, 22, "Haftada 2 kez") },
                { BitkiTuru.Misir, (75, 25, "Her gün") },
                { BitkiTuru.Patates, (70, 18, "Haftada 1 kez") },
                { BitkiTuru.Cilek, (80, 20, "2 günde bir") }
            };

        public static Bitki OlusturVarsayilan(BitkiTuru tur, string ad, Guid id)
        {
            var (nem, sicaklik, sulama) = Degerler[tur];

            // 🌟 KALITIM VE POLİMORFİZM BURADA DEVREYE GİRİYOR:
            // Eğer eklenen bitki Elma, Kiraz ve Çilek ise arka planda 'MeyveAgaci' nesnesi türetiliyor
          
            if (tur == BitkiTuru.Elma || tur == BitkiTuru.Kiraz || tur == BitkiTuru.Cilek)
            {
                return new MeyveAgaci
                {
                    Id = id,
                    Ad = ad,
                    Tur = tur,
                    NemOrani = nem,
                    Sicaklik = sicaklik,
                    SulamaSikligi = sulama,
                    Durum = "AI Analizi Bekliyor",
                    Hastalik = "Bilinmiyor",
                    HasatMevsimi = tur == BitkiTuru.Kiraz || tur == BitkiTuru.Cilek ? "Yaz" : "Sonbahar", 
                    MeyveVeriyorMu = true
                };
            }

            // Eğer Mısır, Patates veya Çilek ise normal temel 'Bitki' nesnesi türetiliyor
            return new Bitki
            {
                Id = id,
                Ad = ad,
                Tur = tur,
                NemOrani = nem,
                Sicaklik = sicaklik,
                SulamaSikligi = sulama,
                Durum = "AI Analizi Bekliyor",
                Hastalik = "Bilinmiyor"
            };
        }
    }
}