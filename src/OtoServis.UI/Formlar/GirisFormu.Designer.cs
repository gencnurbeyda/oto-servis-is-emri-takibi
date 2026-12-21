#nullable disable

namespace OtoServis.UI.Formlar
{
    partial class GirisFormu
    {
        /// <summary>Formun bileşenlerini tutan kap (Dispose sırasında hepsi birlikte serbest bırakılır).</summary>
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

        /// <summary>
        /// Tasarımcı (Designer) desteği için gerekli metot.
        /// Bu metot Visual Studio'nun form tasarımcısı tarafından okunur; içinde döngü/lambda kullanılmaz.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlMarka = new DevExpress.XtraEditors.PanelControl();
            this.lblAlt = new DevExpress.XtraEditors.LabelControl();
            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblMarka = new DevExpress.XtraEditors.LabelControl();
            this.picLogo = new DevExpress.XtraEditors.PictureEdit();
            this.lblHosgeldin = new DevExpress.XtraEditors.LabelControl();
            this.lblYonerge = new DevExpress.XtraEditors.LabelControl();
            this.lblKullanici = new DevExpress.XtraEditors.LabelControl();
            this.txtKullanici = new DevExpress.XtraEditors.TextEdit();
            this.lblSifre = new DevExpress.XtraEditors.LabelControl();
            this.txtSifre = new DevExpress.XtraEditors.TextEdit();
            this.chkSifreGoster = new DevExpress.XtraEditors.CheckEdit();
            this.lblCapsLock = new DevExpress.XtraEditors.LabelControl();
            this.lblHata = new DevExpress.XtraEditors.LabelControl();
            this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
            this.prgBekleme = new DevExpress.XtraEditors.MarqueeProgressBarControl();
            this.lblDurum = new DevExpress.XtraEditors.LabelControl();
            this.lnkTekrar = new DevExpress.XtraEditors.HyperlinkLabelControl();
            this.lnkAyarlar = new DevExpress.XtraEditors.HyperlinkLabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.pnlMarka)).BeginInit();
            this.pnlMarka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullanici.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkSifreGoster.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgBekleme.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // pnlMarka (soldaki renkli tanıtım paneli)
            //
            this.pnlMarka.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.pnlMarka.Appearance.Options.UseBackColor = true;
            this.pnlMarka.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlMarka.Controls.Add(this.lblAlt);
            this.pnlMarka.Controls.Add(this.lblAciklama);
            this.pnlMarka.Controls.Add(this.lblAltBaslik);
            this.pnlMarka.Controls.Add(this.lblMarka);
            this.pnlMarka.Controls.Add(this.picLogo);
            this.pnlMarka.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMarka.Location = new System.Drawing.Point(0, 0);
            this.pnlMarka.LookAndFeel.UseDefaultLookAndFeel = false;
            this.pnlMarka.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.pnlMarka.Name = "pnlMarka";
            this.pnlMarka.Size = new System.Drawing.Size(340, 480);
            this.pnlMarka.TabIndex = 0;
            //
            // picLogo
            //
            this.picLogo.Location = new System.Drawing.Point(36, 96);
            this.picLogo.Name = "picLogo";
            this.picLogo.Properties.AllowFocused = false;
            this.picLogo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Properties.Appearance.Options.UseBackColor = true;
            this.picLogo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.picLogo.Properties.ShowMenu = false;
            this.picLogo.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.picLogo.Size = new System.Drawing.Size(88, 88);
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            //
            // lblMarka
            //
            this.lblMarka.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 26F, System.Drawing.FontStyle.Bold);
            this.lblMarka.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblMarka.Appearance.Options.UseFont = true;
            this.lblMarka.Appearance.Options.UseForeColor = true;
            this.lblMarka.Location = new System.Drawing.Point(36, 196);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(180, 47);
            this.lblMarka.TabIndex = 1;
            this.lblMarka.Text = "Oto Servis";
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblAltBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblAltBaslik.Appearance.Options.UseFont = true;
            this.lblAltBaslik.Appearance.Options.UseForeColor = true;
            this.lblAltBaslik.Location = new System.Drawing.Point(38, 250);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(170, 23);
            this.lblAltBaslik.TabIndex = 2;
            this.lblAltBaslik.Text = "İş Emri Takip Sistemi";
            //
            // lblAciklama
            //
            this.lblAciklama.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.lblAciklama.Appearance.Options.UseFont = true;
            this.lblAciklama.Appearance.Options.UseForeColor = true;
            this.lblAciklama.Appearance.Options.UseTextOptions = true;
            this.lblAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblAciklama.Location = new System.Drawing.Point(38, 296);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(266, 38);
            this.lblAciklama.TabIndex = 3;
            this.lblAciklama.Text = "Araç kabulünden teslimata kadar tüm servis süreçleri tek ekranda.";
            //
            // lblAlt
            //
            this.lblAlt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblAlt.Appearance.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAlt.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(197)))), ((int)(((byte)(253)))));
            this.lblAlt.Appearance.Options.UseFont = true;
            this.lblAlt.Appearance.Options.UseForeColor = true;
            this.lblAlt.Location = new System.Drawing.Point(38, 440);
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.Size = new System.Drawing.Size(230, 13);
            this.lblAlt.TabIndex = 4;
            this.lblAlt.Text = "YMH219 Nesne Tabanlı Programlama · Dönem Projesi";
            //
            // lblHosgeldin
            //
            this.lblHosgeldin.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.Appearance.Options.UseFont = true;
            this.lblHosgeldin.Location = new System.Drawing.Point(400, 62);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(170, 37);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "Hoş geldiniz";
            //
            // lblYonerge
            //
            this.lblYonerge.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblYonerge.Appearance.Options.UseForeColor = true;
            this.lblYonerge.Location = new System.Drawing.Point(402, 106);
            this.lblYonerge.Name = "lblYonerge";
            this.lblYonerge.Size = new System.Drawing.Size(220, 13);
            this.lblYonerge.TabIndex = 2;
            this.lblYonerge.Text = "Devam etmek için hesabınızla giriş yapın.";
            //
            // lblKullanici
            //
            this.lblKullanici.Location = new System.Drawing.Point(402, 152);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(70, 13);
            this.lblKullanici.TabIndex = 3;
            this.lblKullanici.Text = "Kullanıcı adı";
            //
            // txtKullanici
            //
            this.txtKullanici.Location = new System.Drawing.Point(400, 172);
            this.txtKullanici.Name = "txtKullanici";
            this.txtKullanici.Properties.Appearance.FontSizeDelta = 2;
            this.txtKullanici.Properties.Appearance.Options.UseFont = true;
            this.txtKullanici.Properties.MaxLength = 30;
            this.txtKullanici.Properties.NullValuePrompt = "örnek: zeynep";
            this.txtKullanici.Size = new System.Drawing.Size(360, 26);
            this.txtKullanici.TabIndex = 4;
            //
            // lblSifre
            //
            this.lblSifre.Location = new System.Drawing.Point(402, 214);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(30, 13);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            this.txtSifre.Location = new System.Drawing.Point(400, 234);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Properties.Appearance.FontSizeDelta = 2;
            this.txtSifre.Properties.Appearance.Options.UseFont = true;
            this.txtSifre.Properties.MaxLength = 100;
            this.txtSifre.Properties.UseSystemPasswordChar = true;
            this.txtSifre.Size = new System.Drawing.Size(360, 26);
            this.txtSifre.TabIndex = 6;
            this.txtSifre.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSifre_KeyUp);
            //
            // chkSifreGoster
            //
            this.chkSifreGoster.Location = new System.Drawing.Point(400, 270);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Properties.Caption = "Şifreyi göster";
            this.chkSifreGoster.Size = new System.Drawing.Size(120, 20);
            this.chkSifreGoster.TabIndex = 7;
            this.chkSifreGoster.TabStop = false;
            this.chkSifreGoster.CheckedChanged += new System.EventHandler(this.chkSifreGoster_CheckedChanged);
            //
            // lblCapsLock
            //
            this.lblCapsLock.Appearance.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblCapsLock.Appearance.Options.UseForeColor = true;
            this.lblCapsLock.Location = new System.Drawing.Point(650, 273);
            this.lblCapsLock.Name = "lblCapsLock";
            this.lblCapsLock.Size = new System.Drawing.Size(100, 13);
            this.lblCapsLock.TabIndex = 8;
            this.lblCapsLock.Text = "Caps Lock açık";
            this.lblCapsLock.Visible = false;
            //
            // lblHata (hatalı girişte kırmızı mesaj)
            //
            this.lblHata.Appearance.ForeColor = System.Drawing.Color.Firebrick;
            this.lblHata.Appearance.Options.UseForeColor = true;
            this.lblHata.Appearance.Options.UseTextOptions = true;
            this.lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblHata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblHata.Location = new System.Drawing.Point(402, 298);
            this.lblHata.Name = "lblHata";
            this.lblHata.Size = new System.Drawing.Size(358, 32);
            this.lblHata.TabIndex = 9;
            //
            // btnGiris
            //
            this.btnGiris.Appearance.FontSizeDelta = 2;
            this.btnGiris.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.btnGiris.Appearance.Options.UseFont = true;
            this.btnGiris.Location = new System.Drawing.Point(400, 336);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(360, 40);
            this.btnGiris.TabIndex = 10;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            //
            // prgBekleme
            //
            this.prgBekleme.EditValue = 0;
            this.prgBekleme.Location = new System.Drawing.Point(400, 390);
            this.prgBekleme.Name = "prgBekleme";
            this.prgBekleme.Size = new System.Drawing.Size(360, 6);
            this.prgBekleme.TabIndex = 11;
            this.prgBekleme.Visible = false;
            //
            // lblDurum
            //
            this.lblDurum.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDurum.Appearance.Options.UseForeColor = true;
            this.lblDurum.Location = new System.Drawing.Point(402, 440);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(150, 13);
            this.lblDurum.TabIndex = 12;
            this.lblDurum.Text = "Veritabanına bağlanılıyor...";
            //
            // lnkTekrar
            //
            this.lnkTekrar.Location = new System.Drawing.Point(690, 440);
            this.lnkTekrar.Name = "lnkTekrar";
            this.lnkTekrar.Size = new System.Drawing.Size(60, 13);
            this.lnkTekrar.TabIndex = 13;
            this.lnkTekrar.Text = "<href>Tekrar dene</href>";
            this.lnkTekrar.Visible = false;
            this.lnkTekrar.HyperlinkClick += new DevExpress.Utils.HyperlinkClickEventHandler(this.lnkTekrar_HyperlinkClick);
            // 
            // lnkAyarlar
            // 
            this.lnkAyarlar.Location = new System.Drawing.Point(402, 458);
            this.lnkAyarlar.Name = "lnkAyarlar";
            this.lnkAyarlar.Size = new System.Drawing.Size(100, 13);
            this.lnkAyarlar.TabIndex = 14;
            this.lnkAyarlar.Text = "<href>Bağlantı ayarları...</href>";
            this.lnkAyarlar.HyperlinkClick += new DevExpress.Utils.HyperlinkClickEventHandler(this.lnkAyarlar_HyperlinkClick);
            //
            // GirisFormu
            //
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.Add(this.lnkAyarlar);
            this.Controls.Add(this.lnkTekrar);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.prgBekleme);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.lblHata);
            this.Controls.Add(this.lblCapsLock);
            this.Controls.Add(this.chkSifreGoster);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtKullanici);
            this.Controls.Add(this.lblKullanici);
            this.Controls.Add(this.lblYonerge);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.pnlMarka);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GirisFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oto Servis İş Emri Takibi — Giriş";
            this.Shown += new System.EventHandler(this.GirisFormu_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.pnlMarka)).EndInit();
            this.pnlMarka.ResumeLayout(false);
            this.pnlMarka.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullanici.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkSifreGoster.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgBekleme.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlMarka;
        private DevExpress.XtraEditors.PictureEdit picLogo;
        private DevExpress.XtraEditors.LabelControl lblMarka;
        private DevExpress.XtraEditors.LabelControl lblAltBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.LabelControl lblAlt;
        private DevExpress.XtraEditors.LabelControl lblHosgeldin;
        private DevExpress.XtraEditors.LabelControl lblYonerge;
        private DevExpress.XtraEditors.LabelControl lblKullanici;
        private DevExpress.XtraEditors.TextEdit txtKullanici;
        private DevExpress.XtraEditors.LabelControl lblSifre;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.CheckEdit chkSifreGoster;
        private DevExpress.XtraEditors.LabelControl lblCapsLock;
        private DevExpress.XtraEditors.LabelControl lblHata;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        private DevExpress.XtraEditors.MarqueeProgressBarControl prgBekleme;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.HyperlinkLabelControl lnkTekrar;
        private DevExpress.XtraEditors.HyperlinkLabelControl lnkAyarlar;
    }
}
