using System.Speech.Synthesis;

namespace SpeechApp
{
    public enum OkumaDurumu { Hazir, Okuyor, Duraklatildi }

    // Text-to-Speech: System.Speech SpeechSynthesizer üzerine kurulu okuyucu
    public class MetinOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer sentezleyici = new SpeechSynthesizer();
        private Prompt? aktifIstem;

        public OkumaDurumu Durum { get; private set; } = OkumaDurumu.Hazir;

        public event Action? DurumDegisti;
        public event Action<int, int>? KelimeOkunuyor;   // karakter konumu, uzunluk

        public MetinOkuyucu()
        {
            sentezleyici.SetOutputToDefaultAudioDevice();
            sentezleyici.SpeakProgress += (s, e) =>
                KelimeOkunuyor?.Invoke(e.CharacterPosition, e.CharacterCount);
            sentezleyici.SpeakCompleted += (s, e) =>
            {
                // Yalnızca şu an okunan metin bittiğinde "Hazır" durumuna geç
                if (e.Prompt == aktifIstem) DurumAyarla(OkumaDurumu.Hazir);
            };
        }

        // Bilgisayarda yüklü sesler (ör. "Microsoft Tolga Desktop")
        public List<string> Sesler() => sentezleyici.GetInstalledVoices()
            .Where(v => v.Enabled)
            .Select(v => v.VoiceInfo.Name)
            .ToList();

        // Varsa Türkçe sesin adı
        public string? TurkceSes() => sentezleyici.GetInstalledVoices()
            .Where(v => v.Enabled && v.VoiceInfo.Culture.Name == "tr-TR")
            .Select(v => v.VoiceInfo.Name)
            .FirstOrDefault();

        public void SesSec(string ad) => sentezleyici.SelectVoice(ad);

        // -10 (en yavaş) ile 10 (en hızlı) arası
        public int Hiz
        {
            get => sentezleyici.Rate;
            set => sentezleyici.Rate = Math.Clamp(value, -10, 10);
        }

        public void Oku(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Okunacak metin boş.");

            Durdur();
            aktifIstem = sentezleyici.SpeakAsync(metin);
            DurumAyarla(OkumaDurumu.Okuyor);
        }

        public void Duraklat()
        {
            if (Durum != OkumaDurumu.Okuyor) return;
            sentezleyici.Pause();
            DurumAyarla(OkumaDurumu.Duraklatildi);
        }

        public void DevamEt()
        {
            if (Durum != OkumaDurumu.Duraklatildi) return;
            sentezleyici.Resume();
            DurumAyarla(OkumaDurumu.Okuyor);
        }

        public void Durdur()
        {
            aktifIstem = null;
            sentezleyici.SpeakAsyncCancelAll();
            if (sentezleyici.State == SynthesizerState.Paused) sentezleyici.Resume();
            DurumAyarla(OkumaDurumu.Hazir);
        }

        private void DurumAyarla(OkumaDurumu yeni)
        {
            Durum = yeni;
            DurumDegisti?.Invoke();
        }

        public void Dispose() => sentezleyici.Dispose();
    }
}