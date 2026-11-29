using Windows.Globalization;
using Windows.Media.SpeechRecognition;

namespace SpeechApp
{
    // Speech-to-Text: Windows.Media.SpeechRecognition ile sürekli dikte
    public class SesTanima : IDisposable
    {
        private SpeechRecognizer? tanima;

        public bool Dinliyor { get; private set; }

        public event Action<string>? MetinTanindi;
        public event Action<string>? DinlemeBitti;   // Boş metin = normal bitiş, dolu = sebep

        // Bu bilgisayarda dikte için kullanılabilen diller
        public static IReadOnlyList<Language> DesteklenenDiller() =>
            SpeechRecognizer.SupportedTopicLanguages;

        public async Task BaslatAsync(Language dil)
        {
            if (Dinliyor) return;

            tanima?.Dispose();
            tanima = new SpeechRecognizer(dil);
            tanima.Constraints.Add(
                new SpeechRecognitionTopicConstraint(SpeechRecognitionScenario.Dictation, "dikte"));

            var derleme = await tanima.CompileConstraintsAsync();
            if (derleme.Status != SpeechRecognitionResultStatus.Success)
                throw new InvalidOperationException(DurumAciklamasi(derleme.Status));

            tanima.ContinuousRecognitionSession.AutoStopSilenceTimeout = TimeSpan.FromSeconds(60);

            tanima.ContinuousRecognitionSession.ResultGenerated += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(e.Result.Text))
                    MetinTanindi?.Invoke(e.Result.Text);
            };

            tanima.ContinuousRecognitionSession.Completed += (s, e) =>
            {
                Dinliyor = false;
                DinlemeBitti?.Invoke(DurumAciklamasi(e.Status));
            };

            await tanima.ContinuousRecognitionSession.StartAsync();
            Dinliyor = true;
        }

        public async Task DurdurAsync()
        {
            if (tanima == null || !Dinliyor) return;
            try
            {
                await tanima.ContinuousRecognitionSession.StopAsync();
            }
            catch (Exception)
            {
                // Oturum zaten kendiliğinden bitmiş olabilir
            }
            Dinliyor = false;
        }

        // Oturum bitiş durumlarını kullanıcıya anlaşılır metne çevirir
        public static string DurumAciklamasi(SpeechRecognitionResultStatus durum) => durum switch
        {
            SpeechRecognitionResultStatus.Success => "",
            SpeechRecognitionResultStatus.UserCanceled => "",
            SpeechRecognitionResultStatus.MicrophoneUnavailable => "Mikrofon bulunamadı veya kullanılamıyor.",
            SpeechRecognitionResultStatus.NetworkFailure => "Konuşma servisine bağlanılamadı. İnternet bağlantısını kontrol edin.",
            SpeechRecognitionResultStatus.TimeoutExceeded => "Uzun süre ses algılanmadığı için dinleme durdu.",
            SpeechRecognitionResultStatus.AudioQualityFailure => "Ses kalitesi yetersiz.",
            SpeechRecognitionResultStatus.TopicLanguageNotSupported => "Seçilen dil dikte için desteklenmiyor.",
            _ => "Konuşma tanıma durdu: " + durum
        };

        // Başlatma sırasında oluşan hataları anlaşılır metne çevirir
        public static string HataAciklamasi(Exception ex) => ex.HResult switch
        {
            unchecked((int)0x80045509) =>
                "Windows'ta 'Çevrimiçi konuşma tanıma' kapalı.\n\n" +
                "Ayarlar → Gizlilik ve güvenlik → Konuşma → 'Çevrimiçi konuşma tanıma' seçeneğini açın.",
            unchecked((int)0x80070005) =>
                "Mikrofon erişimi reddedildi.\n\n" +
                "Ayarlar → Gizlilik ve güvenlik → Mikrofon → 'Masaüstü uygulamalarının mikrofona " +
                "erişmesine izin ver' seçeneğini açın.",
            _ => "Konuşma tanıma başlatılamadı: " + ex.Message +
                 "\n\nMikrofonun bağlı ve Windows'ta izinli olduğundan emin olun."
        };

        public void Dispose() => tanima?.Dispose();
    }
}