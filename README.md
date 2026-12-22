# 🚗 Oto Servis İş Emri Takibi

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü
**YMH219 – Nesne Tabanlı Programlama** dersi dönem projesi.

| | |
|---|---|
| **Geliştiren** | Nur Beyda GENÇ (250541032) |
| **Proje Yürütücüleri** | Dr. Öğr. Üyesi V. Cem BAYDOĞAN, Arş. Gör. Beyzanur DURMUŞ |

## 📌 Proje Hakkında

Bir oto servisin günlük işleyişini dijitalleştiren masaüstü uygulamasıdır. Araç servise geldiği andan
teslim edilene kadar geçen tüm süreç **iş emri** üzerinden takip edilir:

`Kabul → Arıza Tespiti → Parça Bekleniyor → Onarımda → Hazır → Teslim Edildi`

### Özellikler
| Ekran | Neler yapılabiliyor |
|---|---|
| 🔐 **Giriş / İlk Kurulum** | Rol tabanlı giriş (Yönetici, Servis Danışmanı, Usta); ilk çalıştırmada yönetici hesabı ve isteğe bağlı demo veri; 5 hatalı denemede 30 sn bekleme |
| 📊 **Gösterge Paneli** | Açık iş, bugün açılan, teslime hazır, bu ay teslim, bu ay ciro, kritik stok kartları; durum dağılımı ve aylık ciro (parça/işçilik) grafikleri; usta performansı |
| 🧾 **İş Emirleri** | Durum/tarih filtresi, gecikme uyarısı; yeni iş emri; detay penceresi: yalnızca geçerli durum geçişleri, parça/işçilik kalemleri, iskonto/KDV, tutar özeti, durum geçmişi |
| 🤖 **Yapay Zekâ Önerisi** | Şikayet + araç bilgisi + servis geçmişinden Claude ile ön teşhis: olası nedenler, kontroller, muhtemel parçalar, güvenlik uyarısı |
| 📄 **PDF / Yazdırma** | İş emri formu veya servis faturası (XtraReports): önizleme, yazdırma, PDF kaydetme |
| 👤 **Müşteriler** · 🚗 **Araçlar** | Ekle / düzenle / sil, arama; bireysel/kurumsal müşteri; araç sahibi seçimi |
| 🔩 **Parça ve Stok** | Kritik stok işareti, stok girişi, kategori yönetimi, canlı kâr oranı |
| 👨‍🔧 **Personel** (yönetici) | Ekle / düzenle, şifre sıfırlama, aktif/pasif (silme yok) |
| 🎨 **Görünüm** | DevExpress Ribbon arayüzü, tema ve renk paleti seçimi (kalıcı) |

## 📸 Ekran Görüntüleri

**Gösterge paneli**: açık işler, kritik stok, ciro ve usta performansı
![Gösterge paneli](docs/ekran_goruntuleri/gosterge_paneli.png)

**İş emri detayı**: yalnızca geçerli durum geçişleri düğme olarak çıkar; kalemler, tutar özeti, yapay zekâ sekmesi
![İş emri detayı](docs/ekran_goruntuleri/is_emri_detay.png)

| İş emirleri listesi | Parça ve stok |
|---|---|
| ![İş emirleri](docs/ekran_goruntuleri/is_emirleri.png) | ![Parçalar](docs/ekran_goruntuleri/parcalar.png) |

| Giriş ekranı | İlk açılışta bağlantı ayarları | PDF çıktı (XtraReports) |
|---|---|---|
| ![Giriş](docs/ekran_goruntuleri/giris.png) | ![Bağlantı ayarları](docs/ekran_goruntuleri/baglanti_ayarlari.png) | ![PDF](docs/ekran_goruntuleri/pdf_cikti.png) |

> Raporların üstündeki kırmızı yazı DevExpress deneme sürümünün filigranıdır.

