<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace BahceYonetim.Models
{
    public class BahceServisi
    {
        public List<Bitki> Bitkiler { get; set; } = new();

        public BahceServisi()
        {
        }

        // --- 1. CREATE (Ekleme) ---
        public void BitkiEkle(Bitki yeniBitki)
        {
            if (yeniBitki.Id == Guid.Empty)
            {
                yeniBitki.Id = Guid.NewGuid();
            }
            Bitkiler.Add(yeniBitki);
        }

        // --- 2. READ (Okuma) ---
        public Bitki? BitkiGetir(Guid id)
        {
            return Bitkiler.FirstOrDefault(b => b.Id == id);
        }

        // --- 3. UPDATE (Güncelleme) ---
        public void BitkiGuncelle(Bitki guncelBitki)
        {
            var mevcutBitki = Bitkiler.FirstOrDefault(b => b.Id == guncelBitki.Id);
            if (mevcutBitki != null)
            {
                mevcutBitki.Ad = guncelBitki.Ad;
                mevcutBitki.Tur = guncelBitki.Tur;
                mevcutBitki.NemOrani = guncelBitki.NemOrani;
                mevcutBitki.Sicaklik = guncelBitki.Sicaklik;
                mevcutBitki.Not = guncelBitki.Not;

                mevcutBitki.DurumuGuncelle();
            }
        }

        // --- 4. DELETE (Silme) --
        public void BitkiSil(Guid id)
        {
            var silinecek = Bitkiler.FirstOrDefault(b => b.Id == id);
            if (silinecek != null)
            {
                Bitkiler.Remove(silinecek);
            }
        }

        // --- DOSYA İŞLEMLERİ (JSON) ---
        public string VerileriJsonOlarakDisaAktar()
        {
            var secenekler = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(Bitkiler, secenekler);
        }

        public void JsonDanVeriYukle(string jsonMetni)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(jsonMetni))
                {
                    var yuklenenBitkiler = JsonSerializer.Deserialize<List<Bitki>>(jsonMetni);
                    if (yuklenenBitkiler != null)
                    {
                        Bitkiler = yuklenenBitkiler;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dosya yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
=======
﻿using System.Collections.Generic;
using System.Linq;

namespace BahceYonetim.Models
{
    public class BahceServisi
    {
        // Bahçemizdeki bitkilerin tutulduğu ana liste
        public List<Bitki> Bitkiler { get; set; } = new();

        public BahceServisi()
        {
            // Başlangıçta bahçe BOMBOS! 
            // Sen fotoğraf okuttukça dolacak.
        }

        public void BitkiEkle(Bitki yeniBitki)
        {
            // Yeni bitkiye otomatik ID ver ve listeye ekle
            yeniBitki.Id = Bitkiler.Count > 0 ? Bitkiler.Max(b => b.Id) + 1 : 1;
            Bitkiler.Add(yeniBitki);
        }
    }
}
>>>>>>> b3a56aaa5ddd0597f996c7242d8f4e67a2e81ca5
