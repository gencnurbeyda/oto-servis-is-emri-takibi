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

### Temel Özellikler (planlanan)
- 🔐 Rol tabanlı kullanıcı girişi (Yönetici, Servis Danışmanı, Usta)
- 👤 Müşteri ve 🚗 araç yönetimi
- 🧾 İş emri oluşturma, durum takibi ve durum geçmişi
- 🔩 Yedek parça / stok yönetimi, kritik stok uyarısı
- 👨‍🔧 İşçilik ve usta takibi
- 📊 Gösterge paneli (grafikler)
- 📄 İş emri formu / fatura PDF çıktısı
- 🤖 **Yapay zeka destekli arıza teşhis asistanı** (müşteri şikayetinden olası arıza ve işlem önerisi)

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
 ├─ OtoServis.Business     → İş kuralları, doğrulama, servisler    (yakında)
 └─ OtoServis.UI           → DevExpress WinForms arayüzü           (yakında)
```

## ▶️ Kurulum ve Çalıştırma (Geliştirici)

**Gereksinimler:** Visual Studio 2026 (.NET masaüstü geliştirme), .NET 10 SDK, PostgreSQL 17, DevExpress WinForms

1. Repoyu klonlayın.
2. Kök klasördeki `appsettings.example.json` dosyasını **`appsettings.Local.json`** adıyla kopyalayın ve
   PostgreSQL bağlantı bilgilerinizi girin. _(Bu dosya `.gitignore` ile korunur, repoya yüklenmez.)_
3. Veritabanı tablolarını oluşturun:
   ```bash
   dotnet tool restore
   dotnet ef database update -p src/OtoServis.DataAccess -s src/OtoServis.DataAccess
   ```
4. `OtoServis.slnx` dosyasını Visual Studio ile açıp çalıştırın.

## 🗄️ Veritabanı

8 tablo: `Musteriler`, `Araclar`, `Personeller`, `ParcaKategorileri`, `Parcalar`, `IsEmirleri`,
`IsKalemleri` (TPH: parça + işçilik kalemleri), `IsEmriDurumGecmisleri`.
