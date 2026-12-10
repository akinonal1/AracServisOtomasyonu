using System;

namespace AracServisOtomasyonu.Models
{
    /// <summary>
    /// Service katmanından UI katmanına işlem durumu ve kullanıcı mesajını ileten standart sonuç nesnesidir.
    /// </summary>
    public class IslemSonucu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; }
        public object Veri { get; set; }

        public static IslemSonucu BasariliSonuc(string mesaj, object veri = null)
        {
            return new IslemSonucu
            {
                Basarili = true,
                Mesaj = mesaj,
                Veri = veri
            };
        }

        public static IslemSonucu BasarisizSonuc(string mesaj)
        {
            return new IslemSonucu
            {
                Basarili = false,
                Mesaj = mesaj,
                Veri = null
            };
        }
    }
}
