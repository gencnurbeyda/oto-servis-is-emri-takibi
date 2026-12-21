; ============================================================================
;  Oto Servis İş Emri Takibi - Kurulum (setup.exe) betiği
;  Derleyici: Inno Setup 7 (https://jrsoftware.org/isinfo.php)
;
;  Kullanım:
;    1) Programı yayınla (çözüm kök klasöründe):
;         dotnet publish src\OtoServis.UI -c Release -r win-x64 --self-contained -o publish
;    2) Bu betiği derle:
;         "C:\Program Files\Inno Setup 7\ISCC.exe" Setup\OtoServis.iss
;    3) Çıktı: Setup\Output\OtoServis_Kurulum_1.0.0.exe
;
;  GÜVENLİK: Kurulum paketine appsettings.Local.json (veritabanı şifresi, API anahtarı)
;  KONULMAZ. Program ilk açıldığında giriş ekranındaki "Bağlantı ayarları..." penceresinden
;  bilgiler girilir ve %APPDATA%\OtoServis\appsettings.Local.json dosyasına kaydedilir.
; ============================================================================

#define UygulamaAdi "Oto Servis İş Emri Takibi"
#define UygulamaSurumu "1.0.0"
#define Yayinci "Nur Beyda GENÇ - Fırat Üniversitesi YMH219"
#define ExeAdi "OtoServis.exe"
#define YayinKlasoru "..\publish"

[Setup]
; AppId: Programın Windows'taki kimliği. Güncelleme/kaldırma bu kimlikle bulunur; değiştirilmemelidir.
AppId={{7C1E5B9A-3F42-4D8E-9A61-2B7F0C5D4E13}
AppName={#UygulamaAdi}
AppVersion={#UygulamaSurumu}
AppVerName={#UygulamaAdi} {#UygulamaSurumu}
AppPublisher={#Yayinci}
AppPublisherURL=https://github.com/gencnurbeyda/oto-servis-is-emri-takibi
DefaultDirName={autopf}\OtoServis
DefaultGroupName={#UygulamaAdi}
UninstallDisplayIcon={app}\{#ExeAdi}
OutputDir=Output
OutputBaseFilename=OtoServis_Kurulum_{#UygulamaSurumu}
SetupIconFile=..\src\OtoServis.UI\OtoServis.ico
InfoBeforeFile=KurulumOncesi.txt
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
; Program 64 bit (.NET win-x64). Windows 11 ARM bilgisayarlar da x64 programları çalıştırabildiği
; için "x64compatible" kullanılır.
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; Varsayılan: tüm kullanıcılar için Program Files'a kurulum (yönetici izni ister).
; "dialog": Sihirbaz başında "yalnızca benim için" seçeneği de sunulur; o zaman yönetici izni gerekmez
; ve program %LOCALAPPDATA%\Programs altına kurulur.
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog
MinVersion=10.0

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek kısayollar:"

[Files]
; Yayınlanan programın tüm dosyaları (self-contained: .NET çalışma zamanı da içinde, ayrıca kurulum gerekmez).
Source: "{#YayinKlasoru}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "appsettings.Local.json,*.pdb"
; Ayar şablonu (şifresiz). Gerçek ayarlar programın içinden girilir.
Source: "..\appsettings.example.json"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{group}\{#UygulamaAdi} Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{#UygulamaAdi} programını şimdi başlat"; Flags: nowait postinstall skipifsilent
