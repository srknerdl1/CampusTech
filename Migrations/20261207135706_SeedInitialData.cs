using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CampusTech.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Kategoriler",
                columns: new[] { "Id", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "Mekanik klavyeler, kablosuz mouselar ve masaüstü çalışma ekipmanları.", true, "Klavye & Mouse" },
                    { 2, "Kod yazma, tasarım ve çoklu ekran kurulumları için monitörler.", true, "Monitör & Görüntü" },
                    { 3, "Odaklanma, çevrimiçi toplantı ve atölye sunumları için ses ekipmanları.", true, "Ses & Kulaklık" },
                    { 4, "USB-C hub, adaptör, kablo ve laboratuvar bağlantı donanımları.", false, "Ağ & Bağlantı" }
                });

            migrationBuilder.InsertData(
                table: "Urunler",
                columns: new[] { "Id", "Description", "ImageUrl", "IsActive", "IsFeatured", "Price", "Stock", "Title" },
                values: new object[,]
                {
                    { 1, "Sessiz switch yapısına sahip, yazılım ve günlük çalışma odaklı kompakt mekanik klavye.", "1.jpg", true, true, 2450, 14, "Mekanik Klavye (TKL)" },
                    { 2, "Geniş görüş açısı ve net görüntü kalitesi sunan, kodlama ve sunumlar için ideal monitör.", "2.jpg", true, true, 7800, 6, "27 inç IPS Monitör" },
                    { 3, "Kütüphane ve laboratuvar ortamında odaklanmayı destekleyen, rahat pedli kulaklık.", "3.jpg", true, false, 3200, 8, "Stüdyo Kulak Üstü Kulaklık" },
                    { 4, "Uzun süreli kullanımda bilek yorgunluğunu azaltan, çift mod bağlantılı kablosuz mouse.", "4.jpg", true, false, 1650, 20, "Kablosuz Ergonomik Mouse" },
                    { 5, "HDMI, USB-A ve kart okuyucu portlarını tek kablo üzerinden sunan hub adaptör.", "5.jpg", false, true, 1900, 0, "USB-C Çoklu Bağlantı İstasyonu" },
                    { 6, "Basınca duyarlı kalemiyle eskiz, diyagram ve not alma çalışmaları için grafik tablet.", "6.jpg", false, false, 4100, 0, "Dijital Çizim Tableti" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Kategoriler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Kategoriler",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Kategoriler",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Kategoriler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
