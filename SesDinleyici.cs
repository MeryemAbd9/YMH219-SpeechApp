using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    // Mikrofondan gelen konuşmayı yazıya çeviren sınıf (Speech-to-Text)
    public class SesDinleyici : IDisposable
    {
        private SpeechRecognitionEngine? motor;   // konuşma tanıma motoru (ilk başlatmada oluşur)

        // Bir cümle tanınınca Form'a haber vermek için olay
        public event EventHandler<string>? MetinTanindi;

        public bool DinliyorMu { get; private set; }

        // Kullanılan dilin adı (ör. "English (United States)")
        public string DilAdi => motor?.RecognizerInfo.Culture.DisplayName ?? "";

        // Dinlemeyi başlatır. Sorun varsa anlaşılır bir mesajla hata fırlatır.
        public void Baslat()
        {
            if (DinliyorMu)
            {
                return;
            }

            if (motor == null)
            {
                RecognizerInfo? tanima = TanimaMotoruBul();
                if (tanima == null)
                {
                    throw new InvalidOperationException(
                        "Bilgisayarda konuşma tanıma dili bulunamadı.\n" +
                        "Windows Ayarlar > Saat ve dil > Konuşma bölümünden İngilizce konuşma paketini yükleyin.");
                }

                motor = new SpeechRecognitionEngine(tanima);
                motor.LoadGrammar(new DictationGrammar());   // serbest konuşma (dikte) modu
                motor.SpeechRecognized += (s, e) => MetinTanindi?.Invoke(this, e.Result.Text);
            }

            try
            {
                motor.SetInputToDefaultAudioDevice();   // varsayılan mikrofonu kullan
            }
            catch (InvalidOperationException)
            {
                throw new InvalidOperationException(
                    "Mikrofon bulunamadı.\n" +
                    "Lütfen bir mikrofon bağlayın veya Windows gizlilik ayarlarından mikrofon iznini açın.");
            }

            motor.RecognizeAsync(RecognizeMode.Multiple);   // durdurulana kadar sürekli dinle
            DinliyorMu = true;
        }

        public void Durdur()
        {
            if (!DinliyorMu || motor == null)
            {
                return;
            }

            motor.RecognizeAsyncStop();
            DinliyorMu = false;
        }

        // Önce Türkçe, yoksa İngilizce, o da yoksa bulunan herhangi bir dil
        private RecognizerInfo? TanimaMotoruBul()
        {
            var hepsi = SpeechRecognitionEngine.InstalledRecognizers();
            return hepsi.FirstOrDefault(r => r.Culture.Name == "tr-TR")
                ?? hepsi.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en")
                ?? hepsi.FirstOrDefault();
        }

        public void Dispose()
        {
            motor?.Dispose();
        }
    }
}