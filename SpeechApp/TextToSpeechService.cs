using System.Speech.Synthesis;

namespace SpeechApp;

/// <summary>
/// System.Speech SpeechSynthesizer sınıfını saran metin okuma (TTS) servisi.
/// </summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synth = new();

    /// <summary>Okuma durumu değişince (okunuyor / duraklatıldı / hazır) tetiklenir.</summary>
    public event Action<SynthesizerState>? StateChanged;

    /// <summary>Okunan her kelimede tetiklenir (konum, uzunluk).</summary>
    public event Action<int, int>? WordReached;

    public event Action? Completed;

    public TextToSpeechService()
    {
        _synth.SetOutputToDefaultAudioDevice();
        _synth.StateChanged += (_, e) => StateChanged?.Invoke(e.State);
        _synth.SpeakProgress += (_, e) => WordReached?.Invoke(e.CharacterPosition, e.CharacterCount);
        _synth.SpeakCompleted += (_, _) => Completed?.Invoke();
    }

    public SynthesizerState State => _synth.State;

    public IEnumerable<string> GetVoiceNames() =>
        _synth.GetInstalledVoices().Where(v => v.Enabled).Select(v => v.VoiceInfo.Name ?? "");

    public void SelectVoice(string name) => _synth.SelectVoice(name);

    /// <summary>-10 (yavaş) ile 10 (hızlı) arası.</summary>
    public int Rate
    {
        get => _synth.Rate;
        set => _synth.Rate = Math.Clamp(value, -10, 10);
    }

    /// <summary>0-100 arası ses seviyesi.</summary>
    public int Volume
    {
        get => _synth.Volume;
        set => _synth.Volume = Math.Clamp(value, 0, 100);
    }

    public void Speak(string text)
    {
        Stop();
        _synth.SpeakAsync(text);
    }

    public void Pause()
    {
        if (_synth.State == SynthesizerState.Speaking) _synth.Pause();
    }

    public void Resume()
    {
        if (_synth.State == SynthesizerState.Paused) _synth.Resume();
    }

    public void Stop()
    {
        // Duraklatılmış bir okuma iptal edilmeden önce devam ettirilmeli.
        if (_synth.State == SynthesizerState.Paused) _synth.Resume();
        _synth.SpeakAsyncCancelAll();
    }

    /// <summary>Metni .wav dosyasına yazar (ekrana/hoparlöre değil).</summary>
    public void SaveToWave(string text, string path)
    {
        using var fileSynth = new SpeechSynthesizer();
        if (_synth.Voice?.Name is string voice) fileSynth.SelectVoice(voice);
        fileSynth.Rate = _synth.Rate;
        fileSynth.SetOutputToWaveFile(path);
        fileSynth.Speak(text);
    }

    public void Dispose() => _synth.Dispose();
}
