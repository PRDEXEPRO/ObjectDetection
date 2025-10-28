using System;
using System.Drawing;

namespace ObjScanner.Models
{
    public class DetectedObject
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public float Confidence { get; set; }
        public Rectangle BoundingBox { get; set; }
        public Point Center { get; set; }
        public DateTime DetectionTime { get; set; }
        public DateTime FirstSeen { get; set; }
        public DateTime LastSeen { get; set; }

        public DetectedObject()
        {
            DetectionTime = DateTime.Now;
            FirstSeen = DateTime.Now;
            LastSeen = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Type} - Güven: {Confidence:F1}% - Konum: ({Center.X}, {Center.Y})";
        }
    }

    public class DetectionSettings
    {
        public int Threshold { get; set; } = 127;
        public bool ShowContours { get; set; } = true;
        public bool ShowBoundingBoxes { get; set; } = true;
        public bool ShowLabels { get; set; } = true;
        public bool ShowConfidence { get; set; } = true;
        public int MinObjectSize { get; set; } = 30;
        public int MaxObjectSize { get; set; } = 1000;
        public float MinConfidence { get; set; } = 0.5f;
        public bool EnableTracking { get; set; } = false;
        public bool EnableMouseWheelScrolling { get; set; } = true;
        public int TrackingHistory { get; set; } = 10;
        public bool SaveDetections { get; set; } = false;
        public string SavePath { get; set; } = "Detections";

        public DetectionSettings()
        {
            // Varsayılan ayarlar
        }

        public DetectionSettings Clone()
        {
            return new DetectionSettings
            {
                Threshold = this.Threshold,
                ShowContours = this.ShowContours,
                ShowBoundingBoxes = this.ShowBoundingBoxes,
                ShowLabels = this.ShowLabels,
                ShowConfidence = this.ShowConfidence,
                MinObjectSize = this.MinObjectSize,
                MaxObjectSize = this.MaxObjectSize,
                MinConfidence = this.MinConfidence,
                EnableTracking = this.EnableTracking,
                EnableMouseWheelScrolling = this.EnableMouseWheelScrolling,
                TrackingHistory = this.TrackingHistory,
                SaveDetections = this.SaveDetections,
                SavePath = this.SavePath
            };
        }
    }

    public class DetectionStatistics
    {
        public int TotalDetections { get; set; }
        public int DetectionsPerSecond { get; set; }
        public float AverageConfidence { get; set; }
        public string MostDetectedType { get; set; }
        public DateTime SessionStartTime { get; set; }
        public TimeSpan SessionDuration => DateTime.Now - SessionStartTime;

        public DetectionStatistics()
        {
            SessionStartTime = DateTime.Now;
            TotalDetections = 0;
            DetectionsPerSecond = 0;
            AverageConfidence = 0;
            MostDetectedType = "Bilinmiyor";
        }
    }
}
