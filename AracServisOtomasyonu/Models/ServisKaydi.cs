using System;
using System.Data;

namespace AracServisOtomasyonu.Models
{
    public class ServisKaydi
    {
        public int Id { get; set; }
        public int AracId { get; set; }
        public DateTime GirisTarihi { get; set; }
        public DateTime? CikisTarihi { get; set; }
        public string Durum { get; set; }
        public string Sikayet { get; set; }
        public string YapilanIslemler { get; set; }
        public decimal IscilikUcreti { get; set; }
        public decimal MalzemeUcreti { get; set; }
        public decimal ToplamTutar { get; set; }

        // Görünüm ve İlişki Alanları
        public string Plaka { get; set; }
        public string MarkaModel { get; set; }
        public string MusteriAdSoyad { get; set; }
        public string MusteriTelefon { get; set; }

        public ServisKaydi()
        {
            GirisTarihi = DateTime.Now;
            Durum = "Kabul Edildi";
            IscilikUcreti = 0;
            MalzemeUcreti = 0;
            ToplamTutar = 0;
        }

        public void TutariHesapla()
        {
            ToplamTutar = IscilikUcreti + MalzemeUcreti;
        }

        public void Fill(IDataRecord reader)
        {
            if (reader == null) return;

            Id = Convert.ToInt32(reader["Id"]);
            AracId = Convert.ToInt32(reader["AracId"]);

            if (reader["GirisTarihi"] != DBNull.Value)
            {
                GirisTarihi = Convert.ToDateTime(reader["GirisTarihi"]);
            }

            if (reader["CikisTarihi"] != DBNull.Value)
            {
                CikisTarihi = Convert.ToDateTime(reader["CikisTarihi"]);
            }
            else
            {
                CikisTarihi = null;
            }

            Durum = reader["Durum"] != DBNull.Value ? reader["Durum"].ToString() : "Kabul Edildi";
            Sikayet = reader["Sikayet"] != DBNull.Value ? reader["Sikayet"].ToString() : string.Empty;
            YapilanIslemler = reader["YapilanIslemler"] != DBNull.Value ? reader["YapilanIslemler"].ToString() : string.Empty;
            IscilikUcreti = reader["IscilikUcreti"] != DBNull.Value ? Convert.ToDecimal(reader["IscilikUcreti"]) : 0;
            MalzemeUcreti = reader["MalzemeUcreti"] != DBNull.Value ? Convert.ToDecimal(reader["MalzemeUcreti"]) : 0;
            ToplamTutar = reader["ToplamTutar"] != DBNull.Value ? Convert.ToDecimal(reader["ToplamTutar"]) : 0;

            // JOIN kolonları
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string colName = reader.GetName(i);
                if (colName.Equals("Plaka", StringComparison.OrdinalIgnoreCase))
                {
                    Plaka = reader[i] != DBNull.Value ? reader[i].ToString() : string.Empty;
                }
                else if (colName.Equals("MarkaModel", StringComparison.OrdinalIgnoreCase))
                {
                    MarkaModel = reader[i] != DBNull.Value ? reader[i].ToString() : string.Empty;
                }
                else if (colName.Equals("MusteriAdSoyad", StringComparison.OrdinalIgnoreCase))
                {
                    MusteriAdSoyad = reader[i] != DBNull.Value ? reader[i].ToString() : string.Empty;
                }
                else if (colName.Equals("MusteriTelefon", StringComparison.OrdinalIgnoreCase))
                {
                    MusteriTelefon = reader[i] != DBNull.Value ? reader[i].ToString() : string.Empty;
                }
            }
        }
    }
}
