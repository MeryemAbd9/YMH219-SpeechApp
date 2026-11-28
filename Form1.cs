using System.Drawing.Drawing2D;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        // ===== RENKLER (Not Defteri ile aynı tema) =====
        readonly Color arkaPlan = Color.FromArgb(235, 241, 250);
        readonly Color kart = Color.White;
        readonly Color vurgu = Color.FromArgb(31, 49, 88);
        readonly Color ikinciRenk = Color.FromArgb(110, 150, 210);
        readonly Color yaziKoyu = Color.FromArgb(22, 33, 62);
        readonly Color yaziSoluk = Color.FromArgb(120, 135, 160);
        readonly Color yesil = Color.FromArgb(46, 139, 87);
        readonly Color turuncu = Color.FromArgb(214, 140, 40);
        readonly Color kirmiziAcik = Color.FromArgb(250, 228, 232);
        readonly Color kirmizi = Color.FromArgb(176, 80, 95);

        readonly string yaziTipi = "Segoe UI";

        // ===== SES SINIFLARI =====
        SesOkuyucu? okuyucu;                              // yazıyı sesli okur
        SesDinleyici dinleyici = new SesDinleyici();      // konuşmayı yazıya çevirir
        List<string> taninanMetinler = new List<string>(); // tanınan cümleler (saatsiz)

        // ===== KONTROLLER =====
        Label lblDurum = new Label();
        TextBox txtMetin = new TextBox();
        ComboBox cmbSes = new ComboBox();
        TrackBar trkHiz = new TrackBar();
        Label lblHiz = new Label();
        Label lblOkumaDurum = new Label();
        YuvarlakButon btnOku = new YuvarlakButon();
        YuvarlakButon btnDuraklat = new YuvarlakButon();
        YuvarlakButon btnDurdur = new YuvarlakButon();
        YuvarlakButon btnTemizle = new YuvarlakButon();
        YuvarlakButon btnMetinKaydet = new YuvarlakButon();
        YuvarlakButon btnMikrofon = new YuvarlakButon();
        Label lblDinleme = new Label();
        ListBox lstSonuclar = new ListBox();
        YuvarlakButon btnMetneAktar = new YuvarlakButon();
        YuvarlakButon btnSonucKaydet = new YuvarlakButon();
        YuvarlakButon btnSonucTemizle = new YuvarlakButon();

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            SesleriHazirla();
            OlaylariBagla();
            DurumGoster("Hazır", ikinciRenk);

            // Pencere kapanırken ses motorlarını kapat (kaynak yönetimi)
            FormClosing += (s, e) =>
            {
                okuyucu?.Dispose();
                dinleyici.Dispose();
            };
        }

        // ===== HAZIRLIK =====

        // Ses okuyucuyu oluşturur ve yüklü sesleri listeler
        private void SesleriHazirla()
        {
            try
            {
                okuyucu = new SesOkuyucu();
                List<string> sesler = okuyucu.SesleriGetir();
                if (sesler.Count == 0)
                {
                    throw new InvalidOperationException("Bilgisayarda yüklü bir ses bulunamadı.");
                }

                cmbSes.Items.AddRange(sesler.ToArray());

                // Türkçe ses varsa onu seç, yoksa ilkini
                int turkce = sesler.FindIndex(s => s.Contains("Tolga") || s.Contains("Turkish"));
                cmbSes.SelectedIndex = turkce >= 0 ? turkce : 0;
                okuyucu.SesSec(cmbSes.SelectedItem!.ToString()!);

                // Okuma bitince arayüzü güncelle (ses motoru başka iş parçacığından haber verir)
                okuyucu.OkumaBitti += (s, e) => BeginInvoke(new Action(OkumaBittiginde));
            }
            catch (Exception ex)
            {
                okuyucu = null;
                MessageBox.Show("Sesli okuma başlatılamadı:\n" + ex.Message, "Ses hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                foreach (Control c in new Control[] { btnOku, btnDuraklat, btnDurdur, cmbSes, trkHiz })
                {
                    c.Enabled = false;
                }
            }
        }

        private void OlaylariBagla()
        {
            // --- Yazıdan sese ---
            cmbSes.SelectedIndexChanged += (s, e) =>
            {
                if (okuyucu != null && cmbSes.SelectedItem != null)
                {
                    okuyucu.SesSec(cmbSes.SelectedItem.ToString()!);
                }
            };

            trkHiz.ValueChanged += (s, e) =>
            {
                okuyucu?.HizAyarla(trkHiz.Value);
                lblHiz.Text = HizYazisi(trkHiz.Value);
            };

            btnOku.Click += (s, e) => Oku();
            btnDuraklat.Click += (s, e) => DuraklatVeyaDevam();
            btnDurdur.Click += (s, e) =>
            {
                okuyucu?.Durdur();
                OkumaSifirla();
            };
            btnTemizle.Click += (s, e) =>
            {
                okuyucu?.Durdur();
                txtMetin.Clear();
                OkumaSifirla();
            };
            btnMetinKaydet.Click += (s, e) => TxtKaydet(txtMetin.Text, "metin.txt");

            // --- Sesten yazıya ---
            btnMikrofon.Click += (s, e) => MikrofonAcKapat();
            dinleyici.MetinTanindi += (s, metin) => BeginInvoke(new Action(() => SonucEkle(metin)));

            btnMetneAktar.Click += (s, e) =>
            {
                // Tanınan konuşmaları sol taraftaki metin kutusuna aktar (sonra sesli okutulabilir)
                if (taninanMetinler.Count > 0)
                {
                    txtMetin.AppendText(string.Join(" ", taninanMetinler) + " ");
                }
            };
            btnSonucKaydet.Click += (s, e) =>
                TxtKaydet(string.Join(Environment.NewLine, lstSonuclar.Items.Cast<string>()), "konusma.txt");
            btnSonucTemizle.Click += (s, e) =>
            {
                lstSonuclar.Items.Clear();
                taninanMetinler.Clear();
            };
        }

        // ===== YAZIDAN SESE =====

        private void Oku()
        {
            string metin = txtMetin.Text.Trim();
            if (metin == "")
            {
                MessageBox.Show("Lütfen okunacak bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            okuyucu?.Oku(metin);
            btnDuraklat.Text = "Duraklat";
            lblOkumaDurum.Text = "Okunuyor...";
            DurumGoster("Okunuyor...", vurgu);
        }

        private void DuraklatVeyaDevam()
        {
            if (okuyucu == null)
            {
                return;
            }

            if (okuyucu.Durum == SynthesizerState.Speaking)
            {
                okuyucu.Duraklat();
                btnDuraklat.Text = "Devam et";
                lblOkumaDurum.Text = "Duraklatıldı";
                DurumGoster("Duraklatıldı", turuncu);
            }
            else if (okuyucu.Durum == SynthesizerState.Paused)
            {
                okuyucu.DevamEt();
                btnDuraklat.Text = "Duraklat";
                lblOkumaDurum.Text = "Okunuyor...";
                DurumGoster("Okunuyor...", vurgu);
            }
        }

        // Okuma bitince (veya iptal edilince) çağrılır
        private void OkumaBittiginde()
        {
            if (okuyucu?.Durum == SynthesizerState.Ready)
            {
                OkumaSifirla();
            }
        }

        private void OkumaSifirla()
        {
            btnDuraklat.Text = "Duraklat";
            lblOkumaDurum.Text = "Hazır";
            GenelDurum();
        }

        private string HizYazisi(int hiz)
        {
            if (hiz == 0) return "Normal";
            return hiz > 0 ? "Hızlı +" + hiz : "Yavaş " + hiz;
        }

        // ===== SESTEN YAZIYA =====

        private void MikrofonAcKapat()
        {
            if (dinleyici.DinliyorMu)
            {
                dinleyici.Durdur();
                btnMikrofon.BackColor = vurgu;
                lblDinleme.Text = "Dinlemek için mikrofona bas";
                GenelDurum();
                return;
            }

            try
            {
                dinleyici.Baslat();
                btnMikrofon.BackColor = yesil;
                lblDinleme.Text = "Dinleniyor (" + dinleyici.DilAdi + ") · durdurmak için tekrar bas";
                DurumGoster("Dinleniyor...", yesil);
            }
            catch (InvalidOperationException ex)
            {
                // Mikrofon veya dil yoksa anlaşılır mesaj
                MessageBox.Show(ex.Message, "Mikrofon / konuşma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Konuşma tanıma başlatılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tanınan cümleyi saatiyle listeye ekler
        private void SonucEkle(string metin)
        {
            taninanMetinler.Add(metin);
            lstSonuclar.Items.Add(DateTime.Now.ToString("HH:mm:ss") + "   " + metin);
            lstSonuclar.TopIndex = lstSonuclar.Items.Count - 1;
        }

        // ===== ORTAK =====

        // Sağ üstteki durum göstergesini değiştirir
        private void DurumGoster(string yazi, Color renk)
        {
            lblDurum.Text = "●  " + yazi;
            lblDurum.BackColor = renk;
        }

        // Okuma yoksa: dinliyorsa "Dinleniyor", değilse "Hazır"
        private void GenelDurum()
        {
            if (dinleyici.DinliyorMu)
            {
                DurumGoster("Dinleniyor...", yesil);
            }
            else
            {
                DurumGoster("Hazır", ikinciRenk);
            }
        }

        // Bir metni .txt dosyasına kaydeder
        private void TxtKaydet(string icerik, string onerilenAd)
        {
            if (icerik.Trim() == "")
            {
                MessageBox.Show("Kaydedilecek bir şey yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = onerilenAd;
                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    File.WriteAllText(dialog.FileName, icerik);
                    MessageBox.Show("Kaydedildi.", "Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ===== ARAYÜZ =====

        private void ArayuzuOlustur()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "Ses Asistanım";
            ClientSize = new Size(1100, 680);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = arkaPlan;
            Font = new Font(yaziTipi, 10);
            StartPosition = FormStartPosition.CenterScreen;

            Label baslik = Etiket("Ses Asistanım", 30, 22, this);
            baslik.Font = new Font(yaziTipi, 20, FontStyle.Bold);

            // Durum göstergesi (sağ üst)
            lblDurum.SetBounds(870, 26, 200, 34);
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            lblDurum.ForeColor = Color.White;
            lblDurum.Font = new Font(yaziTipi, 10, FontStyle.Bold);
            Controls.Add(lblDurum);
            Yuvarlat(lblDurum, 17);

            // ----- SOL KART: YAZIDAN SESE -----
            Panel pnlOku = Kutu(30, 80, 505, 570, this);

            Etiket("Yazıdan sese", 25, 20, pnlOku).Font = new Font(yaziTipi, 14, FontStyle.Bold);
            lblOkumaDurum.SetBounds(300, 24, 180, 24);
            lblOkumaDurum.TextAlign = ContentAlignment.MiddleRight;
            lblOkumaDurum.ForeColor = yaziSoluk;
            lblOkumaDurum.Text = "Hazır";
            pnlOku.Controls.Add(lblOkumaDurum);

            txtMetin.SetBounds(25, 62, 455, 250);
            txtMetin.Multiline = true;
            txtMetin.ScrollBars = ScrollBars.Vertical;
            txtMetin.BorderStyle = BorderStyle.None;
            txtMetin.BackColor = arkaPlan;
            txtMetin.ForeColor = yaziKoyu;
            txtMetin.Font = new Font(yaziTipi, 12);
            txtMetin.PlaceholderText = "Okunacak metni buraya yazın...";
            pnlOku.Controls.Add(txtMetin);

            Etiket("Ses", 25, 332, pnlOku).ForeColor = yaziSoluk;
            cmbSes.SetBounds(80, 328, 400, 30);
            cmbSes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSes.FlatStyle = FlatStyle.Flat;
            pnlOku.Controls.Add(cmbSes);

            Etiket("Hız", 25, 382, pnlOku).ForeColor = yaziSoluk;
            trkHiz.SetBounds(75, 372, 300, 45);
            trkHiz.Minimum = -10;
            trkHiz.Maximum = 10;
            trkHiz.Value = 0;
            trkHiz.TickFrequency = 2;
            trkHiz.BackColor = kart;
            pnlOku.Controls.Add(trkHiz);
            lblHiz.SetBounds(385, 380, 95, 24);
            lblHiz.TextAlign = ContentAlignment.MiddleRight;
            lblHiz.ForeColor = yaziKoyu;
            lblHiz.Text = "Normal";
            pnlOku.Controls.Add(lblHiz);

            ButonStil(btnOku, "▶  Oku", vurgu, Color.White, 25, 440, 105, pnlOku);
            ButonStil(btnDuraklat, "Duraklat", arkaPlan, yaziKoyu, 140, 440, 105, pnlOku);
            ButonStil(btnDurdur, "■  Durdur", arkaPlan, yaziKoyu, 255, 440, 105, pnlOku);
            ButonStil(btnTemizle, "Temizle", kirmiziAcik, kirmizi, 370, 440, 110, pnlOku);
            ButonStil(btnMetinKaydet, ".txt olarak kaydet", arkaPlan, yaziKoyu, 25, 500, 455, pnlOku);

            // ----- SAĞ KART: SESTEN YAZIYA -----
            Panel pnlDinle = Kutu(565, 80, 505, 570, this);

            Etiket("Sesten yazıya", 25, 20, pnlDinle).Font = new Font(yaziTipi, 14, FontStyle.Bold);

            // Büyük yuvarlak mikrofon butonu
            ButonStil(btnMikrofon, "\uE720", vurgu, Color.White, 207, 62, 90, pnlDinle);
            btnMikrofon.Height = 90;
            btnMikrofon.KoseYaricapi = 45;
            btnMikrofon.Font = new Font("Segoe MDL2 Assets", 26);

            lblDinleme.SetBounds(25, 162, 455, 24);
            lblDinleme.TextAlign = ContentAlignment.MiddleCenter;
            lblDinleme.ForeColor = yaziSoluk;
            lblDinleme.Text = "Dinlemek için mikrofona bas";
            pnlDinle.Controls.Add(lblDinleme);

            Etiket("Tanınan konuşmalar", 25, 198, pnlDinle).Font = new Font(yaziTipi, 11, FontStyle.Bold);
            lstSonuclar.SetBounds(25, 228, 455, 262);
            lstSonuclar.BorderStyle = BorderStyle.None;
            lstSonuclar.BackColor = arkaPlan;
            lstSonuclar.ForeColor = yaziKoyu;
            lstSonuclar.Font = new Font(yaziTipi, 11);
            pnlDinle.Controls.Add(lstSonuclar);

            ButonStil(btnMetneAktar, "Okumaya aktar", arkaPlan, yaziKoyu, 25, 500, 145, pnlDinle);
            ButonStil(btnSonucKaydet, ".txt kaydet", arkaPlan, yaziKoyu, 180, 500, 145, pnlDinle);
            ButonStil(btnSonucTemizle, "Temizle", kirmiziAcik, kirmizi, 335, 500, 145, pnlDinle);
        }

        // ===== YARDIMCI METOTLAR =====

        private Label Etiket(string yazi, int x, int y, Control ebeveyn)
        {
            Label lbl = new Label();
            lbl.Text = yazi;
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            lbl.ForeColor = yaziKoyu;
            lbl.BackColor = Color.Transparent;
            ebeveyn.Controls.Add(lbl);
            return lbl;
        }

        private Panel Kutu(int x, int y, int w, int h, Control ebeveyn)
        {
            Panel pnl = new Panel();
            pnl.SetBounds(x, y, w, h);
            pnl.BackColor = kart;
            ebeveyn.Controls.Add(pnl);
            Yuvarlat(pnl, 18);
            return pnl;
        }

        private void ButonStil(YuvarlakButon btn, string yazi, Color renk, Color yaziRengi, int x, int y, int genislik, Control ebeveyn)
        {
            btn.SetBounds(x, y, genislik, 46);
            btn.Text = yazi;
            btn.BackColor = renk;
            btn.ForeColor = yaziRengi;
            btn.Font = new Font(yaziTipi, 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            ebeveyn.Controls.Add(btn);
        }

        private void Yuvarlat(Control c, int r)
        {
            int d = r * 2;
            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(0, 0, d, d, 180, 90);
            yol.AddArc(c.Width - d, 0, d, d, 270, 90);
            yol.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
            yol.AddArc(0, c.Height - d, d, d, 90, 90);
            yol.CloseFigure();
            c.Region = new Region(yol);
        }
    }
}