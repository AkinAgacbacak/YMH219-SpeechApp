using System.Globalization;
using System.Speech.Synthesis;

namespace SpeechApp;

public partial class MainForm : Form
{
    private TextToSpeechService? _tts;
    private readonly SpeechToTextService _stt = new();
    private string _sttSource = "";

    public MainForm()
    {
        InitializeComponent();
        InitTextToSpeech();
        InitSpeechToText();
        UpdateActiveOperation();
    }

    // =====================================================================
    //  TEXT-TO-SPEECH
    // =====================================================================

    private void InitTextToSpeech()
    {
        try
        {
            _tts = new TextToSpeechService();
        }
        catch (Exception ex)
        {
            grpTts.Enabled = false;
            MessageBox.Show("Ses çıkışı başlatılamadı:\n" + ex.Message, "TTS Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        foreach (var name in _tts.GetVoiceNames()) cmbVoice.Items.Add(name);
        if (cmbVoice.Items.Count > 0) cmbVoice.SelectedIndex = 0;

        // Servis olayları başka thread'den gelebilir.
        _tts.StateChanged += _ => RunOnUi(UpdateActiveOperation);
        _tts.Completed += () => RunOnUi(() =>
        {
            txtTts.SelectionLength = 0;
            UpdateActiveOperation();
        });
        _tts.WordReached += (pos, len) => RunOnUi(() => HighlightWord(pos, len));
    }

    private void BtnSpeak_Click(object? sender, EventArgs e)
    {
        if (_tts == null) return;
        if (string.IsNullOrWhiteSpace(txtTts.Text))
        {
            MessageBox.Show("Okunacak bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _tts.Rate = trkRate.Value;
        _tts.Volume = trkVolume.Value;
        _tts.Speak(txtTts.Text);
    }

    private void BtnPause_Click(object? sender, EventArgs e)
    {
        if (_tts == null) return;
        if (_tts.State == SynthesizerState.Paused) _tts.Resume();
        else _tts.Pause();
    }

    private void BtnStopTts_Click(object? sender, EventArgs e) => _tts?.Stop();

    private void BtnClearTts_Click(object? sender, EventArgs e)
    {
        _tts?.Stop();
        txtTts.Clear();
    }

    private void CmbVoice_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_tts != null && cmbVoice.SelectedItem is string name) _tts.SelectVoice(name);
    }

    private void TrkRate_ValueChanged(object? sender, EventArgs e)
    {
        lblRate.Text = $"Hız: {trkRate.Value}";
        if (_tts != null) _tts.Rate = trkRate.Value;
    }

    private void TrkVolume_ValueChanged(object? sender, EventArgs e)
    {
        lblVolume.Text = $"Ses: {trkVolume.Value}";
        if (_tts != null) _tts.Volume = trkVolume.Value;
    }

    private void HighlightWord(int position, int length)
    {
        if (position + length > txtTts.TextLength) return;
        txtTts.Select(position, length); // HideSelection=false: okunan kelime seçili görünür
    }

    private void BtnSaveWav_Click(object? sender, EventArgs e)
    {
        if (_tts == null || string.IsNullOrWhiteSpace(txtTts.Text)) return;
        using var dialog = new SaveFileDialog { Filter = "WAV ses dosyası (*.wav)|*.wav", FileName = "metin.wav" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _tts.SaveToWave(txtTts.Text, dialog.FileName);
            MessageBox.Show("Ses dosyası kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            MessageBox.Show("WAV kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // =====================================================================
    //  SPEECH-TO-TEXT
    // =====================================================================

    private void InitSpeechToText()
    {
        var cultures = SpeechToTextService.GetInstalledCultures();
        foreach (var c in cultures) cmbCulture.Items.Add(c.Name);

        if (cmbCulture.Items.Count == 0)
        {
            lblSttInfo.Text = "Bu bilgisayarda konuşma tanıyıcı yüklü değil (Ayarlar > Zaman ve dil > Konuşma).";
            lblSttInfo.ForeColor = Color.Firebrick;
        }
        else
        {
            cmbCulture.SelectedIndex = 0;
        }

        _stt.Recognized += r => RunOnUi(() =>
        {
            txtStt.AppendText((txtStt.TextLength > 0 ? " " : "") + r.Text);
            lstResults.Items.Add(r);
            lstResults.TopIndex = lstResults.Items.Count - 1;
            lblHypothesis.Text = "";
        });
        _stt.Hypothesis += text => RunOnUi(() => lblHypothesis.Text = "Duyulan: " + text + "...");
        _stt.Stopped += () => RunOnUi(() =>
        {
            lblHypothesis.Text = "";
            UpdateActiveOperation();
        });
    }

    private void BtnListen_Click(object? sender, EventArgs e) =>
        StartRecognition("mikrofon", culture => _stt.StartMicrophone(culture));

    private void BtnFromFile_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "WAV ses dosyası (*.wav)|*.wav" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        StartRecognition(Path.GetFileName(dialog.FileName), culture => _stt.StartWaveFile(culture, dialog.FileName));
    }

    private void StartRecognition(string source, Action<CultureInfo> start)
    {
        if (cmbCulture.SelectedItem is not string cultureName)
        {
            MessageBox.Show("Konuşma tanıma için yüklü bir dil bulunamadı.", "Konuşma Tanıma",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            start(new CultureInfo(cultureName));
            _sttSource = source;
        }
        catch (Exception ex) when (ex is InvalidOperationException or FileNotFoundException or IOException)
        {
            MessageBox.Show(ex.Message, "Konuşma Tanıma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateActiveOperation();
    }

    private void BtnStopListen_Click(object? sender, EventArgs e) => _stt.Stop();

    private void BtnClearStt_Click(object? sender, EventArgs e)
    {
        txtStt.Clear();
        lstResults.Items.Clear();
    }

    private void BtnSaveStt_Click(object? sender, EventArgs e)
    {
        if (txtStt.TextLength == 0)
        {
            MessageBox.Show("Kaydedilecek metin yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var lines = new List<string> { txtStt.Text, "", "--- Zaman damgalı sonuçlar ---" };
            lines.AddRange(lstResults.Items.Cast<object>().Select(o => o.ToString()!));
            File.WriteAllLines(dialog.FileName, lines);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // =====================================================================
    //  ORTAK
    // =====================================================================

    /// <summary>Üstteki "Aktif işlem" göstergesini ve buton durumlarını günceller.</summary>
    private void UpdateActiveOperation()
    {
        var ttsState = _tts?.State ?? SynthesizerState.Ready;
        bool speaking = ttsState == SynthesizerState.Speaking;
        bool paused = ttsState == SynthesizerState.Paused;
        bool listening = _stt.IsListening;

        var parts = new List<string>();
        if (speaking) parts.Add("Metin okunuyor (TTS)");
        if (paused) parts.Add("Okuma duraklatıldı");
        if (listening) parts.Add($"Dinleniyor (STT - {_sttSource})");

        lblActive.Text = "Aktif işlem: " + (parts.Count == 0 ? "Boşta" : string.Join("  |  ", parts));
        pnlTop.BackColor = listening ? Color.FromArgb(255, 235, 235)
                         : speaking ? Color.FromArgb(225, 240, 255)
                         : paused ? Color.FromArgb(255, 248, 220)
                         : Color.FromArgb(240, 240, 240);

        btnPause.Text = paused ? "Devam Et" : "Duraklat";
        btnPause.Enabled = speaking || paused;
        btnStopTts.Enabled = speaking || paused;

        btnListen.Enabled = !listening;
        btnFromFile.Enabled = !listening;
        btnStopListen.Enabled = listening;
        cmbCulture.Enabled = !listening;
        lblMic.Visible = listening;
    }

    private void RunOnUi(Action action)
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (InvokeRequired) BeginInvoke(action);
        else action();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _tts?.Stop();
        _tts?.Dispose();
        _stt.Dispose();
    }
}
