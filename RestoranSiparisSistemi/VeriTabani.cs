using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace RestoranSiparisSistemi
{
    internal class VeriTabani
    {
        public static string VeritabaniYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "restoran.db");
        public static string BaglantiCumlesi = $"Data Source={VeritabaniYolu}";

        // Program başlarken bu metodu çağır ve veri tabanını oluştur
        public static void BaglantiBaslatDB()
        {
            using (var baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
            }

           
        }
    }
}
