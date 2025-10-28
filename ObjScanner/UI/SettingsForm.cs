using System;
using System.Drawing;
using System.Windows.Forms;
using ObjScanner.Models;

namespace ObjScanner.UI
{
    public partial class SettingsForm : Form
    {
        private DetectionSettings settings;
        private DetectionSettings originalSettings;

        // UI Controls
        private TabControl tabControl;
        private TabPage generalTab;
        private TabPage displayTab;
        private TabPage advancedTab;

        // General Tab Controls
        private TrackBar thresholdTrackBar;
        private Label thresholdLabel;
        private NumericUpDown minObjectSizeNumeric;
        private NumericUpDown maxObjectSizeNumeric;
        private TrackBar minConfidenceTrackBar;
        private Label minConfidenceLabel;

        // Display Tab Controls
        private CheckBox showContoursCheckBox;
        private CheckBox showBoundingBoxesCheckBox;
        private CheckBox showLabelsCheckBox;
        private CheckBox showConfidenceCheckBox;
        private CheckBox enableMouseWheelScrollingCheckBox;

        // Advanced Tab Controls
        private CheckBox enableTrackingCheckBox;
        private NumericUpDown trackingHistoryNumeric;
        private CheckBox saveDetectionsCheckBox;
        private TextBox savePathTextBox;
        private Button browsePathButton;

        // Buttons
        private Button okButton;
        private Button cancelButton;
        private Button resetButton;

        public DetectionSettings Settings => settings;

        public SettingsForm(DetectionSettings currentSettings)
        {
            settings = currentSettings.Clone();
            originalSettings = currentSettings;
            InitializeComponent();
            SetupUI();
            LoadSettings();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = "Algılama Ayarları";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.ForeColor = Color.White;

            this.ResumeLayout(false);
        }

        private void SetupUI()
        {
            // Tab Control
            tabControl = new TabControl
            {
                Location = new Point(10, 10),
                Size = new Size(460, 300),
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.White
            };
            this.Controls.Add(tabControl);

            SetupGeneralTab();
            SetupDisplayTab();
            SetupAdvancedTab();

            // Buttons
            SetupButtons();
        }

        private void SetupGeneralTab()
        {
            generalTab = new TabPage("Genel");
            generalTab.BackColor = Color.FromArgb(45, 45, 48);
            generalTab.ForeColor = Color.White;
            tabControl.TabPages.Add(generalTab);

            int yPos = 20;

            // Threshold
            thresholdLabel = new Label
            {
                Text = $"Eşik Değeri: {settings.Threshold}",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White
            };
            generalTab.Controls.Add(thresholdLabel);

            thresholdTrackBar = new TrackBar
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(400, 45),
                Minimum = 0,
                Maximum = 255,
                Value = settings.Threshold,
                TickFrequency = 25,
                BackColor = Color.FromArgb(60, 60, 60)
            };
            generalTab.Controls.Add(thresholdTrackBar);

            yPos += 80;

            // Min Object Size
            Label minSizeLabel = new Label
            {
                Text = "Minimum Nesne Boyutu:",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White
            };
            generalTab.Controls.Add(minSizeLabel);

            minObjectSizeNumeric = new NumericUpDown
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(100, 20),
                Minimum = 10,
                Maximum = 1000,
                Value = settings.MinObjectSize,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White
            };
            generalTab.Controls.Add(minObjectSizeNumeric);

            yPos += 60;

            // Max Object Size
            Label maxSizeLabel = new Label
            {
                Text = "Maksimum Nesne Boyutu:",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White
            };
            generalTab.Controls.Add(maxSizeLabel);

