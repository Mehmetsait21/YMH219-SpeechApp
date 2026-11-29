namespace SpeechApp
{
    partial class Form1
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
            lblAktif = new Label();
            grpTts = new GroupBox();
            rtbOkunacak = new RichTextBox();
            lblSes = new Label();
            cmbSes = new ComboBox();
            lblHiz = new Label();
            trkHiz = new TrackBar();
            btnOku = new Button();
            btnDuraklat = new Button();
            btnDurdurTts = new Button();
            btnTemizleTts = new Button();
            btnTtsKaydet = new Button();
            grpStt = new GroupBox();
            lblDil = new Label();
            cmbDil = new ComboBox();
            btnDinle = new Button();
            btnDinlemeDurdur = new Button();
            btnTemizleStt = new Button();
            btnSttKaydet = new Button();
            lblMikrofon = new Label();
            rtbTaninan = new RichTextBox();
            statusStrip1 = new StatusStrip();
            lblBilgi = new ToolStripStatusLabel();
            grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkHiz).BeginInit();
            grpStt.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblAktif
            // 
            lblAktif.AutoSize = true;
            lblAktif.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAktif.ForeColor = Color.Gray;
            lblAktif.Location = new Point(12, 12);
            lblAktif.Name = "lblAktif";
            lblAktif.Text = "Aktif işlem: Yok (hazır)";
            // 
            // grpTts
            // 
            grpTts.Controls.Add(rtbOkunacak);
            grpTts.Controls.Add(lblSes);
            grpTts.Controls.Add(cmbSes);
            grpTts.Controls.Add(lblHiz);
            grpTts.Controls.Add(trkHiz);
            grpTts.Controls.Add(btnOku);
            grpTts.Controls.Add(btnDuraklat);
            grpTts.Controls.Add(btnDurdurTts);
            grpTts.Controls.Add(btnTemizleTts);
            grpTts.Controls.Add(btnTtsKaydet);
            grpTts.Location = new Point(12, 45);
            grpTts.Name = "grpTts";
            grpTts.Size = new Size(430, 505);
            grpTts.TabIndex = 0;
            grpTts.TabStop = false;
            grpTts.Text = "Metinden Sese (Text-to-Speech)";
            // 
            // rtbOkunacak
            // 
            rtbOkunacak.Font = new Font("Segoe UI", 11F);
            rtbOkunacak.Location = new Point(12, 25);
            rtbOkunacak.Name = "rtbOkunacak";
            rtbOkunacak.Size = new Size(406, 280);
            rtbOkunacak.TabIndex = 0;
            rtbOkunacak.Text = "Merhaba! Bu metin, Nesne Tabanlı Programlama dersi için hazırlanan uygulama tarafından sesli olarak okunmaktadır.";
            // 
            // lblSes
            // 
            lblSes.AutoSize = true;
            lblSes.Location = new Point(12, 318);
            lblSes.Name = "lblSes";
            lblSes.Text = "Ses:";
            // 
            // cmbSes
            // 
            cmbSes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSes.Location = new Point(70, 315);
            cmbSes.Name = "cmbSes";
            cmbSes.Size = new Size(348, 23);
            cmbSes.TabIndex = 1;
            // 
            // lblHiz
            // 
            lblHiz.AutoSize = true;
            lblHiz.Location = new Point(12, 358);
            lblHiz.Name = "lblHiz";
            lblHiz.Text = "Hız: 0";
            // 
            // trkHiz
            // 
            trkHiz.Location = new Point(70, 350);
            trkHiz.Maximum = 10;
            trkHiz.Minimum = -10;
            trkHiz.Name = "trkHiz";
            trkHiz.Size = new Size(348, 45);
            trkHiz.TabIndex = 2;
            trkHiz.TickFrequency = 2;
            // 
            // btnOku
            // 
            btnOku.Location = new Point(12, 405);
            btnOku.Name = "btnOku";
            btnOku.Size = new Size(95, 32);
            btnOku.TabIndex = 3;
            btnOku.Text = "▶ Oku";
            btnOku.UseVisualStyleBackColor = true;
            // 
            // btnDuraklat
            // 
            btnDuraklat.Location = new Point(113, 405);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(100, 32);
            btnDuraklat.TabIndex = 4;
            btnDuraklat.Text = "|| Duraklat";
            btnDuraklat.UseVisualStyleBackColor = true;
            // 
            // btnDurdurTts
            // 
            btnDurdurTts.Location = new Point(219, 405);
            btnDurdurTts.Name = "btnDurdurTts";
            btnDurdurTts.Size = new Size(95, 32);
            btnDurdurTts.TabIndex = 5;
            btnDurdurTts.Text = "■ Durdur";
            btnDurdurTts.UseVisualStyleBackColor = true;
            // 
            // btnTemizleTts
            // 
            btnTemizleTts.Location = new Point(320, 405);
            btnTemizleTts.Name = "btnTemizleTts";
            btnTemizleTts.Size = new Size(98, 32);
            btnTemizleTts.TabIndex = 6;
            btnTemizleTts.Text = "Temizle";
            btnTemizleTts.UseVisualStyleBackColor = true;
            // 
            // btnTtsKaydet
            // 
            btnTtsKaydet.Location = new Point(12, 448);
            btnTtsKaydet.Name = "btnTtsKaydet";
            btnTtsKaydet.Size = new Size(160, 30);
            btnTtsKaydet.TabIndex = 7;
            btnTtsKaydet.Text = "Metni .txt Kaydet";
            btnTtsKaydet.UseVisualStyleBackColor = true;
            // 
            // grpStt
            // 
            grpStt.Controls.Add(lblDil);
            grpStt.Controls.Add(cmbDil);
            grpStt.Controls.Add(btnDinle);
            grpStt.Controls.Add(btnDinlemeDurdur);
            grpStt.Controls.Add(btnTemizleStt);
            grpStt.Controls.Add(btnSttKaydet);
            grpStt.Controls.Add(lblMikrofon);
            grpStt.Controls.Add(rtbTaninan);
            grpStt.Location = new Point(458, 45);
            grpStt.Name = "grpStt";
            grpStt.Size = new Size(430, 505);
            grpStt.TabIndex = 1;
            grpStt.TabStop = false;
            grpStt.Text = "Sesten Metne (Speech-to-Text)";
            // 
            // lblDil
            // 
            lblDil.AutoSize = true;
            lblDil.Location = new Point(12, 28);
            lblDil.Name = "lblDil";
            lblDil.Text = "Dil:";
            // 
            // cmbDil
            // 
            cmbDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDil.Location = new Point(70, 25);
            cmbDil.Name = "cmbDil";
            cmbDil.Size = new Size(348, 23);
            cmbDil.TabIndex = 0;
            // 
            // btnDinle
            // 
            btnDinle.Location = new Point(12, 60);
            btnDinle.Name = "btnDinle";
            btnDinle.Size = new Size(140, 32);
            btnDinle.TabIndex = 1;
            btnDinle.Text = "● Dinlemeyi Başlat";
            btnDinle.UseVisualStyleBackColor = true;
            // 
            // btnDinlemeDurdur
            // 
            btnDinlemeDurdur.Location = new Point(158, 60);
            btnDinlemeDurdur.Name = "btnDinlemeDurdur";
            btnDinlemeDurdur.Size = new Size(90, 32);
            btnDinlemeDurdur.TabIndex = 2;
            btnDinlemeDurdur.Text = "■ Durdur";
            btnDinlemeDurdur.UseVisualStyleBackColor = true;
            // 
            // btnTemizleStt
            // 
            btnTemizleStt.Location = new Point(254, 60);
            btnTemizleStt.Name = "btnTemizleStt";
            btnTemizleStt.Size = new Size(80, 32);
            btnTemizleStt.TabIndex = 3;
            btnTemizleStt.Text = "Temizle";
            btnTemizleStt.UseVisualStyleBackColor = true;
            // 
            // btnSttKaydet
            // 
            btnSttKaydet.Location = new Point(340, 60);
            btnSttKaydet.Name = "btnSttKaydet";
            btnSttKaydet.Size = new Size(78, 32);
            btnSttKaydet.TabIndex = 4;
            btnSttKaydet.Text = "Kaydet";
            btnSttKaydet.UseVisualStyleBackColor = true;
            // 
            // lblMikrofon
            // 
            lblMikrofon.AutoSize = true;
            lblMikrofon.ForeColor = Color.DimGray;
            lblMikrofon.Location = new Point(12, 102);
            lblMikrofon.Name = "lblMikrofon";
            lblMikrofon.Text = "Mikrofon: beklemede";
            // 
            // rtbTaninan
            // 
            rtbTaninan.BackColor = Color.White;
            rtbTaninan.Font = new Font("Segoe UI", 10.5F);
            rtbTaninan.Location = new Point(12, 125);
            rtbTaninan.Name = "rtbTaninan";
            rtbTaninan.ReadOnly = true;
            rtbTaninan.Size = new Size(406, 365);
            rtbTaninan.TabIndex = 5;
            rtbTaninan.Text = "";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblBilgi });
            statusStrip1.Location = new Point(0, 578);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(900, 22);
            statusStrip1.TabIndex = 2;
            // 
            // lblBilgi
            // 
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Text = "TTS: System.Speech   |   STT: Windows.Media.SpeechRecognition";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(lblAktif);
            Controls.Add(grpTts);
            Controls.Add(grpStt);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Speech-to-Text / Text-to-Speech";
            grpTts.ResumeLayout(false);
            grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkHiz).EndInit();
            grpStt.ResumeLayout(false);
            grpStt.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAktif;
        private GroupBox grpTts;
        private RichTextBox rtbOkunacak;
        private Label lblSes;
        private ComboBox cmbSes;
        private Label lblHiz;
        private TrackBar trkHiz;
        private Button btnOku;
        private Button btnDuraklat;
        private Button btnDurdurTts;
        private Button btnTemizleTts;
        private Button btnTtsKaydet;
        private GroupBox grpStt;
        private Label lblDil;
        private ComboBox cmbDil;
        private Button btnDinle;
        private Button btnDinlemeDurdur;
        private Button btnTemizleStt;
        private Button btnSttKaydet;
        private Label lblMikrofon;
        private RichTextBox rtbTaninan;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblBilgi;
    }
}