## 🛠️ Kullanılan Teknolojiler
- C# / .NET 10, Windows Forms
- Visual Studio 2026
- DevExpress WinForms bileşenleri
- PostgreSQL + Entity Framework Core (Npgsql)
- Anthropic Claude API (yapay zeka)
- Git & GitHub

## 🏗️ Mimari

Katmanlı mimari kullanılmıştır:

```
src/
 ├─ OtoServis.Entities     → Varlık sınıfları (veri modeli, OOP yapısı)
 ├─ OtoServis.DataAccess   → EF Core, DbContext, Repository'ler, Unit of Work
 ├─ OtoServis.Business     → İş kuralları, servisler, giriş/yetki, gösterge paneli, demo veri
 └─ OtoServis.UI           → DevExpress WinForms arayüzü, raporlar (XtraReports)
tests/
 └─ OtoServis.Tests        → xUnit birim + entegrasyon testleri
```

**Öne çıkan iş kuralları (Business katmanı):**
- Şifreler PBKDF2-SHA256 + tuz ile özetlenerek saklanır; giriş hatalarında kullanıcı adı sızdırılmaz.
- Rol bazlı yetki: usta müşteri/fiyat işlemi yapamaz, personel yönetimi yalnızca yöneticidedir.
- İş emrine parça eklenince stok düşer; kalem silinince veya iş iptal edilince stok geri eklenir.
- Bir aracın aynı anda yalnızca bir açık iş emri olabilir; usta atanmadan onarıma geçilemez.
- Teslim edilmiş / iptal edilmiş iş emri değiştirilemez.
- Parçanın o anki satış fiyatı kaleme kopyalanır; sonradan fiyat değişse de eski iş emirleri bozulmaz.

**Arayüzde öne çıkan OOP yapıları:**
- `ModulTabani` (soyut) → her ekran `YenileAsync`'i kendine göre uygular (çok biçimlilik).
- `KayitListesiModulu<T> where T : BaseEntity` → Müşteri, Araç, Parça, Personel, İş Emri listeleri tek generic iskeletten türer (Template Method).
- `DuzenlemeFormuTabani` (soyut) → tüm ekle/düzenle pencereleri; doğrulama entity'de, hata mesajı formda.
- İş emri kalemleri `IsKalemi` (soyut) → `ParcaKalemi` / `IscilikKalemi`; tutar `ToplamTutar()` ile polimorfik hesaplanır.

## 💿 Kurulum (setup.exe ile)

