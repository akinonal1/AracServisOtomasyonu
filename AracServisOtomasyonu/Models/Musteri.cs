using System;
using System.Data;

namespace AracServisOtomasyonu.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public DateTime KayitTarihi { get; set; }

        public string AdSoyad => $"{Ad} {Soyad}".Trim();

        public Musteri()
        {
            KayitTarihi = DateTime.Now;
        }

        public void Fill(IDataRecord reader)
        {
            if (reader == null) return;

            Id = Convert.ToInt32(reader["Id"]);
            Ad = reader["Ad"] != DBNull.Value ? reader["Ad"].ToString() : string.Empty;
            Soyad = reader["Soyad"] != DBNull.Value ? reader["Soyad"].ToString() : string.Empty;
            Telefon = reader["Telefon"] != DBNull.Value ? reader["Telefon"].ToString() : string.Empty;
            Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : string.Empty;
            Adres = reader["Adres"] != DBNull.Value ? reader["Adres"].ToString() : string.Empty;

            if (reader["KayitTarihi"] != DBNull.Value)
            {
                KayitTarihi = Convert.ToDateTime(reader["KayitTarihi"]);
            }
        }

        public override string ToString()
        {
            return $"{AdSoyad} ({Telefon})";
        }
    }
}
