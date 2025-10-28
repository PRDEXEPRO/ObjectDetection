using System;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using ObjScanner.Core;
using ObjScanner.UI;
using ObjScanner.Models;

namespace ObjScanner
{
    public partial class MainForm : Form
    {
        private ObjectDetector detector;
        private CameraManager cameraManager;
        private DetectionSettings settings;
        
        // UI Controls
        private PictureBox videoDisplay;
        private Panel controlPanel;
        private Button startButton;
        private Button stopButton;
        private Button settingsButton;
        private ComboBox detectionMethodCombo;
        private Label statusLabel;
        private TrackBar thresholdTrackBar;
        private Label thresholdLabel;
        private CheckBox showContoursCheckBox;
        private CheckBox showBoundingBoxesCheckBox;
        private CheckBox showLabelsCheckBox;
        private ListBox detectedObjectsList;
        private Label categoryStatsLabel;
        private System.Windows.Forms.Timer updateTimer;

        public MainForm()
        {
            InitializeComponent();
            InitializeDetector();
            SetupUI();
            SetupEventHandlers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Gelişmiş Nesne Algılama Programı v1.0";
            this.Size = new System.Drawing.Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.ForeColor = Color.White;
            
            this.ResumeLayout(false);
        }

        private void InitializeDetector()
        {
            detector = new ObjectDetector();
            cameraManager = new CameraManager();
            settings = new DetectionSettings();
        }


