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
- Microsoft SQL Server (LocalDB / Express) + Entity Framework Core
- Anthropic Claude API (yapay zeka)
- Git & GitHub

## 🏗️ Mimari

Katmanlı mimari kullanılmıştır:

```
src/
 ├─ OtoServis.Entities     → Varlık sınıfları (veri modeli, OOP yapısı)
 ├─ OtoServis.DataAccess   → EF Core, DbContext, Repository'ler   (yakında)
 ├─ OtoServis.Business     → İş kuralları, doğrulama, servisler    (yakında)
 └─ OtoServis.UI           → DevExpress WinForms arayüzü           (yakında)
```

## ▶️ Kurulum ve Çalıştırma
_Bu bölüm proje ilerledikçe güncellenecektir._
