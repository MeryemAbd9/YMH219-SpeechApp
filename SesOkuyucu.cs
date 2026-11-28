using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    // Yazıyı sesli okuyan sınıf (Text-to-Speech)
    public class SesOkuyucu : IDisposable
    {
        // Microsoft'un hazır ses motoru
        private readonly SpeechSynthesizer sentezleyici = new SpeechSynthesizer();

        // Okuma bitince Form'a haber vermek için olay
        public event EventHandler? OkumaBitti;

        public SesOkuyucu()
        {
            sentezleyici.SetOutputToDefaultAudioDevice();   // sesi hoparlöre ver
            sentezleyici.SpeakCompleted += (s, e) => OkumaBitti?.Invoke(this, EventArgs.Empty);
        }

        // Şu an ne yapıyor? (Ready = hazır, Speaking = okuyor, Paused = duraklatıldı)
        public SynthesizerState Durum => sentezleyici.State;

        // Bilgisayarda yüklü seslerin isimlerini verir
        public List<string> SesleriGetir()
        {
            return sentezleyici.GetInstalledVoices()
                               .Where(v => v.Enabled)
                               .Select(v => v.VoiceInfo.Name)
                               .ToList();
        }

        public void SesSec(string ad)
        {
            sentezleyici.SelectVoice(ad);
        }

        // Hız: -10 (çok yavaş) ile 10 (çok hızlı) arası, 0 = normal
        public void HizAyarla(int hiz)
        {
            sentezleyici.Rate = Math.Clamp(hiz, -10, 10);
        }

        // Metni okumaya başla (önceki okuma varsa iptal et)
        public void Oku(string metin)
        {
            sentezleyici.SpeakAsyncCancelAll();
            sentezleyici.SpeakAsync(metin);
        }

        public void Duraklat()
        {
            if (Durum == SynthesizerState.Speaking)
            {
                sentezleyici.Pause();
            }
        }

        public void DevamEt()
        {
            if (Durum == SynthesizerState.Paused)
            {
                sentezleyici.Resume();
            }
        }

        public void Durdur()
        {
            // Duraklatılmışken iptal etmeden önce devam ettirmek gerekir
            if (Durum == SynthesizerState.Paused)
            {
                sentezleyici.Resume();
            }
            sentezleyici.SpeakAsyncCancelAll();
        }

        // Kaynakları serbest bırak (ses motorunu kapat)
        public void Dispose()
        {
            sentezleyici.Dispose();
        }
    }
}