        private void SetupUI()
        {
            // Video display
            videoDisplay = new PictureBox
            {
                Size = new System.Drawing.Size(800, 600),
                Location = new System.Drawing.Point(10, 10),
                BackColor = Color.Black,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            this.Controls.Add(videoDisplay);

            // Control panel
            controlPanel = new Panel
            {
                Size = new System.Drawing.Size(350, 600),
                Location = new System.Drawing.Point(820, 10),
                BackColor = Color.FromArgb(37, 37, 38),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            this.Controls.Add(controlPanel);

            SetupControlPanel();
        }

        private void SetupControlPanel()
        {
            int yPos = 20;
            int spacing = 50;

            // Start/Stop buttons
            startButton = new Button
            {
                Text = "Başlat",
                Size = new System.Drawing.Size(100, 35),
                Location = new System.Drawing.Point(20, yPos),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            controlPanel.Controls.Add(startButton);

            stopButton = new Button
            {
                Text = "Durdur",
                Size = new System.Drawing.Size(100, 35),
                Location = new System.Drawing.Point(130, yPos),
                BackColor = Color.FromArgb(196, 43, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            controlPanel.Controls.Add(stopButton);

            settingsButton = new Button
            {
                Text = "Ayarlar",
                Size = new System.Drawing.Size(100, 35),
                Location = new System.Drawing.Point(240, yPos),
                BackColor = Color.FromArgb(107, 107, 107),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            controlPanel.Controls.Add(settingsButton);

            yPos += spacing;

            // Detection method selection
            Label methodLabel = new Label
            {
                Text = "Algılama Yöntemi:",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(150, 20),
                ForeColor = Color.White
            };
            controlPanel.Controls.Add(methodLabel);

            detectionMethodCombo = new ComboBox
            {
                Location = new System.Drawing.Point(20, yPos + 25),
                Size = new System.Drawing.Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White
            };
            detectionMethodCombo.Items.AddRange(new string[] 
            {
                "Genel Nesne Algılama",
                "Şekil Tabanlı Algılama",
                "Renk Tabanlı Algılama",
                "Boyut Tabanlı Algılama",
                "Karmaşık Nesne Algılama",
                "Akıllı Nesne Sınıflandırma",
                "İsim Tabanlı Algılama"
            });
            detectionMethodCombo.SelectedIndex = 0;
            detectionMethodCombo.MouseWheel += DetectionMethodCombo_MouseWheel;
            controlPanel.Controls.Add(detectionMethodCombo);

            yPos += spacing + 30;

            // Threshold control
            thresholdLabel = new Label
            {
                Text = $"Eşik Değeri: {settings.Threshold}",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(150, 20),
                ForeColor = Color.White
            };
            controlPanel.Controls.Add(thresholdLabel);

            thresholdTrackBar = new TrackBar
            {
                Location = new System.Drawing.Point(20, yPos + 25),
                Size = new System.Drawing.Size(300, 45),
                Minimum = 0,
                Maximum = 255,
                Value = settings.Threshold,
                TickFrequency = 25,
                BackColor = Color.FromArgb(60, 60, 60)
            };
            controlPanel.Controls.Add(thresholdTrackBar);

            yPos += spacing + 20;

            // Checkboxes for display options
            showContoursCheckBox = new CheckBox
            {
                Text = "Konturları Göster",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.ShowContours
            };
            controlPanel.Controls.Add(showContoursCheckBox);

            yPos += 30;

            showBoundingBoxesCheckBox = new CheckBox
            {
                Text = "Sınır Kutularını Göster",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.ShowBoundingBoxes
            };
            controlPanel.Controls.Add(showBoundingBoxesCheckBox);

            yPos += 30;

            showLabelsCheckBox = new CheckBox
            {
                Text = "Etiketleri Göster",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(200, 20),
                ForeColor = Color.White,
                Checked = settings.ShowLabels
            };
            controlPanel.Controls.Add(showLabelsCheckBox);

            yPos += 50;

            // Detected objects list
            Label objectsLabel = new Label
            {
                Text = "Algılanan Nesneler:",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(150, 20),
                ForeColor = Color.White
            };
            controlPanel.Controls.Add(objectsLabel);

            detectedObjectsList = new ListBox
            {
                Location = new System.Drawing.Point(20, yPos + 25),
                Size = new System.Drawing.Size(300, 150),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            controlPanel.Controls.Add(detectedObjectsList);

            yPos += 200;

            // Category statistics
            Label categoryLabel = new Label
            {
                Text = "Kategori İstatistikleri:",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(150, 20),
                ForeColor = Color.White
            };
            controlPanel.Controls.Add(categoryLabel);

            categoryStatsLabel = new Label
            {
                Text = "Henüz nesne algılanmadı",
                Location = new System.Drawing.Point(20, yPos + 25),
                Size = new System.Drawing.Size(300, 100),
                ForeColor = Color.LightGreen,
                BackColor = Color.FromArgb(40, 40, 40),
                BorderStyle = BorderStyle.FixedSingle
            };
            controlPanel.Controls.Add(categoryStatsLabel);

            yPos += 140;

            // Status label
            statusLabel = new Label
            {
                Text = "Hazır",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(300, 20),
                ForeColor = Color.LightGreen,
                TextAlign = ContentAlignment.MiddleLeft
            };
            controlPanel.Controls.Add(statusLabel);

            // Update timer
            updateTimer = new System.Windows.Forms.Timer
            {
                Interval = 33 // ~30 FPS
            };
        }

        private void SetupEventHandlers()
        {
            startButton.Click += StartButton_Click;
            stopButton.Click += StopButton_Click;
            settingsButton.Click += SettingsButton_Click;
            thresholdTrackBar.ValueChanged += ThresholdTrackBar_ValueChanged;
            detectionMethodCombo.SelectedIndexChanged += DetectionMethodCombo_SelectedIndexChanged;
            showContoursCheckBox.CheckedChanged += ShowContoursCheckBox_CheckedChanged;
            showBoundingBoxesCheckBox.CheckedChanged += ShowBoundingBoxesCheckBox_CheckedChanged;
            showLabelsCheckBox.CheckedChanged += ShowLabelsCheckBox_CheckedChanged;
            updateTimer.Tick += UpdateTimer_Tick;
            
            this.FormClosing += MainForm_FormClosing;
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            try
            {
                cameraManager.StartCamera();
                detector.Initialize(detectionMethodCombo.SelectedIndex);
                updateTimer.Start();
                
                startButton.Enabled = false;
                stopButton.Enabled = true;
                statusLabel.Text = "Kamera başlatıldı";
                statusLabel.ForeColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kamera başlatılamadı: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            updateTimer.Stop();
            cameraManager.StopCamera();
            detector.Dispose();
            
            startButton.Enabled = true;
            stopButton.Enabled = false;
            statusLabel.Text = "Durduruldu";
            statusLabel.ForeColor = Color.Orange;
            
            videoDisplay.Image = null;
            detectedObjectsList.Items.Clear();
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm(settings))
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    settings = settingsForm.Settings;
                    detector.UpdateSettings(settings);
                }
            }
        }

        private void ThresholdTrackBar_ValueChanged(object sender, EventArgs e)
        {
            settings.Threshold = thresholdTrackBar.Value;
            thresholdLabel.Text = $"Eşik Değeri: {settings.Threshold}";
            detector.UpdateSettings(settings);
        }

        private void DetectionMethodCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            detector.UpdateDetectionMethod(detectionMethodCombo.SelectedIndex);
        }

        private void ShowContoursCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.ShowContours = showContoursCheckBox.Checked;
            detector.UpdateSettings(settings);
        }

        private void ShowBoundingBoxesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.ShowBoundingBoxes = showBoundingBoxesCheckBox.Checked;
            detector.UpdateSettings(settings);
        }

        private void ShowLabelsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            settings.ShowLabels = showLabelsCheckBox.Checked;
            detector.UpdateSettings(settings);
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            if (cameraManager.IsRunning)
            {
                var frame = cameraManager.GetCurrentFrame();
                if (frame != null)
                {
                    var processedFrame = detector.ProcessFrame(frame);
                    var detectedObjects = detector.GetLastDetectedObjects();
                    
                    // Update video display
                    videoDisplay.Image = processedFrame.ToBitmap();
                    
                    // Update detected objects list
                    detectedObjectsList.Items.Clear();
                    foreach (var obj in detectedObjects)
                    {
                        detectedObjectsList.Items.Add($"{obj.Type}: {obj.Confidence:F2}%");
                    }
                    
                    // Update category statistics
                    categoryStatsLabel.Text = detector.GetCategoryStatistics();
                    
                    statusLabel.Text = $"Algılanan nesne sayısı: {detectedObjects.Count}";
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            updateTimer?.Stop();
            cameraManager?.StopCamera();
            detector?.Dispose();
        }

        // Detection method combo mouse wheel ile ileri-geri
        private void DetectionMethodCombo_MouseWheel(object sender, MouseEventArgs e)
        {
            if (settings.EnableMouseWheelScrolling)
            {
                int currentIndex = detectionMethodCombo.SelectedIndex;
                
                if (e.Delta > 0) // Yukarı kaydırma - ileri
                {
                    currentIndex++;
                    if (currentIndex >= detectionMethodCombo.Items.Count)
                        currentIndex = 0;
                }
                else // Aşağı kaydırma - geri
                {
                    currentIndex--;
                    if (currentIndex < 0)
                        currentIndex = detectionMethodCombo.Items.Count - 1;
                }
                
                // Algılama yöntemini güncelle
                detectionMethodCombo.SelectedIndex = currentIndex;
                detector.UpdateDetectionMethod(currentIndex);
                
                statusLabel.Text = $"Algılama Yöntemi: {detectionMethodCombo.Items[currentIndex]}";
            }
        }
    }
}
