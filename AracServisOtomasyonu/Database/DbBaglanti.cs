using System;
using MySql.Data.MySqlClient;

namespace AracServisOtomasyonu.Database
{
    public static class DbBaglanti
    {
        // MySQL bağlantı cümlesi (XAMPP varsayılanı: localhost, root, şifresiz)
        private static readonly string ConnectionString = "Server=localhost;Database=arac_servis_db;Uid=root;Pwd=;Charset=utf8mb4;";

        /// <summary>
        /// Yeni bir MySQL bağlantı nesnesi üretir.
        /// using (var conn = DbBaglanti.BaglantiGetir()) { conn.Open(); ... } şeklinde kullanılır.
        /// </summary>
        public static MySqlConnection BaglantiGetir()
        {
            return new MySqlConnection(ConnectionString);
        }

        /// <summary>
        /// Bağlantının başarılı bir şekilde açılıp açılamadığını test eder.
        /// </summary>
        public static bool BaglantiTestEt(out string hata)
        {
            hata = string.Empty;
            try
            {
                using (var conn = BaglantiGetir())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                hata = ex.Message;
                return false;
            }
        }
    }
}
