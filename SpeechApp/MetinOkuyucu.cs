using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace SpeechApp
{
    public enum OkumaDurumu { Hazir, Okuyor, Duraklatildi }

    // Text-to-Speech: Windows.Media.SpeechSynthesis ile metni sese çevirir, MediaPlayer ile çalar
    // (System.Speech, Windows ARM64'te desteklenmediği için bu API tercih edildi)
    public class MetinOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer sentezleyici = new SpeechSynthesizer();
        private readonly MediaPlayer oynatici = new MediaPlayer();
        private int hiz;

        public OkumaDurumu Durum { get; private set; } = OkumaDurumu.Hazir;

        public event Action? DurumDegisti;
        public event Action<int, int>? KelimeOkunuyor;   // karakter konumu, uzunluk
        public event Action<string>? HataOlustu;

        public MetinOkuyucu()
        {
            // Okunan kelimenin konumunu bildiren meta verileri de üret
            sentezleyici.Options.IncludeWordBoundaryMetadata = true;

            oynatici.MediaEnded += (s, e) => DurumAyarla(OkumaDurumu.Hazir);
            oynatici.MediaFailed += (s, e) =>
            {
                DurumAyarla(OkumaDurumu.Hazir);
                HataOlustu?.Invoke("Ses çalınamadı: " + e.ErrorMessage);
            };
        }

        // Bilgisayarda yüklü sesler (ör. "Microsoft Tolga")
        public List<string> Sesler() =>
            SpeechSynthesizer.AllVoices.Select(v => v.DisplayName).ToList();

        // Varsa Türkçe sesin adı
        public string? TurkceSes() => SpeechSynthesizer.AllVoices
            .Where(v => v.Language.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
            .Select(v => v.DisplayName)
            .FirstOrDefault();

        public void SesSec(string ad)
        {
            var ses = SpeechSynthesizer.AllVoices.FirstOrDefault(v => v.DisplayName == ad)
                      ?? throw new ArgumentException("Ses bulunamadı: " + ad);
            sentezleyici.Voice = ses;
        }

        // -10 (0.5x yavaş) ile 10 (2x hızlı) arası
        public int Hiz
        {
            get => hiz;
            set
            {
                hiz = Math.Clamp(value, -10, 10);
                sentezleyici.Options.SpeakingRate = hiz >= 0 ? 1.0 + hiz * 0.1 : 1.0 + hiz * 0.05;
            }
        }

        public async Task OkuAsync(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Okunacak metin boş.");

            Durdur();

            // Metni ses akışına çevir ve oynatıcıya ver
            var akis = await sentezleyici.SynthesizeTextToStreamAsync(metin);
            var oge = new MediaPlaybackItem(MediaSource.CreateFromStream(akis, akis.ContentType));
            KelimeIzleriniBagla(oge);

            oynatici.Source = oge;
            oynatici.Play();
            DurumAyarla(OkumaDurumu.Okuyor);
        }

        // Okunan kelimenin konumunu bildiren izleri etkinleştirir
        private void KelimeIzleriniBagla(MediaPlaybackItem oge)
        {
            for (int i = 0; i < oge.TimedMetadataTracks.Count; i++)
            {
                var iz = oge.TimedMetadataTracks[i];
                if (iz.Id != "SpeechWord") continue;

                iz.CueEntered += (s, e) =>
                {
                    if (e.Cue is SpeechCue ipucu &&
                        ipucu.StartPositionInInput is int bas &&
                        ipucu.EndPositionInInput is int son)
                    {
                        KelimeOkunuyor?.Invoke(bas, son - bas + 1);
                    }
                };
                oge.TimedMetadataTracks.SetPresentationMode((uint)i,
                    TimedMetadataTrackPresentationMode.ApplicationPresented);
            }
        }

        public void Duraklat()
        {
            if (Durum != OkumaDurumu.Okuyor) return;
            oynatici.Pause();
            DurumAyarla(OkumaDurumu.Duraklatildi);
        }

        public void DevamEt()
        {
            if (Durum != OkumaDurumu.Duraklatildi) return;
            oynatici.Play();
            DurumAyarla(OkumaDurumu.Okuyor);
        }

        public void Durdur()
        {
            oynatici.Pause();
            oynatici.Source = null;
            DurumAyarla(OkumaDurumu.Hazir);
        }

        private void DurumAyarla(OkumaDurumu yeni)
        {
            Durum = yeni;
            DurumDegisti?.Invoke();
        }

        public void Dispose()
        {
            oynatici.Dispose();
            sentezleyici.Dispose();
        }
    }
}