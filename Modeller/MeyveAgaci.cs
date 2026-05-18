using System;

namespace BahceYonetim.Models
{
    // KALITIM
    public class MeyveAgaci : Bitki
    {
        // Miras alınan özelliklere ek olarak kendine has özellikleri vardır
        public string HasatMevsimi { get; set; } = "Sonbahar";
        public bool MeyveVeriyorMu { get; set; } = true;

        public MeyveAgaci()
        {
            
            SulamaSikligi = "Haftada 3 kez";
        }
        public override string OzelBakimOnerisi()
        {
            return "Dikkat: Meyve ağaçlarında hasat öncesi fosfor ağırlıklı gübreleme ve kış budaması şarttır!";
        }
    }
}