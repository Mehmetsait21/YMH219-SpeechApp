using Windows.Globalization;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private MetinOkuyucu? okuyucu;
        private readonly SesTanima tanima = new SesTanima();
        private string mikrofonUyarisi = "";

        // ComboBox'ta dili göstermek için yardımcı sınıf
        private sealed class DilSecenegi
        {
            public Language Dil { get; }
            public DilSecenegi(Language dil) => Dil = dil;
            public override string ToString() => $"{Dil.DisplayName} ({Dil.LanguageTag})";
        }

        public Form1()
        {
            InitializeComponent();

            OkuyucuyuHazirla();
            DilleriYukle();

            // Konuşma tanıma olayları (arka plandan gelir)
            tanima.MetinTanindi += metin => UIGuncelle(() => TaninanEkle(metin));
            tanima.DinlemeBitti += sebep => UIGuncelle(() =>
            {
                DurumuGuncelle();
                if (sebep != "")
                    MessageBox.Show(sebep, "Dinleme durdu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });

            // Text-to-Speech butonları
            btnOku.Click += BtnOku_Click;
            btnDuraklat.Click += BtnDuraklat_Click;
            btnDurdurTts.Click += (s, e) => okuyucu?.Durdur();
            btnTemizleTts.Click += (s, e) => { okuyucu?.Durdur(); rtbOkunacak.Clear(); };
            btnTtsKaydet.Click += (s, e) => MetniKaydet(rtbOkunacak.Text, "okunacak_metin");
            trkHiz.ValueChanged += (s, e) =>
            {
                lblHiz.Text = $"Hız: {trkHiz.Value}";
                if (okuyucu != null) okuyucu.Hiz = trkHiz.Value;
            };
            cmbSes.SelectedIndexChanged += CmbSes_SelectedIndexChanged;

            // Speech-to-Text butonları
            btnDinle.Click += BtnDinle_Click;
            btnDinlemeDurdur.Click += async (s, e) => { await tanima.DurdurAsync(); DurumuGuncelle(); };
            btnTemizleStt.Click += (s, e) => rtbTaninan.Clear();
            btnSttKaydet.Click += (s, e) => MetniKaydet(rtbTaninan.Text, "taninan_metin");

            FormClosing += (s, e) =>
            {
                okuyucu?.Durdur();
                okuyucu?.Dispose();
                tanima.Dispose();
            };

            DurumuGuncelle();
        }

        // ---------------- Text-to-Speech ----------------

        private void OkuyucuyuHazirla()
        {
            try
            {
                okuyucu = new MetinOkuyucu();
                okuyucu.DurumDegisti += () => UIGuncelle(DurumuGuncelle);
                okuyucu.HataOlustu += mesaj => UIGuncelle(() =>
                    MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error));
                okuyucu.KelimeOkunuyor += (konum, uzunluk) =>
                    UIGuncelle(() => KelimeyiVurgula(konum, uzunluk));

                foreach (var ses in okuyucu.Sesler())
                    cmbSes.Items.Add(ses);

                if (cmbSes.Items.Count == 0)
                    throw new InvalidOperationException("Bilgisayarda yüklü konuşma sesi bulunamadı.");

                // Türkçe ses varsa onu seç
                string? turkce = okuyucu.TurkceSes();
                if (turkce != null) cmbSes.SelectedItem = turkce;
                else cmbSes.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                okuyucu = null;
                MessageBox.Show("Metinden sese özelliği başlatılamadı.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbSes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (okuyucu == null || cmbSes.SelectedItem is not string ad) return;
            try
            {
                okuyucu.SesSec(ad);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                MessageBox.Show("Ses seçilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnOku_Click(object? sender, EventArgs e)
        {
            if (okuyucu == null) return;

            string metin = rtbOkunacak.Text;
            if (string.IsNullOrWhiteSpace(metin))
            {
                MessageBox.Show("Okunacak bir metin yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                VurguyuTemizle();
                await okuyucu.OkuAsync(metin);
            }
            catch (Exception ex)
            {
                // WinRT hataları farklı türlerde gelebilir
                MessageBox.Show("Metin okunamadı. Ses çıkış aygıtını kontrol edin.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDuraklat_Click(object? sender, EventArgs e)
        {
            if (okuyucu == null) return;
            if (okuyucu.Durum == OkumaDurumu.Okuyor) okuyucu.Duraklat();
            else if (okuyucu.Durum == OkumaDurumu.Duraklatildi) okuyucu.DevamEt();
        }

        // Okunan kelimeyi sarı ile işaretler
        private void KelimeyiVurgula(int konum, int uzunluk)
        {
            if (konum < 0 || uzunluk <= 0 || konum + uzunluk > rtbOkunacak.TextLength) return;
            VurguyuTemizle();
            rtbOkunacak.Select(konum, uzunluk);
            rtbOkunacak.SelectionBackColor = Color.Gold;
            rtbOkunacak.Select(konum + uzunluk, 0);
        }

        private void VurguyuTemizle()
        {
            int imlec = rtbOkunacak.SelectionStart;
            rtbOkunacak.SelectAll();
            rtbOkunacak.SelectionBackColor = rtbOkunacak.BackColor;
            rtbOkunacak.Select(imlec, 0);
        }

        // ---------------- Speech-to-Text ----------------

        private void DilleriYukle()
        {
            try
            {
                foreach (var dil in SesTanima.DesteklenenDiller())
                    cmbDil.Items.Add(new DilSecenegi(dil));
            }
            catch (Exception ex)
            {
                mikrofonUyarisi = "Konuşma tanıma kullanılamıyor: " + ex.Message;
                return;
            }

            if (cmbDil.Items.Count == 0)
            {
                mikrofonUyarisi = "Dikte için yüklü dil yok (Ayarlar → Saat ve dil → Konuşma).";
                return;
            }

            // Önce Türkçe, yoksa İngilizce (ABD), yoksa ilk dil
            int secilecek = 0;
            for (int i = 0; i < cmbDil.Items.Count; i++)
            {
                string etiket = ((DilSecenegi)cmbDil.Items[i]!).Dil.LanguageTag;
                if (etiket.StartsWith("tr", StringComparison.OrdinalIgnoreCase)) { secilecek = i; break; }
                if (etiket.Equals("en-US", StringComparison.OrdinalIgnoreCase)) secilecek = i;
            }
            cmbDil.SelectedIndex = secilecek;
        }

        private async void BtnDinle_Click(object? sender, EventArgs e)
        {
            if (cmbDil.SelectedItem is not DilSecenegi secenek)
            {
                MessageBox.Show("Dikte için kullanılabilir bir dil bulunamadı.\n\n" +
                                "Ayarlar → Saat ve dil → Konuşma bölümünden bir konuşma dili ekleyin.",
                                "Konuşma tanıma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnDinle.Enabled = false;
            lblAktif.Text = "Aktif işlem: Mikrofon hazırlanıyor...";
            lblAktif.ForeColor = Color.DarkOrange;

            try
            {
                await tanima.BaslatAsync(secenek.Dil);
            }
            catch (Exception ex)
            {
                // WinRT hataları farklı türlerde gelebilir; anlaşılır mesaj göster
                MessageBox.Show(SesTanima.HataAciklamasi(ex), "Konuşma tanıma hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DurumuGuncelle();
        }

        private void TaninanEkle(string metin)
        {
            rtbTaninan.AppendText($"[{DateTime.Now:HH:mm:ss}] {metin}{Environment.NewLine}");
            rtbTaninan.ScrollToCaret();
        }

        // ---------------- Ortak ----------------

        private void MetniKaydet(string metin, string onEk)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                MessageBox.Show("Kaydedilecek metin yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"{onEk}_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                File.WriteAllText(dialog.FileName, metin);
                MessageBox.Show("Metin kaydedildi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hangi işlemin aktif olduğunu ve buton durumlarını günceller
        private void DurumuGuncelle()
        {
            var durum = okuyucu?.Durum ?? OkumaDurumu.Hazir;
            bool okuyor = durum == OkumaDurumu.Okuyor;
            bool duraklatildi = durum == OkumaDurumu.Duraklatildi;
            bool dinliyor = tanima.Dinliyor;

            // Text-to-Speech
            btnOku.Enabled = okuyucu != null;
            btnDuraklat.Enabled = okuyor || duraklatildi;
            btnDuraklat.Text = duraklatildi ? "▶ Devam Et" : "|| Duraklat";
            btnDurdurTts.Enabled = okuyor || duraklatildi;
            cmbSes.Enabled = okuyucu != null && !okuyor && !duraklatildi;
            rtbOkunacak.ReadOnly = okuyor || duraklatildi;
            if (durum == OkumaDurumu.Hazir) VurguyuTemizle();

            // Speech-to-Text
            btnDinle.Enabled = !dinliyor && cmbDil.Items.Count > 0;
            btnDinlemeDurdur.Enabled = dinliyor;
            cmbDil.Enabled = !dinliyor;
            lblMikrofon.Text = dinliyor ? "● Dinleniyor... Konuşmaya başlayın."
                             : mikrofonUyarisi != "" ? mikrofonUyarisi
                             : "Mikrofon: beklemede";
            lblMikrofon.ForeColor = dinliyor ? Color.Firebrick : Color.DimGray;

            // Aktif işlem göstergesi
            if (okuyor && dinliyor) { lblAktif.Text = "Aktif işlem: Okunuyor + Dinleniyor"; lblAktif.ForeColor = Color.Purple; }
            else if (okuyor) { lblAktif.Text = "Aktif işlem: ▶ Metin okunuyor"; lblAktif.ForeColor = Color.RoyalBlue; }
            else if (duraklatildi) { lblAktif.Text = "Aktif işlem: || Okuma duraklatıldı"; lblAktif.ForeColor = Color.DarkOrange; }
            else if (dinliyor) { lblAktif.Text = "Aktif işlem: ● Mikrofon dinleniyor"; lblAktif.ForeColor = Color.Firebrick; }
            else { lblAktif.Text = "Aktif işlem: Yok (hazır)"; lblAktif.ForeColor = Color.Gray; }
        }

        private void UIGuncelle(Action islem)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(islem);
            else islem();
        }
    }
}