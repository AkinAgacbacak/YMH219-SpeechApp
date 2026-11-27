using System.Globalization;
using System.Speech.Recognition;

namespace SpeechApp;

/// <summary>Tanınan tek bir cümle.</summary>
public record RecognitionResult(DateTime Time, string Text, float Confidence)
{
    public override string ToString() => $"[{Time:HH:mm:ss}]  %{Confidence * 100:0}  {Text}";
}

/// <summary>
/// System.Speech SpeechRecognitionEngine ile konuşmayı metne çeviren (STT) servis.
/// Girdi olarak mikrofon veya .wav dosyası kullanılabilir.
/// </summary>
public sealed class SpeechToTextService : IDisposable
{
    private SpeechRecognitionEngine? _engine;

    public bool IsListening { get; private set; }

    public event Action<RecognitionResult>? Recognized;
    public event Action<string>? Hypothesis;   // konuşulurken anlık tahmin
    public event Action? Stopped;

    /// <summary>Bilgisayarda yüklü konuşma tanıma dilleri (ör. en-US).</summary>
    public static IReadOnlyList<CultureInfo> GetInstalledCultures() =>
        SpeechRecognitionEngine.InstalledRecognizers().Select(r => r.Culture).ToList();

    /// <summary>
    /// Mikrofondan dinlemeye başlar. Tanıyıcı yoksa veya mikrofon yoksa
    /// InvalidOperationException fırlatır; form bunu kullanıcıya gösterir.
    /// </summary>
    public void StartMicrophone(CultureInfo culture)
    {
        CreateEngine(culture);
        try
        {
            _engine!.SetInputToDefaultAudioDevice();
        }
        catch (InvalidOperationException ex)
        {
            DisposeEngine();
            throw new InvalidOperationException("Mikrofon bulunamadı veya erişilemiyor.", ex);
        }
        Begin();
    }

    /// <summary>Kayıtlı bir .wav dosyasındaki konuşmayı metne çevirir.</summary>
    public void StartWaveFile(CultureInfo culture, string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Ses dosyası bulunamadı.", path);
        CreateEngine(culture);
        _engine!.SetInputToWaveFile(path);
        Begin();
    }

    public void Stop()
    {
        if (_engine == null || !IsListening) return;
        _engine.RecognizeAsyncCancel();
    }

    private void CreateEngine(CultureInfo culture)
    {
        if (IsListening) throw new InvalidOperationException("Dinleme zaten açık.");
        DisposeEngine();

        try
        {
            _engine = new SpeechRecognitionEngine(culture);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException($"'{culture.Name}' için konuşma tanıyıcı yüklü değil.", ex);
        }

        _engine.LoadGrammar(new DictationGrammar());
        _engine.SpeechRecognized += (_, e) =>
            Recognized?.Invoke(new RecognitionResult(DateTime.Now, e.Result.Text, e.Result.Confidence));
        _engine.SpeechHypothesized += (_, e) => Hypothesis?.Invoke(e.Result.Text);
        _engine.RecognizeCompleted += (_, _) =>
        {
            IsListening = false;
            Stopped?.Invoke();
        };
    }

    private void Begin()
    {
        _engine!.RecognizeAsync(RecognizeMode.Multiple);
        IsListening = true;
    }

    private void DisposeEngine()
    {
        _engine?.Dispose();
        _engine = null;
    }

    public void Dispose() => DisposeEngine();
}
