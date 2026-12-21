#nullable disable

namespace OtoServis.UI.Formlar
{
    partial class IlkKurulumFormu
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
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblBilgi = new DevExpress.XtraEditors.LabelControl();
            this.lblAd = new DevExpress.XtraEditors.LabelControl();
            this.txtAd = new DevExpress.XtraEditors.TextEdit();
            this.lblSoyad = new DevExpress.XtraEditors.LabelControl();
            this.txtSoyad = new DevExpress.XtraEditors.TextEdit();
            this.lblTelefon = new DevExpress.XtraEditors.LabelControl();
            this.txtTelefon = new DevExpress.XtraEditors.TextEdit();
            this.lblEposta = new DevExpress.XtraEditors.LabelControl();
            this.txtEposta = new DevExpress.XtraEditors.TextEdit();
            this.lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
            this.txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            this.lblSifre = new DevExpress.XtraEditors.LabelControl();
            this.txtSifre = new DevExpress.XtraEditors.TextEdit();
            this.lblSifreTekrar = new DevExpress.XtraEditors.LabelControl();
            this.txtSifreTekrar = new DevExpress.XtraEditors.TextEdit();
            this.lblSifreKurali = new DevExpress.XtraEditors.LabelControl();
            this.chkDemo = new DevExpress.XtraEditors.CheckEdit();
            this.lblDemoBilgi = new DevExpress.XtraEditors.LabelControl();
            this.prgBekleme = new DevExpress.XtraEditors.MarqueeProgressBarControl();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            this.btnTamamla = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEposta.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifreTekrar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDemo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgBekleme.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Location = new System.Drawing.Point(30, 22);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(130, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "İlk Kurulum";
            //
            // lblBilgi
            //
            this.lblBilgi.Appearance.ForeColor = System.Drawing.Color.DimGray;
            this.lblBilgi.Appearance.Options.UseForeColor = true;
            this.lblBilgi.Appearance.Options.UseTextOptions = true;
            this.lblBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBilgi.Location = new System.Drawing.Point(32, 62);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(496, 46);
            this.lblBilgi.TabIndex = 1;
            this.lblBilgi.Text = "Sistemde henüz kullanıcı yok. Programı yönetecek ilk hesabı oluşturun. Bu hesap \"Yönetici\" yetkisiyle açılır; diğer personeli daha sonra bu hesapla ekleyebilirsiniz.";
            //
            // lblAd
            //
            this.lblAd.Location = new System.Drawing.Point(32, 122);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(14, 13);
            this.lblAd.TabIndex = 2;
            this.lblAd.Text = "Ad";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(30, 141);
            this.txtAd.Name = "txtAd";
            this.txtAd.Properties.MaxLength = 50;
            this.txtAd.Size = new System.Drawing.Size(240, 20);
            this.txtAd.TabIndex = 0;
            //
            // lblSoyad
            //
            this.lblSoyad.Location = new System.Drawing.Point(292, 122);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(30, 13);
            this.lblSoyad.TabIndex = 3;
            this.lblSoyad.Text = "Soyad";
            //
            // txtSoyad
            //
            this.txtSoyad.Location = new System.Drawing.Point(290, 141);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Properties.MaxLength = 50;
            this.txtSoyad.Size = new System.Drawing.Size(240, 20);
            this.txtSoyad.TabIndex = 1;
            //
            // lblTelefon
            //
            this.lblTelefon.Location = new System.Drawing.Point(32, 180);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(38, 13);
            this.lblTelefon.TabIndex = 4;
            this.lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            this.txtTelefon.Location = new System.Drawing.Point(30, 199);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Properties.MaxLength = 20;
            this.txtTelefon.Properties.NullValuePrompt = "05XX XXX XX XX";
            this.txtTelefon.Size = new System.Drawing.Size(240, 20);
            this.txtTelefon.TabIndex = 2;
            //
            // lblEposta
            //
            this.lblEposta.Location = new System.Drawing.Point(292, 180);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(110, 13);
            this.lblEposta.TabIndex = 5;
            this.lblEposta.Text = "E-posta (isteğe bağlı)";
            //
            // txtEposta
            //
            this.txtEposta.Location = new System.Drawing.Point(290, 199);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Properties.MaxLength = 100;
            this.txtEposta.Size = new System.Drawing.Size(240, 20);
            this.txtEposta.TabIndex = 3;
            //
            // lblKullaniciAdi
            //
            this.lblKullaniciAdi.Location = new System.Drawing.Point(32, 238);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(60, 13);
            this.lblKullaniciAdi.TabIndex = 6;
            this.lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            this.txtKullaniciAdi.Location = new System.Drawing.Point(30, 257);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Properties.MaxLength = 30;
            this.txtKullaniciAdi.Properties.NullValuePrompt = "örnek: yonetici";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(240, 20);
            this.txtKullaniciAdi.TabIndex = 4;
            //
            // lblSifre
            //
            this.lblSifre.Location = new System.Drawing.Point(32, 296);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(24, 13);
            this.lblSifre.TabIndex = 7;
            this.lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            this.txtSifre.Location = new System.Drawing.Point(30, 315);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Properties.MaxLength = 100;
            this.txtSifre.Properties.UseSystemPasswordChar = true;
            this.txtSifre.Size = new System.Drawing.Size(240, 20);
            this.txtSifre.TabIndex = 5;
            //
            // lblSifreTekrar
            //
            this.lblSifreTekrar.Location = new System.Drawing.Point(292, 296);
            this.lblSifreTekrar.Name = "lblSifreTekrar";
            this.lblSifreTekrar.Size = new System.Drawing.Size(70, 13);
            this.lblSifreTekrar.TabIndex = 8;
            this.lblSifreTekrar.Text = "Şifre (tekrar)";
            //
            // txtSifreTekrar
            //
            this.txtSifreTekrar.Location = new System.Drawing.Point(290, 315);
            this.txtSifreTekrar.Name = "txtSifreTekrar";
            this.txtSifreTekrar.Properties.MaxLength = 100;
            this.txtSifreTekrar.Properties.UseSystemPasswordChar = true;
            this.txtSifreTekrar.Size = new System.Drawing.Size(240, 20);
            this.txtSifreTekrar.TabIndex = 6;
            //
            // lblSifreKurali
            //
            this.lblSifreKurali.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblSifreKurali.Appearance.Options.UseForeColor = true;
            this.lblSifreKurali.Location = new System.Drawing.Point(32, 342);
            this.lblSifreKurali.Name = "lblSifreKurali";
            this.lblSifreKurali.Size = new System.Drawing.Size(280, 13);
            this.lblSifreKurali.TabIndex = 9;
            this.lblSifreKurali.Text = "En az 6 karakter; en az bir harf ve bir rakam içermelidir.";
            //
            // chkDemo
            //
            this.chkDemo.EditValue = true;
            this.chkDemo.Location = new System.Drawing.Point(30, 378);
            this.chkDemo.Name = "chkDemo";
            this.chkDemo.Properties.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.chkDemo.Properties.Appearance.Options.UseFont = true;
            this.chkDemo.Properties.Caption = "Örnek verileri yükle (müşteri, araç, parça ve iş emirleri)";
            this.chkDemo.Size = new System.Drawing.Size(400, 20);
            this.chkDemo.TabIndex = 7;
            //
            // lblDemoBilgi
            //
            this.lblDemoBilgi.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDemoBilgi.Appearance.Options.UseForeColor = true;
            this.lblDemoBilgi.Appearance.Options.UseTextOptions = true;
            this.lblDemoBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblDemoBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDemoBilgi.Location = new System.Drawing.Point(52, 402);
            this.lblDemoBilgi.Name = "lblDemoBilgi";
            this.lblDemoBilgi.Size = new System.Drawing.Size(476, 32);
            this.lblDemoBilgi.TabIndex = 10;
            this.lblDemoBilgi.Text = "Demo personel hesapları (zeynep, hasan, emre, murat) da oluşturulur. Bu hesapların şifresi yukarıda belirlediğiniz şifreyle aynıdır.";
            //
            // prgBekleme
            //
            this.prgBekleme.EditValue = 0;
            this.prgBekleme.Location = new System.Drawing.Point(30, 470);
            this.prgBekleme.Name = "prgBekleme";
            this.prgBekleme.Size = new System.Drawing.Size(200, 6);
            this.prgBekleme.TabIndex = 11;
            this.prgBekleme.Visible = false;
            //
            // btnIptal
            //
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(274, 456);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(100, 34);
            this.btnIptal.TabIndex = 9;
            this.btnIptal.Text = "Vazgeç";
            //
            // btnTamamla
            //
            this.btnTamamla.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.btnTamamla.Appearance.Options.UseFont = true;
            this.btnTamamla.Location = new System.Drawing.Point(384, 456);
            this.btnTamamla.Name = "btnTamamla";
            this.btnTamamla.Size = new System.Drawing.Size(146, 34);
            this.btnTamamla.TabIndex = 8;
            this.btnTamamla.Text = "Kurulumu Tamamla";
            this.btnTamamla.Click += new System.EventHandler(this.btnTamamla_Click);
            //
            // IlkKurulumFormu
            //
            this.AcceptButton = this.btnTamamla;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(560, 512);
            this.Controls.Add(this.btnTamamla);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.prgBekleme);
            this.Controls.Add(this.lblDemoBilgi);
            this.Controls.Add(this.chkDemo);
            this.Controls.Add(this.lblSifreKurali);
            this.Controls.Add(this.txtSifreTekrar);
            this.Controls.Add(this.lblSifreTekrar);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtKullaniciAdi);
            this.Controls.Add(this.lblKullaniciAdi);
            this.Controls.Add(this.txtEposta);
            this.Controls.Add(this.lblEposta);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IlkKurulumFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Oto Servis — İlk Kurulum";
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEposta.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifreTekrar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDemo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgBekleme.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lblSoyad;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.LabelControl lblTelefon;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.LabelControl lblEposta;
        private DevExpress.XtraEditors.TextEdit txtEposta;
        private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
        private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
        private DevExpress.XtraEditors.LabelControl lblSifre;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.LabelControl lblSifreTekrar;
        private DevExpress.XtraEditors.TextEdit txtSifreTekrar;
        private DevExpress.XtraEditors.LabelControl lblSifreKurali;
        private DevExpress.XtraEditors.CheckEdit chkDemo;
        private DevExpress.XtraEditors.LabelControl lblDemoBilgi;
        private DevExpress.XtraEditors.MarqueeProgressBarControl prgBekleme;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraEditors.SimpleButton btnTamamla;
    }
}
