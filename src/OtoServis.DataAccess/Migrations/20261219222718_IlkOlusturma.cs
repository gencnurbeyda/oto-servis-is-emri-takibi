using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OtoServis.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tip = table.Column<int>(type: "integer", nullable: false),
                    FirmaAdi = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    VergiNo = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    Adres = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    Eposta = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ParcaKategorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParcaKategorileri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KullaniciAdi = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    SifreHash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Rol = table.Column<int>(type: "integer", nullable: false),
                    UzmanlikAlani = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SaatlikUcret = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    Eposta = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Araclar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Plaka = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Marka = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ModelYili = table.Column<int>(type: "integer", nullable: false),
                    SasiNo = table.Column<string>(type: "character varying(17)", maxLength: 17, nullable: true),
                    YakitTipi = table.Column<int>(type: "integer", nullable: false),
                    Renk = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Kilometre = table.Column<int>(type: "integer", nullable: false),
                    MusteriId = table.Column<int>(type: "integer", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Araclar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Araclar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Parcalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StokKodu = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Marka = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AlisFiyati = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SatisFiyati = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    StokMiktari = table.Column<int>(type: "integer", nullable: false),
                    KritikStokSeviyesi = table.Column<int>(type: "integer", nullable: false),
                    KategoriId = table.Column<int>(type: "integer", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parcalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Parcalar_ParcaKategorileri_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "ParcaKategorileri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IsEmirleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsEmriNo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AracId = table.Column<int>(type: "integer", nullable: false),
                    DanismanId = table.Column<int>(type: "integer", nullable: false),
                    UstaId = table.Column<int>(type: "integer", nullable: true),
                    Sikayet = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ArizaTespiti = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    YapayZekaOnerisi = table.Column<string>(type: "text", nullable: true),
                    GirisKilometresi = table.Column<int>(type: "integer", nullable: false),
                    Durum = table.Column<int>(type: "integer", nullable: false),
                    AcilisTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    TahminiTeslimTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    TeslimTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IskontoOrani = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    KdvOrani = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IsEmirleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IsEmirleri_Araclar_AracId",
                        column: x => x.AracId,
                        principalTable: "Araclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsEmirleri_Personeller_DanismanId",
                        column: x => x.DanismanId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsEmirleri_Personeller_UstaId",
                        column: x => x.UstaId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "IsEmriDurumGecmisleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsEmriId = table.Column<int>(type: "integer", nullable: false),
                    EskiDurum = table.Column<int>(type: "integer", nullable: true),
                    YeniDurum = table.Column<int>(type: "integer", nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    PersonelId = table.Column<int>(type: "integer", nullable: true),
                    Not = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IsEmriDurumGecmisleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IsEmriDurumGecmisleri_IsEmirleri_IsEmriId",
                        column: x => x.IsEmriId,
                        principalTable: "IsEmirleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IsEmriDurumGecmisleri_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "IsKalemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsEmriId = table.Column<int>(type: "integer", nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    KalemTipi = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    UstaId = table.Column<int>(type: "integer", nullable: true),
                    Saat = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    SaatlikUcret = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    ParcaId = table.Column<int>(type: "integer", nullable: true),
                    Miktar = table.Column<int>(type: "integer", nullable: true),
                    BirimFiyat = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IsKalemleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IsKalemleri_IsEmirleri_IsEmriId",
                        column: x => x.IsEmriId,
                        principalTable: "IsEmirleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IsKalemleri_Parcalar_ParcaId",
                        column: x => x.ParcaId,
                        principalTable: "Parcalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsKalemleri_Personeller_UstaId",
                        column: x => x.UstaId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_MusteriId",
                table: "Araclar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_Plaka",
                table: "Araclar",
                column: "Plaka",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_SasiNo",
                table: "Araclar",
                column: "SasiNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IsEmirleri_AcilisTarihi",
                table: "IsEmirleri",
                column: "AcilisTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_IsEmirleri_AracId",
                table: "IsEmirleri",
                column: "AracId");

            migrationBuilder.CreateIndex(
                name: "IX_IsEmirleri_DanismanId",
                table: "IsEmirleri",
                column: "DanismanId");

            migrationBuilder.CreateIndex(
                name: "IX_IsEmirleri_Durum",
                table: "IsEmirleri",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_IsEmirleri_IsEmriNo",
                table: "IsEmirleri",
                column: "IsEmriNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IsEmirleri_UstaId",
                table: "IsEmirleri",
                column: "UstaId");

            migrationBuilder.CreateIndex(
                name: "IX_IsEmriDurumGecmisleri_IsEmriId",
                table: "IsEmriDurumGecmisleri",
                column: "IsEmriId");

            migrationBuilder.CreateIndex(
                name: "IX_IsEmriDurumGecmisleri_PersonelId",
                table: "IsEmriDurumGecmisleri",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_IsKalemleri_IsEmriId",
                table: "IsKalemleri",
                column: "IsEmriId");

            migrationBuilder.CreateIndex(
                name: "IX_IsKalemleri_ParcaId",
                table: "IsKalemleri",
                column: "ParcaId");

            migrationBuilder.CreateIndex(
                name: "IX_IsKalemleri_UstaId",
                table: "IsKalemleri",
                column: "UstaId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_Telefon",
                table: "Musteriler",
                column: "Telefon");

            migrationBuilder.CreateIndex(
                name: "IX_ParcaKategorileri_Ad",
                table: "ParcaKategorileri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parcalar_KategoriId",
                table: "Parcalar",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Parcalar_StokKodu",
                table: "Parcalar",
                column: "StokKodu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_KullaniciAdi",
                table: "Personeller",
                column: "KullaniciAdi",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IsEmriDurumGecmisleri");

            migrationBuilder.DropTable(
                name: "IsKalemleri");

            migrationBuilder.DropTable(
                name: "IsEmirleri");

            migrationBuilder.DropTable(
                name: "Parcalar");

            migrationBuilder.DropTable(
                name: "Araclar");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "ParcaKategorileri");

            migrationBuilder.DropTable(
                name: "Musteriler");
        }
    }
}
