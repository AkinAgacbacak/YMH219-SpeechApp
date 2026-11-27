namespace SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        lblActive = new Label();
        lblMic = new Label();
        grpTts = new GroupBox();
        txtTts = new RichTextBox();
        lblVoice = new Label();
        cmbVoice = new ComboBox();
        lblRate = new Label();
        trkRate = new TrackBar();
        lblVolume = new Label();
        trkVolume = new TrackBar();
        btnSpeak = new Button();
        btnPause = new Button();
        btnStopTts = new Button();
        btnClearTts = new Button();
        btnSaveWav = new Button();
        grpStt = new GroupBox();
        lblCulture = new Label();
        cmbCulture = new ComboBox();
        btnListen = new Button();
        btnStopListen = new Button();
        btnFromFile = new Button();
        lblSttInfo = new Label();
        lblHypothesis = new Label();
        txtStt = new TextBox();
        lblResults = new Label();
        lstResults = new ListBox();
        btnClearStt = new Button();
        btnSaveStt = new Button();
        pnlTop.SuspendLayout();
        grpTts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
        grpStt.SuspendLayout();
        SuspendLayout();
        //
        // pnlTop
        //
        pnlTop.Controls.Add(lblActive);
        pnlTop.Controls.Add(lblMic);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Size = new Size(980, 50);
        //
        // lblActive
        //
        lblActive.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblActive.Location = new Point(14, 12);
        lblActive.Size = new Size(720, 28);
        lblActive.Text = "Aktif işlem: Boşta";
        //
        // lblMic
        //
        lblMic.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMic.ForeColor = Color.Firebrick;
        lblMic.Location = new Point(740, 12);
        lblMic.Size = new Size(226, 28);
        lblMic.Text = "● DİNLENİYOR";
        lblMic.TextAlign = ContentAlignment.MiddleRight;
        lblMic.Visible = false;
        //
        // grpTts
        //
        grpTts.Controls.Add(txtTts);
        grpTts.Controls.Add(lblVoice);
        grpTts.Controls.Add(cmbVoice);
        grpTts.Controls.Add(lblRate);
        grpTts.Controls.Add(trkRate);
        grpTts.Controls.Add(lblVolume);
        grpTts.Controls.Add(trkVolume);
        grpTts.Controls.Add(btnSpeak);
        grpTts.Controls.Add(btnPause);
        grpTts.Controls.Add(btnStopTts);
        grpTts.Controls.Add(btnClearTts);
        grpTts.Controls.Add(btnSaveWav);
        grpTts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpTts.Location = new Point(12, 62);
        grpTts.Size = new Size(470, 545);
        grpTts.Text = "Metinden Sese (Text-to-Speech)";
        //
        // txtTts
        //
        txtTts.Font = new Font("Segoe UI", 11F);
        txtTts.HideSelection = false;
        txtTts.Location = new Point(14, 30);
        txtTts.Size = new Size(442, 250);
        txtTts.Text = "";
        //
        // lblVoice
        //
        lblVoice.Font = new Font("Segoe UI", 9.5F);
        lblVoice.Location = new Point(14, 297);
        lblVoice.Size = new Size(60, 24);
        lblVoice.Text = "Ses:";
        //
        // cmbVoice
        //
        cmbVoice.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVoice.Font = new Font("Segoe UI", 9.5F);
        cmbVoice.Location = new Point(80, 293);
        cmbVoice.Size = new Size(376, 29);
        cmbVoice.SelectedIndexChanged += CmbVoice_SelectedIndexChanged;
        //
        // lblRate
        //
        lblRate.Font = new Font("Segoe UI", 9.5F);
        lblRate.Location = new Point(14, 340);
        lblRate.Size = new Size(70, 24);
        lblRate.Text = "Hız: 0";
        //
        // trkRate
        //
        trkRate.Location = new Point(80, 332);
        trkRate.Maximum = 10;
        trkRate.Minimum = -10;
        trkRate.Size = new Size(376, 45);
        trkRate.TickFrequency = 2;
        trkRate.ValueChanged += TrkRate_ValueChanged;
        //
        // lblVolume
        //
        lblVolume.Font = new Font("Segoe UI", 9.5F);
        lblVolume.Location = new Point(14, 390);
        lblVolume.Size = new Size(70, 24);
        lblVolume.Text = "Ses: 100";
        //
        // trkVolume
        //
        trkVolume.Location = new Point(80, 382);
        trkVolume.Maximum = 100;
        trkVolume.Size = new Size(376, 45);
        trkVolume.TickFrequency = 10;
        trkVolume.Value = 100;
        trkVolume.ValueChanged += TrkVolume_ValueChanged;
        //
        // btnSpeak
        //
        btnSpeak.BackColor = Color.FromArgb(220, 235, 255);
        btnSpeak.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSpeak.Location = new Point(14, 440);
        btnSpeak.Size = new Size(140, 40);
        btnSpeak.Text = "▶ Oku";
        btnSpeak.UseVisualStyleBackColor = false;
        btnSpeak.Click += BtnSpeak_Click;
        //
        // btnPause
        //
        btnPause.Font = new Font("Segoe UI", 10F);
        btnPause.Location = new Point(165, 440);
        btnPause.Size = new Size(140, 40);
        btnPause.Text = "Duraklat";
        btnPause.UseVisualStyleBackColor = true;
        btnPause.Click += BtnPause_Click;
        //
        // btnStopTts
        //
        btnStopTts.Font = new Font("Segoe UI", 10F);
        btnStopTts.Location = new Point(316, 440);
        btnStopTts.Size = new Size(140, 40);
        btnStopTts.Text = "■ Durdur";
        btnStopTts.UseVisualStyleBackColor = true;
        btnStopTts.Click += BtnStopTts_Click;
        //
        // btnClearTts
        //
        btnClearTts.Font = new Font("Segoe UI", 10F);
        btnClearTts.Location = new Point(14, 490);
        btnClearTts.Size = new Size(140, 38);
        btnClearTts.Text = "Temizle";
        btnClearTts.UseVisualStyleBackColor = true;
        btnClearTts.Click += BtnClearTts_Click;
        //
        // btnSaveWav
        //
        btnSaveWav.Font = new Font("Segoe UI", 10F);
        btnSaveWav.Location = new Point(165, 490);
        btnSaveWav.Size = new Size(291, 38);
        btnSaveWav.Text = ".wav olarak kaydet";
        btnSaveWav.UseVisualStyleBackColor = true;
        btnSaveWav.Click += BtnSaveWav_Click;
        //
        // grpStt
        //
        grpStt.Controls.Add(lblCulture);
        grpStt.Controls.Add(cmbCulture);
        grpStt.Controls.Add(btnListen);
        grpStt.Controls.Add(btnStopListen);
        grpStt.Controls.Add(btnFromFile);
        grpStt.Controls.Add(lblSttInfo);
        grpStt.Controls.Add(lblHypothesis);
        grpStt.Controls.Add(txtStt);
        grpStt.Controls.Add(lblResults);
        grpStt.Controls.Add(lstResults);
        grpStt.Controls.Add(btnClearStt);
        grpStt.Controls.Add(btnSaveStt);
        grpStt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpStt.Location = new Point(496, 62);
        grpStt.Size = new Size(472, 545);
        grpStt.Text = "Sesten Metne (Speech-to-Text)";
        //
        // lblCulture
        //
        lblCulture.Font = new Font("Segoe UI", 9.5F);
        lblCulture.Location = new Point(14, 34);
        lblCulture.Size = new Size(110, 24);
        lblCulture.Text = "Tanıma dili:";
        //
        // cmbCulture
        //
        cmbCulture.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCulture.Font = new Font("Segoe UI", 9.5F);
        cmbCulture.Location = new Point(128, 30);
        cmbCulture.Size = new Size(330, 29);
        //
        // btnListen
        //
        btnListen.BackColor = Color.FromArgb(255, 228, 228);
        btnListen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnListen.Location = new Point(14, 70);
        btnListen.Size = new Size(170, 40);
        btnListen.Text = "🎤 Mikrofonu Dinle";
        btnListen.UseVisualStyleBackColor = false;
        btnListen.Click += BtnListen_Click;
        //
        // btnStopListen
        //
        btnStopListen.Font = new Font("Segoe UI", 10F);
        btnStopListen.Location = new Point(192, 70);
        btnStopListen.Size = new Size(110, 40);
        btnStopListen.Text = "■ Durdur";
        btnStopListen.UseVisualStyleBackColor = true;
        btnStopListen.Click += BtnStopListen_Click;
        //
        // btnFromFile
        //
        btnFromFile.Font = new Font("Segoe UI", 9.5F);
        btnFromFile.Location = new Point(310, 70);
        btnFromFile.Size = new Size(148, 40);
        btnFromFile.Text = ".wav Dosyasından";
        btnFromFile.UseVisualStyleBackColor = true;
        btnFromFile.Click += BtnFromFile_Click;
        //
        // lblSttInfo
        //
        lblSttInfo.Font = new Font("Segoe UI", 8.5F);
        lblSttInfo.ForeColor = Color.DimGray;
        lblSttInfo.Location = new Point(14, 116);
        lblSttInfo.Size = new Size(444, 20);
        lblSttInfo.Text = "Windows'ta yüklü konuşma tanıma dilleri listelenir.";
        //
        // lblHypothesis
        //
        lblHypothesis.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblHypothesis.ForeColor = Color.SteelBlue;
        lblHypothesis.Location = new Point(14, 138);
        lblHypothesis.Size = new Size(444, 20);
        //
        // txtStt
        //
        txtStt.Font = new Font("Segoe UI", 11F);
        txtStt.Location = new Point(14, 162);
        txtStt.Multiline = true;
        txtStt.ScrollBars = ScrollBars.Vertical;
        txtStt.Size = new Size(444, 150);
        //
        // lblResults
        //
        lblResults.Font = new Font("Segoe UI", 9.5F);
        lblResults.Location = new Point(14, 320);
        lblResults.Size = new Size(444, 22);
        lblResults.Text = "Zaman damgalı sonuçlar (güven %):";
        //
        // lstResults
        //
        lstResults.Font = new Font("Consolas", 9.5F);
        lstResults.HorizontalScrollbar = true;
        lstResults.IntegralHeight = false;
        lstResults.Location = new Point(14, 345);
        lstResults.Size = new Size(444, 135);
        //
        // btnClearStt
        //
        btnClearStt.Font = new Font("Segoe UI", 10F);
        btnClearStt.Location = new Point(14, 490);
        btnClearStt.Size = new Size(170, 38);
        btnClearStt.Text = "Temizle";
        btnClearStt.UseVisualStyleBackColor = true;
        btnClearStt.Click += BtnClearStt_Click;
        //
        // btnSaveStt
        //
        btnSaveStt.Font = new Font("Segoe UI", 10F);
        btnSaveStt.Location = new Point(192, 490);
        btnSaveStt.Size = new Size(266, 38);
        btnSaveStt.Text = ".txt olarak kaydet";
        btnSaveStt.UseVisualStyleBackColor = true;
        btnSaveStt.Click += BtnSaveStt_Click;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(980, 620);
        Controls.Add(pnlTop);
        Controls.Add(grpTts);
        Controls.Add(grpStt);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Speech-to-Text / Text-to-Speech";
        FormClosing += MainForm_FormClosing;
        pnlTop.ResumeLayout(false);
        grpTts.ResumeLayout(false);
        grpTts.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
        grpStt.ResumeLayout(false);
        grpStt.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlTop;
    private Label lblActive;
    private Label lblMic;
    private GroupBox grpTts;
    private RichTextBox txtTts;
    private Label lblVoice;
    private ComboBox cmbVoice;
    private Label lblRate;
    private TrackBar trkRate;
    private Label lblVolume;
    private TrackBar trkVolume;
    private Button btnSpeak;
    private Button btnPause;
    private Button btnStopTts;
    private Button btnClearTts;
    private Button btnSaveWav;
    private GroupBox grpStt;
    private Label lblCulture;
    private ComboBox cmbCulture;
    private Button btnListen;
    private Button btnStopListen;
    private Button btnFromFile;
    private Label lblSttInfo;
    private Label lblHypothesis;
    private TextBox txtStt;
    private Label lblResults;
    private ListBox lstResults;
    private Button btnClearStt;
    private Button btnSaveStt;
}
