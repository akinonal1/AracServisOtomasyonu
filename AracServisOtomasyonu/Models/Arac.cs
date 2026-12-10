using System;
using System.Data;

namespace AracServisOtomasyonu.Models
{
    public class Arac
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public string Plaka { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public int Yil { get; set; }
        public string YakitTuru { get; set; }
        public int Kilometre { get; set; }
        public string SasiNo { get; set; }
        public DateTime KayitTarihi { get; set; }

        // Görünüm ve İlişki Alanları
        public string MusteriAdSoyad { get; set; }
        public string MusteriTelefon { get; set; }

        public string AracBilgisi => $"{Plaka} - {Marka} {Model} ({Yil})";

        public Arac()
        {
            Yil = DateTime.Now.Year;
            YakitTuru = "Benzin";
            Kilometre = 0;
            KayitTarihi = DateTime.Now;
        }

        public void Fill(IDataRecord reader)
        {
            if (reader == null) return;

            Id = Convert.ToInt32(reader["Id"]);
            MusteriId = Convert.ToInt32(reader["MusteriId"]);
            Plaka = reader["Plaka"] != DBNull.Value ? reader["Plaka"].ToString() : string.Empty;
            Marka = reader["Marka"] != DBNull.Value ? reader["Marka"].ToString() : string.Empty;
            Model = reader["Model"] != DBNull.Value ? reader["Model"].ToString() : string.Empty;
            Yil = reader["Yil"] != DBNull.Value ? Convert.ToInt32(reader["Yil"]) : DateTime.Now.Year;
            YakitTuru = reader["YakitTuru"] != DBNull.Value ? reader["YakitTuru"].ToString() : "Benzin";
            Kilometre = reader["Kilometre"] != DBNull.Value ? Convert.ToInt32(reader["Kilometre"]) : 0;
            SasiNo = reader["SasiNo"] != DBNull.Value ? reader["SasiNo"].ToString() : string.Empty;

            if (reader["KayitTarihi"] != DBNull.Value)
            {
                KayitTarihi = Convert.ToDateTime(reader["KayitTarihi"]);
            }

            // JOIN ile çekilen alanlar varsa
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string colName = reader.GetName(i);
                if (colName.Equals("MusteriAdSoyad", StringComparison.OrdinalIgnoreCase))
                {
                    MusteriAdSoyad = reader[i] != DBNull.Value ? reader[i].ToString() : string.Empty;
                }
                else if (colName.Equals("MusteriTelefon", StringComparison.OrdinalIgnoreCase))
                {
                    MusteriTelefon = reader[i] != DBNull.Value ? reader[i].ToString() : string.Empty;
                }
            }
        }

        public override string ToString()
        {
            return AracBilgisi;
        }
    }
}