            maxObjectSizeNumeric = new NumericUpDown
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(100, 20),
                Minimum = 100,
                Maximum = 5000,
                Value = settings.MaxObjectSize,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White
            };
            generalTab.Controls.Add(maxObjectSizeNumeric);

            yPos += 60;

            // Min Confidence
            minConfidenceLabel = new Label
            {
                Text = $"Minimum Güven: {settings.MinConfidence:F2}",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White
            };
            generalTab.Controls.Add(minConfidenceLabel);

            minConfidenceTrackBar = new TrackBar
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(400, 45),
                Minimum = 0,
                Maximum = 100,
                Value = (int)(settings.MinConfidence * 100),
                TickFrequency = 10,
                BackColor = Color.FromArgb(60, 60, 60)
            };
            generalTab.Controls.Add(minConfidenceTrackBar);
        }

        private void SetupDisplayTab()
        {
            displayTab = new TabPage("Görüntüleme");
            displayTab.BackColor = Color.FromArgb(45, 45, 48);
            displayTab.ForeColor = Color.White;
            tabControl.TabPages.Add(displayTab);

            int yPos = 20;

            showContoursCheckBox = new CheckBox
            {
                Text = "Konturları Göster",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.ShowContours
            };
            displayTab.Controls.Add(showContoursCheckBox);

            yPos += 40;

            showBoundingBoxesCheckBox = new CheckBox
            {
                Text = "Sınır Kutularını Göster",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.ShowBoundingBoxes
            };
            displayTab.Controls.Add(showBoundingBoxesCheckBox);

            yPos += 40;

            showLabelsCheckBox = new CheckBox
            {
                Text = "Etiketleri Göster",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.ShowLabels
            };
            displayTab.Controls.Add(showLabelsCheckBox);

            yPos += 40;

            showConfidenceCheckBox = new CheckBox
            {
                Text = "Güven Değerlerini Göster",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.ShowConfidence
            };
            displayTab.Controls.Add(showConfidenceCheckBox);

            yPos += 40;

            enableMouseWheelScrollingCheckBox = new CheckBox
            {
                Text = "Mouse Tekerleği ile Kaydırma",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.EnableMouseWheelScrolling
            };
            enableMouseWheelScrollingCheckBox.CheckedChanged += EnableMouseWheelScrollingCheckBox_CheckedChanged;
            displayTab.Controls.Add(enableMouseWheelScrollingCheckBox);
        }

        private void SetupAdvancedTab()
        {
            advancedTab = new TabPage("Gelişmiş");
            advancedTab.BackColor = Color.FromArgb(45, 45, 48);
            advancedTab.ForeColor = Color.White;
            tabControl.TabPages.Add(advancedTab);

            int yPos = 20;

            // Tracking
            enableTrackingCheckBox = new CheckBox
            {
                Text = "Nesne Takibini Etkinleştir",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.EnableTracking
            };
            advancedTab.Controls.Add(enableTrackingCheckBox);

            yPos += 40;

            Label trackingHistoryLabel = new Label
            {
                Text = "Takip Geçmişi:",
                Location = new Point(20, yPos),
                Size = new Size(150, 20),
                ForeColor = Color.White
            };
            advancedTab.Controls.Add(trackingHistoryLabel);

            trackingHistoryNumeric = new NumericUpDown
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(100, 20),
                Minimum = 5,
                Maximum = 50,
                Value = settings.TrackingHistory,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White
            };
            advancedTab.Controls.Add(trackingHistoryNumeric);

            yPos += 80;

            // Save Detections
            saveDetectionsCheckBox = new CheckBox
            {
                Text = "Algılamaları Kaydet",
                Location = new Point(20, yPos),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.SaveDetections
            };
            advancedTab.Controls.Add(saveDetectionsCheckBox);

            yPos += 40;

            Label savePathLabel = new Label
            {
                Text = "Kayıt Yolu:",
                Location = new Point(20, yPos),
                Size = new Size(100, 20),
                ForeColor = Color.White
            };
            advancedTab.Controls.Add(savePathLabel);

            savePathTextBox = new TextBox
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(300, 20),
                Text = settings.SavePath,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White
            };
            advancedTab.Controls.Add(savePathTextBox);

            browsePathButton = new Button
            {
                Text = "Gözat",
                Location = new Point(330, yPos + 23),
                Size = new Size(80, 25),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            advancedTab.Controls.Add(browsePathButton);
        }

        private void SetupButtons()
        {
            okButton = new Button
            {
                Text = "Tamam",
                Location = new Point(300, 320),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            this.Controls.Add(okButton);

            cancelButton = new Button
            {
                Text = "İptal",
                Location = new Point(390, 320),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(107, 107, 107),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(cancelButton);

            resetButton = new Button
            {
                Text = "Sıfırla",
                Location = new Point(10, 320),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(196, 43, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            this.Controls.Add(resetButton);

            SetupEventHandlers();
        }

        private void SetupEventHandlers()
        {
            thresholdTrackBar.ValueChanged += ThresholdTrackBar_ValueChanged;
            minConfidenceTrackBar.ValueChanged += MinConfidenceTrackBar_ValueChanged;
            minObjectSizeNumeric.ValueChanged += MinObjectSizeNumeric_ValueChanged;
            maxObjectSizeNumeric.ValueChanged += MaxObjectSizeNumeric_ValueChanged;
            showContoursCheckBox.CheckedChanged += ShowContoursCheckBox_CheckedChanged;
            showBoundingBoxesCheckBox.CheckedChanged += ShowBoundingBoxesCheckBox_CheckedChanged;
            showLabelsCheckBox.CheckedChanged += ShowLabelsCheckBox_CheckedChanged;
            showConfidenceCheckBox.CheckedChanged += ShowConfidenceCheckBox_CheckedChanged;
            enableTrackingCheckBox.CheckedChanged += EnableTrackingCheckBox_CheckedChanged;
            trackingHistoryNumeric.ValueChanged += TrackingHistoryNumeric_ValueChanged;
            saveDetectionsCheckBox.CheckedChanged += SaveDetectionsCheckBox_CheckedChanged;
            savePathTextBox.TextChanged += SavePathTextBox_TextChanged;
            browsePathButton.Click += BrowsePathButton_Click;
            resetButton.Click += ResetButton_Click;
        }

        private void LoadSettings()
        {
            thresholdTrackBar.Value = settings.Threshold;
            minConfidenceTrackBar.Value = (int)(settings.MinConfidence * 100);
            minObjectSizeNumeric.Value = settings.MinObjectSize;
            maxObjectSizeNumeric.Value = settings.MaxObjectSize;
            showContoursCheckBox.Checked = settings.ShowContours;
            showBoundingBoxesCheckBox.Checked = settings.ShowBoundingBoxes;
            showLabelsCheckBox.Checked = settings.ShowLabels;
            showConfidenceCheckBox.Checked = settings.ShowConfidence;
            enableMouseWheelScrollingCheckBox.Checked = settings.EnableMouseWheelScrolling;
            enableTrackingCheckBox.Checked = settings.EnableTracking;
            trackingHistoryNumeric.Value = settings.TrackingHistory;
            saveDetectionsCheckBox.Checked = settings.SaveDetections;
            savePathTextBox.Text = settings.SavePath;
        }

        private void ThresholdTrackBar_ValueChanged(object sender, EventArgs e)
        {
            settings.Threshold = thresholdTrackBar.Value;
            thresholdLabel.Text = $"Eşik Değeri: {settings.Threshold}";
        }

        private void MinConfidenceTrackBar_ValueChanged(object sender, EventArgs e)
        {
            settings.MinConfidence = minConfidenceTrackBar.Value / 100.0f;
            minConfidenceLabel.Text = $"Minimum Güven: {settings.MinConfidence:F2}";
        }

        private void MinObjectSizeNumeric_ValueChanged(object sender, EventArgs e)
        {
            settings.MinObjectSize = (int)minObjectSizeNumeric.Value;
        }

        private void MaxObjectSizeNumeric_ValueChanged(object sender, EventArgs e)
        {
            settings.MaxObjectSize = (int)maxObjectSizeNumeric.Value;
        }

        private void ShowContoursCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.ShowContours = showContoursCheckBox.Checked;
        }

        private void ShowBoundingBoxesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.ShowBoundingBoxes = showBoundingBoxesCheckBox.Checked;
        }

        private void ShowLabelsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.ShowLabels = showLabelsCheckBox.Checked;
        }

        private void ShowConfidenceCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.ShowConfidence = showConfidenceCheckBox.Checked;
        }

        private void EnableMouseWheelScrollingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.EnableMouseWheelScrolling = enableMouseWheelScrollingCheckBox.Checked;
        }

        private void EnableTrackingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.EnableTracking = enableTrackingCheckBox.Checked;
        }

        private void TrackingHistoryNumeric_ValueChanged(object sender, EventArgs e)
        {
            settings.TrackingHistory = (int)trackingHistoryNumeric.Value;
        }

        private void SaveDetectionsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.SaveDetections = saveDetectionsCheckBox.Checked;
        }

        private void SavePathTextBox_TextChanged(object sender, EventArgs e)
        {
            settings.SavePath = savePathTextBox.Text;
        }

        private void BrowsePathButton_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Algılama kayıtları için klasör seçin";
                folderDialog.SelectedPath = settings.SavePath;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    settings.SavePath = folderDialog.SelectedPath;
                    savePathTextBox.Text = settings.SavePath;
                }
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Tüm ayarları varsayılan değerlere sıfırlamak istediğinizden emin misiniz?",
                "Ayarları Sıfırla", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                settings = new DetectionSettings();
                LoadSettings();
            }
        }
    }
}
