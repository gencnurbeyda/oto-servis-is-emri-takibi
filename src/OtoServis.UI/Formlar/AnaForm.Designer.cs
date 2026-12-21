#nullable disable

namespace OtoServis.UI.Formlar
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.bciPano = new DevExpress.XtraBars.BarCheckItem();
            this.bciIsEmirleri = new DevExpress.XtraBars.BarCheckItem();
            this.bciMusteriler = new DevExpress.XtraBars.BarCheckItem();
            this.bciAraclar = new DevExpress.XtraBars.BarCheckItem();
            this.bciParcalar = new DevExpress.XtraBars.BarCheckItem();
            this.bciPersonel = new DevExpress.XtraBars.BarCheckItem();
            this.bbiYeni = new DevExpress.XtraBars.BarButtonItem();
            this.bbiYenile = new DevExpress.XtraBars.BarButtonItem();
            this.bbiSifreDegistir = new DevExpress.XtraBars.BarButtonItem();
            this.bbiCikis = new DevExpress.XtraBars.BarButtonItem();
            this.bbiHakkinda = new DevExpress.XtraBars.BarButtonItem();
            this.skinGaleri = new DevExpress.XtraBars.SkinRibbonGalleryBarItem();
            this.skinPaletGaleri = new DevExpress.XtraBars.SkinPaletteRibbonGalleryBarItem();
            this.siKullanici = new DevExpress.XtraBars.BarStaticItem();
            this.siRol = new DevExpress.XtraBars.BarStaticItem();
            this.siVeritabani = new DevExpress.XtraBars.BarStaticItem();
            this.siSaat = new DevExpress.XtraBars.BarStaticItem();
            this.rpAnaSayfa = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.rpgModuller = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.rpgIslemler = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.rpSistem = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.rpgOturum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.rpgGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.rpgYardim = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.pnlIcerik = new DevExpress.XtraEditors.PanelControl();
            this.tmrSaat = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlIcerik)).BeginInit();
            this.SuspendLayout();
            //
            // ribbon
            //
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.bciPano,
            this.bciIsEmirleri,
            this.bciMusteriler,
            this.bciAraclar,
            this.bciParcalar,
            this.bciPersonel,
            this.bbiYeni,
            this.bbiYenile,
            this.bbiSifreDegistir,
            this.bbiCikis,
            this.bbiHakkinda,
            this.skinGaleri,
            this.skinPaletGaleri,
            this.siKullanici,
            this.siRol,
            this.siVeritabani,
            this.siSaat});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 18;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.rpAnaSayfa,
            this.rpSistem});
            this.ribbon.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2019;
            this.ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowToolbarCustomizeItem = false;
            this.ribbon.Size = new System.Drawing.Size(1280, 158);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Toolbar.ShowCustomizeItem = false;
            //
            // bciPano
            //
            this.bciPano.Caption = "Gösterge Paneli";
            this.bciPano.GroupIndex = 1;
            this.bciPano.Id = 1;
            this.bciPano.Name = "bciPano";
            this.bciPano.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // bciIsEmirleri
            //
            this.bciIsEmirleri.Caption = "İş Emirleri";
            this.bciIsEmirleri.GroupIndex = 1;
            this.bciIsEmirleri.Id = 2;
            this.bciIsEmirleri.Name = "bciIsEmirleri";
            this.bciIsEmirleri.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // bciMusteriler
            //
            this.bciMusteriler.Caption = "Müşteriler";
            this.bciMusteriler.GroupIndex = 1;
            this.bciMusteriler.Id = 3;
            this.bciMusteriler.Name = "bciMusteriler";
            this.bciMusteriler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // bciAraclar
            //
            this.bciAraclar.Caption = "Araçlar";
            this.bciAraclar.GroupIndex = 1;
            this.bciAraclar.Id = 4;
            this.bciAraclar.Name = "bciAraclar";
            this.bciAraclar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // bciParcalar
            //
            this.bciParcalar.Caption = "Parça ve Stok";
            this.bciParcalar.GroupIndex = 1;
            this.bciParcalar.Id = 5;
            this.bciParcalar.Name = "bciParcalar";
            this.bciParcalar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // bciPersonel
            //
            this.bciPersonel.Caption = "Personel";
            this.bciPersonel.GroupIndex = 1;
            this.bciPersonel.Id = 6;
            this.bciPersonel.Name = "bciPersonel";
            this.bciPersonel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // bbiYeni
            //
            this.bbiYeni.Caption = "Yeni Kayıt";
            this.bbiYeni.Id = 7;
            this.bbiYeni.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N));
            this.bbiYeni.Name = "bbiYeni";
            this.bbiYeni.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiYeni.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiYeni_ItemClick);
            //
            // bbiYenile
            //
            this.bbiYenile.Caption = "Yenile";
            this.bbiYenile.Id = 8;
            this.bbiYenile.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F5);
            this.bbiYenile.Name = "bbiYenile";
            this.bbiYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiYenile.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiYenile_ItemClick);
            //
            // bbiSifreDegistir
            //
            this.bbiSifreDegistir.Caption = "Şifre Değiştir";
            this.bbiSifreDegistir.Id = 9;
            this.bbiSifreDegistir.Name = "bbiSifreDegistir";
            this.bbiSifreDegistir.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiSifreDegistir.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiSifreDegistir_ItemClick);
            //
            // bbiCikis
            //
            this.bbiCikis.Caption = "Oturumu Kapat";
            this.bbiCikis.Id = 10;
            this.bbiCikis.Name = "bbiCikis";
            this.bbiCikis.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiCikis.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiCikis_ItemClick);
            //
            // bbiHakkinda
            //
            this.bbiHakkinda.Caption = "Hakkında";
            this.bbiHakkinda.Id = 11;
            this.bbiHakkinda.Name = "bbiHakkinda";
            this.bbiHakkinda.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiHakkinda.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiHakkinda_ItemClick);
            //
            // skinGaleri (DevExpress tema seçici)
            //
            this.skinGaleri.Caption = "Tema";
            this.skinGaleri.Id = 12;
            this.skinGaleri.Name = "skinGaleri";
            //
            // skinPaletGaleri (seçili temanın renk paletleri)
            //
            this.skinPaletGaleri.Caption = "Renk Paleti";
            this.skinPaletGaleri.Id = 13;
            this.skinPaletGaleri.Name = "skinPaletGaleri";
            //
            // siKullanici
            //
            this.siKullanici.Caption = "Kullanıcı";
            this.siKullanici.Id = 14;
            this.siKullanici.Name = "siKullanici";
            this.siKullanici.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            //
            // siRol
            //
            this.siRol.Caption = "Rol";
            this.siRol.Id = 15;
            this.siRol.Name = "siRol";
            //
            // siVeritabani
            //
            this.siVeritabani.Caption = "Veritabanı";
            this.siVeritabani.Id = 16;
            this.siVeritabani.Name = "siVeritabani";
            this.siVeritabani.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            //
            // siSaat
            //
            this.siSaat.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.siSaat.Caption = "Saat";
            this.siSaat.Id = 17;
            this.siSaat.Name = "siSaat";
            this.siSaat.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            //
            // rpAnaSayfa
            //
            this.rpAnaSayfa.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.rpgModuller,
            this.rpgIslemler});
            this.rpAnaSayfa.Name = "rpAnaSayfa";
            this.rpAnaSayfa.Text = "Ana Sayfa";
            //
            // rpgModuller
            //
            this.rpgModuller.ItemLinks.Add(this.bciPano);
            this.rpgModuller.ItemLinks.Add(this.bciIsEmirleri);
            this.rpgModuller.ItemLinks.Add(this.bciMusteriler);
            this.rpgModuller.ItemLinks.Add(this.bciAraclar);
            this.rpgModuller.ItemLinks.Add(this.bciParcalar);
            this.rpgModuller.ItemLinks.Add(this.bciPersonel);
            this.rpgModuller.Name = "rpgModuller";
            this.rpgModuller.Text = "Modüller";
            //
            // rpgIslemler
            //
            this.rpgIslemler.ItemLinks.Add(this.bbiYeni);
            this.rpgIslemler.ItemLinks.Add(this.bbiYenile);
            this.rpgIslemler.Name = "rpgIslemler";
            this.rpgIslemler.Text = "İşlemler";
            //
            // rpSistem
            //
            this.rpSistem.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.rpgOturum,
            this.rpgGorunum,
            this.rpgYardim});
            this.rpSistem.Name = "rpSistem";
            this.rpSistem.Text = "Sistem";
            //
            // rpgOturum
            //
            this.rpgOturum.ItemLinks.Add(this.bbiSifreDegistir);
            this.rpgOturum.ItemLinks.Add(this.bbiCikis);
            this.rpgOturum.Name = "rpgOturum";
            this.rpgOturum.Text = "Oturum";
            //
            // rpgGorunum
            //
            this.rpgGorunum.ItemLinks.Add(this.skinGaleri);
            this.rpgGorunum.ItemLinks.Add(this.skinPaletGaleri);
            this.rpgGorunum.Name = "rpgGorunum";
            this.rpgGorunum.Text = "Görünüm";
            //
            // rpgYardim
            //
            this.rpgYardim.ItemLinks.Add(this.bbiHakkinda);
            this.rpgYardim.Name = "rpgYardim";
            this.rpgYardim.Text = "Yardım";
            //
            // ribbonStatusBar
            //
            this.ribbonStatusBar.ItemLinks.Add(this.siKullanici);
            this.ribbonStatusBar.ItemLinks.Add(this.siRol);
            this.ribbonStatusBar.ItemLinks.Add(this.siVeritabani);
            this.ribbonStatusBar.ItemLinks.Add(this.siSaat);
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 776);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(1280, 24);
            //
            // pnlIcerik (modüllerin gösterildiği alan)
            //
            this.pnlIcerik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(0, 158);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(1280, 618);
            this.pnlIcerik.TabIndex = 2;
            //
            // tmrSaat
            //
            this.tmrSaat.Interval = 1000;
            this.tmrSaat.Tick += new System.EventHandler(this.tmrSaat_Tick);
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.MinimumSize = new System.Drawing.Size(1024, 640);
            this.Name = "AnaForm";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "Oto Servis İş Emri Takibi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AnaForm_FormClosing);
            this.Shown += new System.EventHandler(this.AnaForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlIcerik)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.Ribbon.RibbonPage rpAnaSayfa;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgModuller;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgIslemler;
        private DevExpress.XtraBars.Ribbon.RibbonPage rpSistem;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgOturum;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgGorunum;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgYardim;
        private DevExpress.XtraBars.BarCheckItem bciPano;
        private DevExpress.XtraBars.BarCheckItem bciIsEmirleri;
        private DevExpress.XtraBars.BarCheckItem bciMusteriler;
        private DevExpress.XtraBars.BarCheckItem bciAraclar;
        private DevExpress.XtraBars.BarCheckItem bciParcalar;
        private DevExpress.XtraBars.BarCheckItem bciPersonel;
        private DevExpress.XtraBars.BarButtonItem bbiYeni;
        private DevExpress.XtraBars.BarButtonItem bbiYenile;
        private DevExpress.XtraBars.BarButtonItem bbiSifreDegistir;
        private DevExpress.XtraBars.BarButtonItem bbiCikis;
        private DevExpress.XtraBars.BarButtonItem bbiHakkinda;
        private DevExpress.XtraBars.SkinRibbonGalleryBarItem skinGaleri;
        private DevExpress.XtraBars.SkinPaletteRibbonGalleryBarItem skinPaletGaleri;
        private DevExpress.XtraBars.BarStaticItem siKullanici;
        private DevExpress.XtraBars.BarStaticItem siRol;
        private DevExpress.XtraBars.BarStaticItem siVeritabani;
        private DevExpress.XtraBars.BarStaticItem siSaat;
        private DevExpress.XtraEditors.PanelControl pnlIcerik;
        private System.Windows.Forms.Timer tmrSaat;
    }
}