1. Bilgisayarda **PostgreSQL 15+** kurulu olmalıdır ([indir](https://www.postgresql.org/download/windows/)). Veritabanını elle oluşturmaya gerek yoktur.
2. [Releases](https://github.com/gencnurbeyda/oto-servis-is-emri-takibi/releases/latest) sayfasından indirdiğiniz `OtoServis_Kurulum_1.0.0.exe` dosyasını çalıştırın → "Tüm kullanıcılar için" (yönetici izni) ya da "Yalnızca benim için" seçin → sihirbazı izleyin. .NET ayrıca kurulmaz (pakete dahildir).
3. Program ilk açıldığında **Veritabanı Bağlantı Ayarları** penceresi gelir: sunucu, kullanıcı ve şifreyi girip *Bağlantıyı Test Et* → *Kaydet*. Ayarlar `%APPDATA%\OtoServis\appsettings.Local.json` dosyasına yazılır; kurulum paketinde hiçbir şifre bulunmaz.
4. İlk yönetici hesabını oluşturun ve giriş yapın.

Kurulum dosyasını kaynak koddan üretmek için ([Setup/OtoServis.iss](Setup/OtoServis.iss), Inno Setup 7):

```powershell
dotnet publish src\OtoServis.UI -c Release -r win-x64 --self-contained -o publish
& "C:\Program Files\Inno Setup 7\ISCC.exe" Setup\OtoServis.iss   # çıktı: Setup\Output\
```

## ▶️ Kurulum ve Çalıştırma (Geliştirici)

**Gereksinimler:** Visual Studio 2026 (.NET masaüstü geliştirme), .NET 10 SDK, PostgreSQL 17, DevExpress WinForms

1. Repoyu klonlayın.
2. Kök klasördeki `appsettings.example.json` dosyasını **`appsettings.Local.json`** adıyla kopyalayın ve
   PostgreSQL bağlantı bilgilerinizi girin. _(Bu dosya `.gitignore` ile korunur, repoya yüklenmez.)_
3. `OtoServis.slnx` dosyasını Visual Studio ile açıp `OtoServis.UI` projesini çalıştırın.
   Veritabanı ve tablolar ilk açılışta **otomatik** oluşturulur (EF Core migration).
4. İlk açılışta yönetici hesabınızı oluşturun; isterseniz "demo veri yükle" seçeneğiyle örnek
   müşteri, araç, parça ve iş emirleri eklenir.

### 🤖 Yapay zekâ özelliğini açmak
`appsettings.Local.json` içindeki `"YapayZeka"` → `"ApiAnahtari"` alanına kendi Anthropic API anahtarınızı yazın
(veya `ANTHROPIC_API_KEY` ortam değişkenini tanımlayın). Anahtar yoksa uygulama normal çalışır; yalnızca
"Yapay Zekâ Önerisi" düğmesi kapalı kalır. **API anahtarı asla repoya eklenmez.**

### 🧪 Testler

```bash
dotnet test
```
30 test (birim + entegrasyon). Entegrasyon testleri, gerçek veriye dokunmamak için ayrı bir
`oto_servis_test` veritabanı oluşturur ve test bitince siler. Yapay zekâ servisi, gerçek API'ye gitmeyen
sahte bir alt sınıfla test edilir.

## 🗄️ Veritabanı

8 tablo: `Musteriler`, `Araclar`, `Personeller`, `ParcaKategorileri`, `Parcalar`, `IsEmirleri`,
`IsKalemleri` (TPH: parça + işçilik kalemleri), `IsEmriDurumGecmisleri`.

![ER diyagramı](docs/diyagramlar/png/er_diyagrami.png)

## 📐 Diyagramlar ve Rapor

- 📄 **Proje raporu (PDF):** [docs/rapor/Oto_Servis_Is_Emri_Takibi_Rapor.pdf](docs/rapor/Oto_Servis_Is_Emri_Takibi_Rapor.pdf)
- UML ve proje planı ([docs/diyagramlar/png](docs/diyagramlar/png)):
  [Sınıf](docs/diyagramlar/png/uml_sinif.png) ·
  [Kullanım senaryosu](docs/diyagramlar/png/uml_kullanim_senaryosu.png) ·
  [Aktivite](docs/diyagramlar/png/uml_aktivite.png) ·
  [Sıralama](docs/diyagramlar/png/uml_sira.png) ·
  [Etkileşim genel bakış](docs/diyagramlar/png/uml_etkilesim.png) ·
  [Durum makinesi](docs/diyagramlar/png/uml_durum.png) ·
  [GANTT](docs/diyagramlar/png/gantt.png)

Diyagramlar Python betikleriyle SVG olarak üretilir (`docs/diyagramlar/*.py`), `cevir.sh` ile PNG'ye çevrilir.

## 🤖 Yapay Zekâ Kullanımı Beyanı
- **Ürün içinde:** Arıza teşhis önerisi Anthropic Claude API (resmî C# SDK, yapılandırılmış JSON çıktı) ile üretilir; öneri bilgi amaçlıdır, kararı usta verir.
- **Geliştirme sürecinde:** Kodlama sırasında Claude Code yapay zekâ asistanından destek alınmıştır; üretilen kod incelenmiş, test edilmiş ve her adım geliştirici tarafından açıklanabilir şekilde belgelenmiştir.

