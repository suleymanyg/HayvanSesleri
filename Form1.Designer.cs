namespace Soru2_HayvanSesleri
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.lstHayvan = new System.Windows.Forms.ListBox();
            this.btnKayit = new System.Windows.Forms.Button();
            this.btnCal = new System.Windows.Forms.Button();
            this.lstGecmis = new System.Windows.Forms.ListBox();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // cmbTur
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Location = new System.Drawing.Point(20, 90);
            this.cmbTur.Size = new System.Drawing.Size(100, 23);
            this.cmbTur.TabIndex = 0;
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // txtAd
            this.txtAd.Name = "txtAd";
            this.txtAd.Location = new System.Drawing.Point(130, 90);
            this.txtAd.Size = new System.Drawing.Size(140, 23);
            this.txtAd.TabIndex = 1;
            this.txtAd.PlaceholderText = "Hayvan adı";
            // btnEkle
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Location = new System.Drawing.Point(280, 88);
            this.btnEkle.Size = new System.Drawing.Size(100, 30);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.Ekle);
            // lstHayvan
            this.lstHayvan.Name = "lstHayvan";
            this.lstHayvan.Location = new System.Drawing.Point(20, 130);
            this.lstHayvan.Size = new System.Drawing.Size(360, 110);
            this.lstHayvan.TabIndex = 3;
            // btnKayit
            this.btnKayit.Name = "btnKayit";
            this.btnKayit.Location = new System.Drawing.Point(20, 250);
            this.btnKayit.Size = new System.Drawing.Size(175, 35);
            this.btnKayit.TabIndex = 4;
            this.btnKayit.Text = "Ses Kaydı Seç (.wav)";
            this.btnKayit.Click += new System.EventHandler(this.KayitSec);
            // btnCal
            this.btnCal.Name = "btnCal";
            this.btnCal.Location = new System.Drawing.Point(205, 250);
            this.btnCal.Size = new System.Drawing.Size(175, 35);
            this.btnCal.TabIndex = 5;
            this.btnCal.Text = "Ses Çıkar / Çal";
            this.btnCal.Click += new System.EventHandler(this.Cal);
            // lstGecmis
            this.lstGecmis.Name = "lstGecmis";
            this.lstGecmis.Location = new System.Drawing.Point(20, 300);
            this.lstGecmis.Size = new System.Drawing.Size(360, 130);
            this.lstGecmis.TabIndex = 6;
            this.cmbTur.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstHayvan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstHayvan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnKayit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnKayit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayit.FlatAppearance.BorderSize = 0;
            this.btnKayit.BackColor = System.Drawing.Color.FromArgb(94, 60, 153);
            this.btnKayit.ForeColor = System.Drawing.Color.White;
            this.btnKayit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKayit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCal.FlatAppearance.BorderSize = 0;
            this.btnCal.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnCal.ForeColor = System.Drawing.Color.White;
            this.btnCal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstGecmis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstGecmis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblBaslik
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(400, 70);
            this.lblBaslik.Text = "🐶 Hayvan Sesleri 🦆";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(94, 60, 153);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            // Form1
            this.BackColor = System.Drawing.Color.FromArgb(241, 244, 249);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 450);
            this.Controls.Add(this.cmbTur);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.lstHayvan);
            this.Controls.Add(this.btnKayit);
            this.Controls.Add(this.btnCal);
            this.Controls.Add(this.lstGecmis);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hayvan Sesleri";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.ListBox lstHayvan;
        private System.Windows.Forms.Button btnKayit;
        private System.Windows.Forms.Button btnCal;
        private System.Windows.Forms.ListBox lstGecmis;
    }
}
