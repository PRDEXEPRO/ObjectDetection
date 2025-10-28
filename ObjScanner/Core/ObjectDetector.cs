using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using OpenCvSharp;
using ObjScanner.Models;

namespace ObjScanner.Core
{
    public class ObjectDetector : IDisposable
    {
        private DetectionSettings settings;
        private int currentMethod;
        private List<DetectedObject> lastDetectedObjects;
        private List<DetectedObject> persistentObjects;
        private int nextObjectId;
        private Dictionary<string, int> categoryCounts;
        private int lastMethod;
        
        // OpenCV objects for different detection methods
        private CascadeClassifier faceCascade = null!;
        private HOGDescriptor hogDescriptor = null!;
        private Mat templateImage = null!;
        private bool isInitialized;

        public ObjectDetector()
        {
            settings = new DetectionSettings();
            lastDetectedObjects = new List<DetectedObject>();
            persistentObjects = new List<DetectedObject>();
            nextObjectId = 1;
            categoryCounts = new Dictionary<string, int>();
            lastMethod = -1;
            isInitialized = false;
        }

        public void Initialize(int detectionMethod)
        {
            // Kategori değiştiğinde sayıları sıfırla
            if (lastMethod != detectionMethod)
            {
                categoryCounts.Clear();
                persistentObjects.Clear();
                nextObjectId = 1;
                lastMethod = detectionMethod;
            }
            
            currentMethod = detectionMethod;
            
            try
            {
                switch (detectionMethod)
                {
                    case 0: // Genel Nesne Algılama
                        InitializeGeneralObjectDetection();
                        break;
                    case 1: // Şekil Tabanlı Algılama
                        InitializeShapeBasedDetection();
                        break;
                    case 2: // Renk Tabanlı Algılama
                        InitializeColorBasedDetection();
                        break;
                    case 3: // Boyut Tabanlı Algılama
                        InitializeSizeBasedDetection();
                        break;
                    case 4: // Karmaşık Nesne Algılama
                        InitializeComplexObjectDetection();
                        break;
                    case 5: // Akıllı Nesne Sınıflandırma
                        InitializeSmartClassification();
                        break;
                    case 6: // İsim Tabanlı Algılama
                        InitializeNameBasedDetection();
                        break;
                }
                
                isInitialized = true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Algılama yöntemi başlatılamadı: {ex.Message}");
            }
        }

        private void InitializeGeneralObjectDetection()
        {
            // Genel nesne algılama için temel parametreler
            // Tüm nesne türlerini kapsayan geniş aralık
        }

        private void InitializeShapeBasedDetection()
        {
            // Şekil tabanlı algılama için parametreler
            // Dairesel, dikdörtgen, üçgen vb. şekiller
        }

        private void InitializeColorBasedDetection()
        {
            // Renk tabanlı algılama için parametreler
            // HSV renk uzayında çoklu renk algılama
        }

        private void InitializeSizeBasedDetection()
        {
            // Boyut tabanlı algılama için parametreler
            // Küçük, orta, büyük nesne kategorileri
        }

        private void InitializeComplexObjectDetection()
        {
            // Karmaşık nesne algılama için parametreler
            // Çoklu özellik analizi
        }

        private void InitializeSmartClassification()
        {
            // Akıllı sınıflandırma için parametreler
            // Makine öğrenmesi benzeri yaklaşım
        }

        private void InitializeNameBasedDetection()
        {
            // İsim tabanlı algılama için parametreler
            // Gerçek nesne isimlerini tanıma sistemi
        }

        public Mat ProcessFrame(Mat inputFrame)
        {
            if (!isInitialized || inputFrame == null)
                return inputFrame?.Clone();

            Mat processedFrame = inputFrame.Clone();
            
            // Yeni algılamalar için geçici liste
            List<DetectedObject> currentFrameObjects = new List<DetectedObject>();

            try
            {
                switch (currentMethod)
                {
                    case 0:
                        DetectGeneralObjects(processedFrame, currentFrameObjects);
                        break;
                    case 1:
                        DetectShapeBasedObjects(processedFrame, currentFrameObjects);
                        break;
                    case 2:
                        DetectColorBasedObjects(processedFrame, currentFrameObjects);
                        break;
                    case 3:
                        DetectSizeBasedObjects(processedFrame, currentFrameObjects);
                        break;
                    case 4:
                        DetectComplexObjects(processedFrame, currentFrameObjects);
                        break;
                    case 5:
                        DetectSmartClassifiedObjects(processedFrame, currentFrameObjects);
                        break;
                    case 6:
                        DetectNameBasedObjects(processedFrame, currentFrameObjects);
                        break;
                }
                
                // Nesne takip sistemi - yeni nesneleri kalıcı listeye ekle
                UpdatePersistentObjects(currentFrameObjects);
                
                // Son algılanan nesneleri güncelle
                lastDetectedObjects = new List<DetectedObject>(persistentObjects);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Algılama hatası: {ex.Message}");
            }

            return processedFrame;
        }

        private void UpdatePersistentObjects(List<DetectedObject> currentFrameObjects)
        {
            // Mevcut nesneleri güncelle veya yeni nesneleri ekle
            foreach (var currentObj in currentFrameObjects)
            {
                bool foundMatch = false;
                
                // Mevcut nesnelerle karşılaştır
                foreach (var persistentObj in persistentObjects)
                {
                    if (IsSameObject(currentObj, persistentObj))
                    {
                        // Aynı nesne - pozisyonu ve güvenini güncelle
                        persistentObj.BoundingBox = currentObj.BoundingBox;
                        persistentObj.Center = currentObj.Center;
                        persistentObj.Confidence = Math.Max(persistentObj.Confidence, currentObj.Confidence);
                        persistentObj.LastSeen = DateTime.Now;
                        foundMatch = true;
                        break;
                    }
                }
                
                // Yeni nesne - kalıcı listeye ekle
                if (!foundMatch)
                {
                    currentObj.Id = nextObjectId++;
                    currentObj.FirstSeen = DateTime.Now;
                    currentObj.LastSeen = DateTime.Now;
                    persistentObjects.Add(currentObj);
                    
                    // Kategori sayısını güncelle
                    UpdateCategoryCount(currentObj.Type);
                }
            }
            
            // Eski nesneleri temizle (30 saniye görünmeyenler)
            var cutoffTime = DateTime.Now.AddSeconds(-30);
            var removedObjects = persistentObjects.Where(obj => obj.LastSeen < cutoffTime).ToList();
            foreach (var removedObj in removedObjects)
            {
                persistentObjects.Remove(removedObj);
                DecreaseCategoryCount(removedObj.Type);
            }
        }
        
        private void UpdateCategoryCount(string objectType)
        {
            if (categoryCounts.ContainsKey(objectType))
            {
                categoryCounts[objectType]++;
            }
            else
            {
                categoryCounts[objectType] = 1;
            }
        }
        
        private void DecreaseCategoryCount(string objectType)
        {
            if (categoryCounts.ContainsKey(objectType) && categoryCounts[objectType] > 0)
            {
                categoryCounts[objectType]--;
                if (categoryCounts[objectType] == 0)
                {
                    categoryCounts.Remove(objectType);
                }
            }
        }
        
        private bool IsSameObject(DetectedObject obj1, DetectedObject obj2)
        {
            // Aynı nesne kontrolü - pozisyon ve tür bazında
            double distance = Math.Sqrt(Math.Pow(obj1.Center.X - obj2.Center.X, 2) + 
                                      Math.Pow(obj1.Center.Y - obj2.Center.Y, 2));
            
            // Aynı tür ve yakın pozisyon
            return obj1.Type == obj2.Type && distance < 100;
        }

        private void DetectGeneralObjects(Mat frame, List<DetectedObject> currentFrameObjects)
        {
            // Genel nesne algılama - tüm nesne türlerini kapsar
            Mat grayFrame = new Mat();
            Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);
            
            // Gürültü azaltma
            Mat blurred = new Mat();
            Cv2.GaussianBlur(grayFrame, blurred, new OpenCvSharp.Size(5, 5), 0);
            
            // Threshold kullanarak binary frame oluştur
            Mat binaryFrame = new Mat();
            Cv2.Threshold(blurred, binaryFrame, settings.Threshold, 255, ThresholdTypes.Binary);
            
            // Morfolojik işlemler
            Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(3, 3));
            Mat morphed = new Mat();
            Cv2.MorphologyEx(binaryFrame, morphed, MorphTypes.Close, kernel);

            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(morphed, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > settings.MinObjectSize && area < settings.MaxObjectSize)
                {
                    Rect boundingRect = Cv2.BoundingRect(contour);
                    
                    // Nesne özelliklerini analiz et
                    var objectFeatures = AnalyzeObjectFeatures(frame, contour, boundingRect);
                    
                    if (objectFeatures.Confidence > settings.MinConfidence)
                    {
                        var detectedObj = new DetectedObject
                        {
                            Type = objectFeatures.ObjectType,
                            Confidence = objectFeatures.Confidence,
                            BoundingBox = new System.Drawing.Rectangle(boundingRect.X, boundingRect.Y, boundingRect.Width, boundingRect.Height),
                            Center = new System.Drawing.Point(boundingRect.X + boundingRect.Width / 2, boundingRect.Y + boundingRect.Height / 2)
                        };
                        currentFrameObjects.Add(detectedObj);

                        if (settings.ShowBoundingBoxes)
                        {
                            Cv2.Rectangle(frame, boundingRect, objectFeatures.Color, 2);
                        }
                        if (settings.ShowLabels)
                        {
                            Cv2.PutText(frame, $"{objectFeatures.ObjectType}: {detectedObj.Confidence:F0}%", 
                                new OpenCvSharp.Point(boundingRect.X, boundingRect.Y - 10),
                                HersheyFonts.HersheySimplex, 0.5, objectFeatures.Color, 2);
                        }
                    }
                }
            }

            grayFrame.Dispose();
            blurred.Dispose();
            binaryFrame.Dispose();
            kernel.Dispose();
            morphed.Dispose();
        }

        private (string ObjectType, float Confidence, Scalar Color) AnalyzeObjectFeatures(Mat frame, OpenCvSharp.Point[] contour, Rect boundingRect)
        {
            double area = Cv2.ContourArea(contour);
            double perimeter = Cv2.ArcLength(contour, true);
            
            // Temel özellikler
            double aspectRatio = (double)boundingRect.Width / boundingRect.Height;
            double circularity = 4 * Math.PI * area / (perimeter * perimeter);
            double rectangularity = area / (boundingRect.Width * boundingRect.Height);
            
            // Renk analizi
            Mat roi = frame[boundingRect];
            Scalar meanColor = Cv2.Mean(roi);
            double brightness = (meanColor.Val0 + meanColor.Val1 + meanColor.Val2) / 3;
            
            // Nesne sınıflandırması
            string objectType = "Genel Nesne";
            float confidence = 50f;
            Scalar color = Scalar.White;
            
            // Şekil tabanlı sınıflandırma
            if (circularity > 0.8)
            {
                objectType = "Dairesel Nesne";
                confidence = 75f;
                color = Scalar.Cyan;
            }
            else if (rectangularity > 0.8)
            {
                objectType = "Dikdörtgen Nesne";
                confidence = 70f;
                color = Scalar.Green;
            }
            else if (aspectRatio > 2.0 || aspectRatio < 0.5)
            {
                objectType = "Uzun Nesne";
                confidence = 65f;
                color = Scalar.Blue;
            }
            
            // Boyut tabanlı sınıflandırma
            if (area > 50000)
            {
                objectType = "Büyük " + objectType;
                confidence += 10f;
            }
            else if (area < 2000)
            {
                objectType = "Küçük " + objectType;
                confidence += 5f;
            }
            
            // Parlaklık tabanlı sınıflandırma
            if (brightness > 150)
            {
                objectType = "Parlak " + objectType;
                confidence += 5f;
                color = Scalar.Yellow;
            }
            else if (brightness < 50)
            {
                objectType = "Koyu " + objectType;
                confidence += 5f;
                color = Scalar.Gray;
            }
            
            // Renk tabanlı sınıflandırma
            if (meanColor.Val2 > meanColor.Val1 && meanColor.Val2 > meanColor.Val0) // Mavi
            {
                objectType = "Mavi " + objectType;
                color = Scalar.Blue;
            }
            else if (meanColor.Val1 > meanColor.Val0 && meanColor.Val1 > meanColor.Val2) // Yeşil
            {
                objectType = "Yeşil " + objectType;
                color = Scalar.Green;
            }
            else if (meanColor.Val0 > meanColor.Val1 && meanColor.Val0 > meanColor.Val2) // Kırmızı
            {
                objectType = "Kırmızı " + objectType;
                color = Scalar.Red;
            }
            
            confidence = Math.Min(confidence, 95f);
            
            return (objectType, confidence, color);
        }

        private void DetectShapeBasedObjects(Mat frame, List<DetectedObject> currentFrameObjects)
        {
            // Şekil tabanlı nesne algılama
            Mat grayFrame = new Mat();
            Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);
            
            Mat blurred = new Mat();
            Cv2.GaussianBlur(grayFrame, blurred, new OpenCvSharp.Size(5, 5), 0);
            
            Mat edges = new Mat();
            Cv2.Canny(blurred, edges, 50, 150);
            
            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(edges, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > settings.MinObjectSize && area < settings.MaxObjectSize)
                {
                    Rect boundingRect = Cv2.BoundingRect(contour);
                    var shapeFeatures = AnalyzeShapeFeatures(contour, boundingRect);
                    
                    if (shapeFeatures.Confidence > settings.MinConfidence)
                    {
                        var detectedObj = new DetectedObject
                        {
                            Type = shapeFeatures.ObjectType,
                            Confidence = shapeFeatures.Confidence,
                            BoundingBox = new System.Drawing.Rectangle(boundingRect.X, boundingRect.Y, boundingRect.Width, boundingRect.Height),
                            Center = new System.Drawing.Point(boundingRect.X + boundingRect.Width / 2, boundingRect.Y + boundingRect.Height / 2)
                        };
                        currentFrameObjects.Add(detectedObj);

                        if (settings.ShowBoundingBoxes)
                        {
                            Cv2.Rectangle(frame, boundingRect, shapeFeatures.Color, 2);
                        }
                        if (settings.ShowLabels)
                        {
                            Cv2.PutText(frame, $"{shapeFeatures.ObjectType}: {detectedObj.Confidence:F0}%", 
                                new OpenCvSharp.Point(boundingRect.X, boundingRect.Y - 10),
                                HersheyFonts.HersheySimplex, 0.5, shapeFeatures.Color, 2);
                        }
                    }
                }
            }

            grayFrame.Dispose();
            blurred.Dispose();
            edges.Dispose();
        }

        private (string ObjectType, float Confidence, Scalar Color) AnalyzeShapeFeatures(OpenCvSharp.Point[] contour, Rect boundingRect)
        {
            double area = Cv2.ContourArea(contour);
            double perimeter = Cv2.ArcLength(contour, true);
            
            // Şekil özellikleri
            double circularity = 4 * Math.PI * area / (perimeter * perimeter);
            double rectangularity = area / (boundingRect.Width * boundingRect.Height);
            double aspectRatio = (double)boundingRect.Width / boundingRect.Height;
            
            // Şekil sınıflandırması
            string objectType = "Şekil";
            float confidence = 60f;
            Scalar color = Scalar.White;
            
            if (circularity > 0.85)
            {
                objectType = "Daire";
                confidence = 85f;
                color = Scalar.Cyan;
            }
            else if (rectangularity > 0.85)
            {
                if (Math.Abs(aspectRatio - 1.0) < 0.2)
                {
                    objectType = "Kare";
                    confidence = 80f;
                    color = Scalar.Green;
                }
                else
                {
                    objectType = "Dikdörtgen";
                    confidence = 75f;
                    color = Scalar.Blue;
                }
            }
            else if (aspectRatio > 3.0 || aspectRatio < 0.33)
            {
                objectType = "Çizgi";
                confidence = 70f;
                color = Scalar.Yellow;
            }
            else if (circularity < 0.3)
            {
                objectType = "Karmaşık Şekil";
                confidence = 65f;
                color = Scalar.Magenta;
            }
            
            return (objectType, confidence, color);
        }

        private void DetectColorBasedObjects(Mat frame, List<DetectedObject> currentFrameObjects)
        {
            // Renk tabanlı nesne algılama
            Mat hsvFrame = new Mat();
            Cv2.CvtColor(frame, hsvFrame, ColorConversionCodes.BGR2HSV);

            // Çoklu renk algılama
            var colorRanges = new[]
            {
                new { Name = "Kırmızı", Lower1 = new Scalar(0, 50, 50), Upper1 = new Scalar(10, 255, 255), 
                      Lower2 = new Scalar(170, 50, 50), Upper2 = new Scalar(180, 255, 255), Color = Scalar.Red },
                new { Name = "Mavi", Lower1 = new Scalar(100, 50, 50), Upper1 = new Scalar(130, 255, 255), 
                      Lower2 = new Scalar(0, 0, 0), Upper2 = new Scalar(0, 0, 0), Color = Scalar.Blue },
                new { Name = "Yeşil", Lower1 = new Scalar(40, 50, 50), Upper1 = new Scalar(80, 255, 255), 
                      Lower2 = new Scalar(0, 0, 0), Upper2 = new Scalar(0, 0, 0), Color = Scalar.Green },
                new { Name = "Sarı", Lower1 = new Scalar(20, 50, 50), Upper1 = new Scalar(40, 255, 255), 
                      Lower2 = new Scalar(0, 0, 0), Upper2 = new Scalar(0, 0, 0), Color = Scalar.Yellow },
                new { Name = "Turuncu", Lower1 = new Scalar(10, 50, 50), Upper1 = new Scalar(20, 255, 255), 
                      Lower2 = new Scalar(0, 0, 0), Upper2 = new Scalar(0, 0, 0), Color = Scalar.Orange },
                new { Name = "Mor", Lower1 = new Scalar(130, 50, 50), Upper1 = new Scalar(170, 255, 255), 
                      Lower2 = new Scalar(0, 0, 0), Upper2 = new Scalar(0, 0, 0), Color = Scalar.Magenta }
            };

            foreach (var colorRange in colorRanges)
            {
                Mat mask1 = new Mat();
                Mat mask2 = new Mat();
                Mat mask = new Mat();

                Cv2.InRange(hsvFrame, colorRange.Lower1, colorRange.Upper1, mask1);
                
                if (colorRange.Name == "Kırmızı")
                {
                    Cv2.InRange(hsvFrame, colorRange.Lower2, colorRange.Upper2, mask2);
                    Cv2.BitwiseOr(mask1, mask2, mask);
                }
                else
                {
                    mask = mask1;
                }

                // Morfolojik işlemler
                Mat kernel = Cv2.GetStructuringElement(MorphShapes.Ellipse, new OpenCvSharp.Size(5, 5));
                Mat morphed = new Mat();
                Cv2.MorphologyEx(mask, morphed, MorphTypes.Close, kernel);

                OpenCvSharp.Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(morphed, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                foreach (var contour in contours)
                {
                    double area = Cv2.ContourArea(contour);
                    if (area > settings.MinObjectSize && area < settings.MaxObjectSize)
                    {
                        Rect boundingRect = Cv2.BoundingRect(contour);
                        var colorFeatures = AnalyzeColorFeatures(contour, boundingRect, colorRange.Name, colorRange.Color);
                        
                        if (colorFeatures.Confidence > settings.MinConfidence)
                        {
                            var detectedObj = new DetectedObject
                            {
                                Type = colorFeatures.ObjectType,
                                Confidence = colorFeatures.Confidence,
                                BoundingBox = new System.Drawing.Rectangle(boundingRect.X, boundingRect.Y, boundingRect.Width, boundingRect.Height),
                                Center = new System.Drawing.Point(boundingRect.X + boundingRect.Width / 2, boundingRect.Y + boundingRect.Height / 2)
                            };
                            currentFrameObjects.Add(detectedObj);

                            if (settings.ShowBoundingBoxes)
                            {
                                Cv2.Rectangle(frame, boundingRect, colorRange.Color, 2);
                            }
                            if (settings.ShowLabels)
                            {
                                Cv2.PutText(frame, $"{colorFeatures.ObjectType}: {detectedObj.Confidence:F0}%", 
                                    new OpenCvSharp.Point(boundingRect.X, boundingRect.Y - 10),
                                    HersheyFonts.HersheySimplex, 0.5, colorRange.Color, 2);
                            }
                        }
                    }
                }

                mask1.Dispose();
                mask2.Dispose();
                mask.Dispose();
                kernel.Dispose();
                morphed.Dispose();
            }

            hsvFrame.Dispose();
        }

        private (string ObjectType, float Confidence, Scalar Color) AnalyzeColorFeatures(OpenCvSharp.Point[] contour, Rect boundingRect, string colorName, Scalar color)
        {
            double area = Cv2.ContourArea(contour);
            double perimeter = Cv2.ArcLength(contour, true);
            
            // Renk özellikleri
            double circularity = 4 * Math.PI * area / (perimeter * perimeter);
            double rectangularity = area / (boundingRect.Width * boundingRect.Height);
            
            string objectType = $"{colorName} Nesne";
            float confidence = 70f;
            
            // Şekil analizi ile renk kombinasyonu
            if (circularity > 0.8)
            {
                objectType = $"{colorName} Dairesel Nesne";
                confidence = 80f;
            }
            else if (rectangularity > 0.8)
            {
                objectType = $"{colorName} Dikdörtgen Nesne";
                confidence = 75f;
            }
            
            // Boyut analizi
            if (area > 30000)
            {
                objectType = $"Büyük {objectType}";
                confidence += 5f;
            }
            else if (area < 3000)
            {
                objectType = $"Küçük {objectType}";
                confidence += 5f;
            }
            
            return (objectType, confidence, color);
        }

        private void DetectSizeBasedObjects(Mat frame, List<DetectedObject> currentFrameObjects)
        {
            // Boyut tabanlı nesne algılama
            Mat grayFrame = new Mat();
            Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);
            
            Mat blurred = new Mat();
            Cv2.GaussianBlur(grayFrame, blurred, new OpenCvSharp.Size(5, 5), 0);
            
            Mat edges = new Mat();
            Cv2.Canny(blurred, edges, 50, 150);
            
            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(edges, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > settings.MinObjectSize && area < settings.MaxObjectSize)
                {
                    Rect boundingRect = Cv2.BoundingRect(contour);
                    var sizeFeatures = AnalyzeSizeFeatures(contour, boundingRect);
                    
                    if (sizeFeatures.Confidence > settings.MinConfidence)
                    {
                        var detectedObj = new DetectedObject
                        {
                            Type = sizeFeatures.ObjectType,
                            Confidence = sizeFeatures.Confidence,
                            BoundingBox = new System.Drawing.Rectangle(boundingRect.X, boundingRect.Y, boundingRect.Width, boundingRect.Height),
                            Center = new System.Drawing.Point(boundingRect.X + boundingRect.Width / 2, boundingRect.Y + boundingRect.Height / 2)
                        };
                        currentFrameObjects.Add(detectedObj);

                        if (settings.ShowBoundingBoxes)
                        {
                            Cv2.Rectangle(frame, boundingRect, sizeFeatures.Color, 2);
                        }
                        if (settings.ShowLabels)
                        {
                            Cv2.PutText(frame, $"{sizeFeatures.ObjectType}: {detectedObj.Confidence:F0}%", 
                                new OpenCvSharp.Point(boundingRect.X, boundingRect.Y - 10),
                                HersheyFonts.HersheySimplex, 0.5, sizeFeatures.Color, 2);
                        }
                    }
                }
            }

            grayFrame.Dispose();
            blurred.Dispose();
            edges.Dispose();
        }

        private (string ObjectType, float Confidence, Scalar Color) AnalyzeSizeFeatures(OpenCvSharp.Point[] contour, Rect boundingRect)
        {
            double area = Cv2.ContourArea(contour);
            double perimeter = Cv2.ArcLength(contour, true);
            
            // Boyut kategorileri
            string objectType = "Nesne";
            float confidence = 60f;
            Scalar color = Scalar.White;
            
            if (area > 50000)
            {
                objectType = "Büyük Nesne";
                confidence = 80f;
                color = Scalar.Red;
            }
            else if (area > 20000)
            {
                objectType = "Orta Boyut Nesne";
                confidence = 75f;
                color = Scalar.Orange;
            }
            else if (area > 5000)
            {
                objectType = "Küçük Nesne";
                confidence = 70f;
                color = Scalar.Yellow;
            }
            else
            {
                objectType = "Çok Küçük Nesne";
                confidence = 65f;
                color = Scalar.Green;
            }
            
            // Şekil analizi ekleme
            double circularity = 4 * Math.PI * area / (perimeter * perimeter);
            if (circularity > 0.8)
            {
                objectType = $"Dairesel {objectType}";
                confidence += 5f;
            }
            
            return (objectType, confidence, color);
        }

        private void DetectComplexObjects(Mat frame, List<DetectedObject> currentFrameObjects)
        {
            // Karmaşık nesne algılama - çoklu özellik analizi
            Mat grayFrame = new Mat();
            Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);
            
            // Çoklu threshold - eşik değerini kullan
            Mat binary1 = new Mat();
            Mat binary2 = new Mat();
            Mat binary3 = new Mat();
            
            Cv2.Threshold(grayFrame, binary1, settings.Threshold - 50, 255, ThresholdTypes.Binary);
            Cv2.Threshold(grayFrame, binary2, settings.Threshold, 255, ThresholdTypes.Binary);
            Cv2.Threshold(grayFrame, binary3, settings.Threshold + 50, 255, ThresholdTypes.Binary);
            
            // Kombine binary image
            Mat combined = new Mat();
            Cv2.BitwiseOr(binary1, binary2, combined);
            Cv2.BitwiseOr(combined, binary3, combined);
            
            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(combined, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > settings.MinObjectSize && area < settings.MaxObjectSize)
                {
                    Rect boundingRect = Cv2.BoundingRect(contour);
                    var complexFeatures = AnalyzeComplexFeatures(frame, contour, boundingRect);
                    
                    if (complexFeatures.Confidence > settings.MinConfidence)
                    {
                        var detectedObj = new DetectedObject
                        {
                            Type = complexFeatures.ObjectType,
                            Confidence = complexFeatures.Confidence,
                            BoundingBox = new System.Drawing.Rectangle(boundingRect.X, boundingRect.Y, boundingRect.Width, boundingRect.Height),
                            Center = new System.Drawing.Point(boundingRect.X + boundingRect.Width / 2, boundingRect.Y + boundingRect.Height / 2)
                        };
                        currentFrameObjects.Add(detectedObj);

                        if (settings.ShowBoundingBoxes)
                        {
                            Cv2.Rectangle(frame, boundingRect, complexFeatures.Color, 2);
                        }
                        if (settings.ShowLabels)
                        {
                            Cv2.PutText(frame, $"{complexFeatures.ObjectType}: {detectedObj.Confidence:F0}%", 
                                new OpenCvSharp.Point(boundingRect.X, boundingRect.Y - 10),
                                HersheyFonts.HersheySimplex, 0.5, complexFeatures.Color, 2);
                        }
                    }
                }
            }

            grayFrame.Dispose();
            binary1.Dispose();
            binary2.Dispose();
            binary3.Dispose();
            combined.Dispose();
        }

        private (string ObjectType, float Confidence, Scalar Color) AnalyzeComplexFeatures(Mat frame, OpenCvSharp.Point[] contour, Rect boundingRect)
        {
            double area = Cv2.ContourArea(contour);
            double perimeter = Cv2.ArcLength(contour, true);
            
            // Karmaşık özellik analizi
            double circularity = 4 * Math.PI * area / (perimeter * perimeter);
            double rectangularity = area / (boundingRect.Width * boundingRect.Height);
            double aspectRatio = (double)boundingRect.Width / boundingRect.Height;
            
            // Renk analizi
            Mat roi = frame[boundingRect];
            Scalar meanColor = Cv2.Mean(roi);
            double brightness = (meanColor.Val0 + meanColor.Val1 + meanColor.Val2) / 3;
            
            // Karmaşık sınıflandırma
            string objectType = "Karmaşık Nesne";
            float confidence = 70f;
            Scalar color = Scalar.White;
            
            // Çoklu özellik kombinasyonu
            if (circularity > 0.7 && brightness > 100)
            {
                objectType = "Parlak Dairesel Nesne";
                confidence = 85f;
                color = Scalar.Yellow;
            }
            else if (rectangularity > 0.8 && aspectRatio > 2.0)
            {
                objectType = "Uzun Dikdörtgen Nesne";
                confidence = 80f;
                color = Scalar.Blue;
            }
            else if (circularity < 0.3 && brightness < 80)
            {
                objectType = "Koyu Karmaşık Nesne";
                confidence = 75f;
                color = Scalar.Gray;
            }
            else if (area > 30000 && brightness > 120)
            {
                objectType = "Büyük Parlak Nesne";
                confidence = 80f;
                color = Scalar.Cyan;
            }
            
            return (objectType, confidence, color);
        }

        private void DetectSmartClassifiedObjects(Mat frame, List<DetectedObject> currentFrameObjects)
        {
            // Akıllı sınıflandırma - makine öğrenmesi benzeri yaklaşım
            Mat grayFrame = new Mat();
            Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);
            
            // Threshold ile çoklu analiz
            Mat binary = new Mat();
            Cv2.Threshold(grayFrame, binary, settings.Threshold, 255, ThresholdTypes.Binary);
            
            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(binary, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > settings.MinObjectSize && area < settings.MaxObjectSize)
                {
                    Rect boundingRect = Cv2.BoundingRect(contour);
                    var smartFeatures = AnalyzeSmartFeatures(frame, contour, boundingRect);
                    
                    if (smartFeatures.Confidence > settings.MinConfidence)
                    {
                        var detectedObj = new DetectedObject
                        {
                            Type = smartFeatures.ObjectType,
                            Confidence = smartFeatures.Confidence,
                            BoundingBox = new System.Drawing.Rectangle(boundingRect.X, boundingRect.Y, boundingRect.Width, boundingRect.Height),
                            Center = new System.Drawing.Point(boundingRect.X + boundingRect.Width / 2, boundingRect.Y + boundingRect.Height / 2)
                        };
                        currentFrameObjects.Add(detectedObj);

                        if (settings.ShowBoundingBoxes)
                        {
                            Cv2.Rectangle(frame, boundingRect, smartFeatures.Color, 2);
                        }
                        if (settings.ShowLabels)
                        {
                            Cv2.PutText(frame, $"{smartFeatures.ObjectType}: {detectedObj.Confidence:F0}%", 
                                new OpenCvSharp.Point(boundingRect.X, boundingRect.Y - 10),
                                HersheyFonts.HersheySimplex, 0.5, smartFeatures.Color, 2);
                        }
                    }
                }
            }

            grayFrame.Dispose();
            binary.Dispose();
        }

        private (string ObjectType, float Confidence, Scalar Color) AnalyzeSmartFeatures(Mat frame, OpenCvSharp.Point[] contour, Rect boundingRect)
        {
            double area = Cv2.ContourArea(contour);
            double perimeter = Cv2.ArcLength(contour, true);
            
            // Akıllı özellik analizi
            double circularity = 4 * Math.PI * area / (perimeter * perimeter);
            double rectangularity = area / (boundingRect.Width * boundingRect.Height);
            double aspectRatio = (double)boundingRect.Width / boundingRect.Height;
            
            // Renk ve parlaklık analizi
            Mat roi = frame[boundingRect];
            Scalar meanColor = Cv2.Mean(roi);
            double brightness = (meanColor.Val0 + meanColor.Val1 + meanColor.Val2) / 3;
            
            // Akıllı sınıflandırma algoritması
            float score = 0f;
            string objectType = "Akıllı Nesne";
            Scalar color = Scalar.White;
            float confidence = 50f;
            
            // Skorlama sistemi
            if (circularity > 0.8) score += 20f;
            if (rectangularity > 0.8) score += 15f;
            if (brightness > 100) score += 10f;
            if (area > 10000) score += 10f;
            if (aspectRatio > 1.5 || aspectRatio < 0.67) score += 5f;
            
            // Sonuç belirleme
            if (score > 40)
            {
                objectType = "Yüksek Skorlu Nesne";
                confidence = Math.Min(score, 90f);
                color = Scalar.Green;
            }
            else if (score > 25)
            {
                objectType = "Orta Skorlu Nesne";
                confidence = Math.Min(score, 75f);
                color = Scalar.Yellow;
            }
            else
            {
                objectType = "Düşük Skorlu Nesne";
                confidence = Math.Min(score + 30f, 60f);
                color = Scalar.Red;
            }
            
            return (objectType, confidence, color);
        }

        private void DetectNameBasedObjects(Mat frame, List<DetectedObject> currentFrameObjects)
        {
            // İsim tabanlı nesne algılama - gerçek nesne isimlerini tanır
            Mat grayFrame = new Mat();
            Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);
            
            // Gürültü azaltma
            Mat blurred = new Mat();
            Cv2.GaussianBlur(grayFrame, blurred, new OpenCvSharp.Size(5, 5), 0);
            
            // Kenar algılama
            Mat edges = new Mat();
            Cv2.Canny(blurred, edges, 50, 150);
            
            // Morfolojik işlemler
            Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(3, 3));
            Mat morphed = new Mat();
            Cv2.MorphologyEx(edges, morphed, MorphTypes.Close, kernel);

            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(morphed, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > settings.MinObjectSize && area < settings.MaxObjectSize)
                {
                    Rect boundingRect = Cv2.BoundingRect(contour);
                    var nameFeatures = AnalyzeNameBasedFeatures(frame, contour, boundingRect);
                    
                    if (nameFeatures.Confidence > settings.MinConfidence)
                    {
                        var detectedObj = new DetectedObject
                        {
                            Type = nameFeatures.ObjectType,
                            Confidence = nameFeatures.Confidence,
                            BoundingBox = new System.Drawing.Rectangle(boundingRect.X, boundingRect.Y, boundingRect.Width, boundingRect.Height),
                            Center = new System.Drawing.Point(boundingRect.X + boundingRect.Width / 2, boundingRect.Y + boundingRect.Height / 2)
                        };
                        currentFrameObjects.Add(detectedObj);

                        if (settings.ShowBoundingBoxes)
                        {
                            Cv2.Rectangle(frame, boundingRect, nameFeatures.Color, 2);
                        }
                        if (settings.ShowLabels)
                        {
                            Cv2.PutText(frame, $"{nameFeatures.ObjectType}: {detectedObj.Confidence:F0}%", 
                                new OpenCvSharp.Point(boundingRect.X, boundingRect.Y - 10),
                                HersheyFonts.HersheySimplex, 0.5, nameFeatures.Color, 2);
                        }
                    }
                }
            }

            grayFrame.Dispose();
            blurred.Dispose();
            edges.Dispose();
            kernel.Dispose();
            morphed.Dispose();
        }

        private (string ObjectType, float Confidence, Scalar Color) AnalyzeNameBasedFeatures(Mat frame, OpenCvSharp.Point[] contour, Rect boundingRect)
        {
            double area = Cv2.ContourArea(contour);
            double perimeter = Cv2.ArcLength(contour, true);
            
            // Temel özellikler
            double aspectRatio = (double)boundingRect.Width / boundingRect.Height;
            double circularity = 4 * Math.PI * area / (perimeter * perimeter);
            double rectangularity = area / (boundingRect.Width * boundingRect.Height);
            
            // Renk analizi
            Mat roi = frame[boundingRect];
            Scalar meanColor = Cv2.Mean(roi);
            double brightness = (meanColor.Val0 + meanColor.Val1 + meanColor.Val2) / 3;
            
            // Gerçek nesne isimlerini tanıma
            string objectType = "Bilinmeyen Nesne";
            float confidence = 50f;
            Scalar color = Scalar.White;
            
            // Telefon algılama
            if (aspectRatio >= 0.4 && aspectRatio <= 0.7 && area > 2000 && area < 50000 && brightness > 80)
            {
                objectType = "Telefon";
                confidence = 85f;
                color = Scalar.Green;
            }
            // Kulaklık algılama
            else if (circularity > 0.6 && aspectRatio >= 0.8 && aspectRatio <= 1.2 && area > 1000 && area < 20000)
            {
                objectType = "Kulaklık";
                confidence = 80f;
                color = Scalar.Blue;
            }
            // Masa algılama
            else if (area > 10000 && area < 200000 && aspectRatio >= 1.0 && aspectRatio <= 3.0)
            {
                // Düz yüzey kontrolü
                Mat grayRoi = new Mat();
                Cv2.CvtColor(roi, grayRoi, ColorConversionCodes.BGR2GRAY);
                Mat laplacian = new Mat();
                Cv2.Laplacian(grayRoi, laplacian, MatType.CV_64F);
                Scalar variance = Cv2.Mean(laplacian);
                double flatness = Math.Abs(variance.Val0);
                
                if (flatness < 50)
                {
                    objectType = "Masa";
                    confidence = 80f;
                    color = Scalar.Red;
                }
                grayRoi.Dispose();
                laplacian.Dispose();
            }
            // Kitap algılama
            else if (rectangularity > 0.7 && aspectRatio >= 0.6 && aspectRatio <= 1.4 && area > 3000 && area < 30000)
            {
                objectType = "Kitap";
                confidence = 75f;
                color = Scalar.Yellow;
            }
            // Bardak algılama
            else if (circularity > 0.5 && aspectRatio >= 1.2 && aspectRatio <= 2.5 && area > 2000 && area < 25000)
            {
                objectType = "Bardak";
                confidence = 75f;
                color = Scalar.Cyan;
            }
            // Anahtar algılama
            else if (area > 500 && area < 5000 && brightness > 100 && aspectRatio >= 0.3 && aspectRatio <= 2.0)
            {
                double complexity = perimeter * perimeter / area;
                if (complexity > 15)
                {
                    objectType = "Anahtar";
                    confidence = 70f;
                    color = Scalar.Magenta;
                }
            }
            // Kalem algılama
            else if (aspectRatio > 3.0 || aspectRatio < 0.33 && area > 500 && area < 5000)
            {
                objectType = "Kalem";
                confidence = 70f;
                color = Scalar.Orange;
            }
            // Saat algılama
            else if (circularity > 0.8 && area > 2000 && area < 15000)
            {
                objectType = "Saat";
                confidence = 75f;
                color = Scalar.LightBlue;
            }
            // Gözlük algılama
            else if (circularity > 0.7 && area > 1000 && area < 8000 && brightness > 60)
            {
                objectType = "Gözlük";
                confidence = 70f;
                color = Scalar.LightGray;
            }
            // Mouse algılama
            else if (rectangularity > 0.6 && aspectRatio >= 1.2 && aspectRatio <= 2.0 && area > 2000 && area < 10000)
            {
                objectType = "Mouse";
                confidence = 70f;
                color = Scalar.DarkBlue;
            }
            // Klavye algılama
            else if (rectangularity > 0.7 && aspectRatio >= 2.5 && area > 15000 && area < 80000)
            {
                objectType = "Klavye";
                confidence = 75f;
                color = Scalar.DarkGray;
            }
            // Laptop algılama
            else if (rectangularity > 0.8 && aspectRatio >= 1.2 && aspectRatio <= 1.8 && area > 50000 && brightness > 70)
            {
                objectType = "Laptop";
                confidence = 80f;
                color = Scalar.DarkGreen;
            }
            // Tablet algılama
            else if (rectangularity > 0.8 && aspectRatio >= 0.6 && aspectRatio <= 0.8 && area > 20000 && area < 100000)
            {
                objectType = "Tablet";
                confidence = 75f;
                color = Scalar.DarkCyan;
            }
            // Çanta algılama
            else if (rectangularity > 0.6 && area > 15000 && area < 100000 && brightness < 120)
            {
                objectType = "Çanta";
                confidence = 70f;
                color = Scalar.Brown;
            }
            // Ayakkabı algılama
            else if (aspectRatio >= 1.5 && aspectRatio <= 3.0 && area > 8000 && area < 50000)
            {
                objectType = "Ayakkabı";
                confidence = 70f;
                color = Scalar.DarkRed;
            }
            // Şapka algılama
            else if (circularity > 0.6 && area > 5000 && area < 30000 && brightness < 150)
            {
                objectType = "Şapka";
                confidence = 70f;
                color = Scalar.DarkMagenta;
            }
            // Genel nesne (tanınmayan)
            else
            {
                objectType = "Nesne";
                confidence = 60f;
                color = Scalar.White;
            }
            
            return (objectType, confidence, color);
        }

        public List<DetectedObject> GetLastDetectedObjects()
        {
            return new List<DetectedObject>(lastDetectedObjects);
        }
        
        public Dictionary<string, int> GetCategoryCounts()
        {
            return new Dictionary<string, int>(categoryCounts);
        }
        
        public string GetCategoryStatistics()
        {
            if (categoryCounts.Count == 0)
                return "Henüz nesne algılanmadı";
                
            var stats = new List<string>();
            foreach (var kvp in categoryCounts.OrderByDescending(x => x.Value))
            {
                stats.Add($"{kvp.Key}: {kvp.Value} adet");
            }
            
            return string.Join("\n", stats);
        }

        // Detaylı nesne analiz metodları
        private bool IsPhone(double area, double aspectRatio, double brightness, double rectangularity)
        {
            return aspectRatio >= 0.4 && aspectRatio <= 0.7 && 
                   area > 2000 && area < 50000 && 
                   brightness > 80 && rectangularity > 0.6;
        }
        
        private float CalculatePhoneConfidence(double area, double aspectRatio, double brightness, double rectangularity)
        {
            float confidence = 70f;
            if (aspectRatio >= 0.5 && aspectRatio <= 0.6) confidence += 10f; // İdeal telefon oranı
            if (brightness > 120) confidence += 5f; // Çok parlak ekran
            if (rectangularity > 0.8) confidence += 5f; // Çok dikdörtgen
            return Math.Min(confidence, 95f);
        }
        
        private bool IsHeadphone(double area, double aspectRatio, double circularity, double brightness)
        {
            return circularity > 0.6 && aspectRatio >= 0.8 && aspectRatio <= 1.2 && 
                   area > 1000 && area < 20000 && brightness > 50;
        }
        
        private float CalculateHeadphoneConfidence(double area, double aspectRatio, double circularity)
        {
            float confidence = 70f;
            if (circularity > 0.8) confidence += 10f; // Çok yuvarlak
            if (Math.Abs(aspectRatio - 1.0) < 0.1) confidence += 5f; // Mükemmel daire
            return Math.Min(confidence, 90f);
        }
        
        private bool IsTable(double area, double aspectRatio, Mat frame, Rect boundingRect)
        {
            if (area <= 10000 || area >= 200000 || aspectRatio < 1.0 || aspectRatio > 3.0)
                return false;
                
            // Düz yüzey kontrolü
            Mat roi = frame[boundingRect];
            Mat grayRoi = new Mat();
            Cv2.CvtColor(roi, grayRoi, ColorConversionCodes.BGR2GRAY);
            Mat laplacian = new Mat();
            Cv2.Laplacian(grayRoi, laplacian, MatType.CV_64F);
            Scalar variance = Cv2.Mean(laplacian);
            double flatness = Math.Abs(variance.Val0);
            
            grayRoi.Dispose();
            laplacian.Dispose();
            
            return flatness < 50;
        }
        
        private float CalculateTableConfidence(double area, double aspectRatio)
        {
            float confidence = 70f;
            if (area > 50000) confidence += 10f; // Büyük masa
            if (aspectRatio >= 1.5 && aspectRatio <= 2.5) confidence += 5f; // İdeal masa oranı
            return Math.Min(confidence, 90f);
        }
        
        private bool IsBook(double area, double aspectRatio, double rectangularity, double brightness)
        {
            return rectangularity > 0.7 && aspectRatio >= 0.6 && aspectRatio <= 1.4 && 
                   area > 3000 && area < 30000 && brightness > 40;
        }
        
        private float CalculateBookConfidence(double area, double aspectRatio, double rectangularity)
        {
            float confidence = 70f;
            if (rectangularity > 0.85) confidence += 10f; // Çok dikdörtgen
            if (aspectRatio >= 0.7 && aspectRatio <= 0.8) confidence += 5f; // Kitap oranı
            return Math.Min(confidence, 85f);
        }
        
        private bool IsCup(double area, double aspectRatio, double circularity, double brightness)
        {
            return circularity > 0.5 && aspectRatio >= 1.2 && aspectRatio <= 2.5 && 
                   area > 2000 && area < 25000 && brightness > 30;
        }
        
        private float CalculateCupConfidence(double area, double aspectRatio, double circularity)
        {
            float confidence = 70f;
            if (circularity > 0.7) confidence += 10f; // Çok yuvarlak
            if (aspectRatio >= 1.5 && aspectRatio <= 2.0) confidence += 5f; // Bardak oranı
            return Math.Min(confidence, 85f);
        }
        
        private bool IsKey(double area, double aspectRatio, double brightness, OpenCvSharp.Point[] contour)
        {
            if (area <= 500 || area >= 5000 || brightness <= 100 || aspectRatio < 0.3 || aspectRatio > 2.0)
                return false;
                
            double perimeter = Cv2.ArcLength(contour, true);
            double complexity = perimeter * perimeter / area;
            return complexity > 15;
        }
        
        private float CalculateKeyConfidence(double area, double aspectRatio, double brightness)
        {
            float confidence = 65f;
            if (brightness > 150) confidence += 10f; // Çok parlak metalik
            if (area > 1000 && area < 3000) confidence += 5f; // İdeal anahtar boyutu
            return Math.Min(confidence, 80f);
        }
        
        private bool IsPen(double area, double aspectRatio, double brightness)
        {
            return (aspectRatio > 3.0 || aspectRatio < 0.33) && 
                   area > 500 && area < 5000 && brightness > 40;
        }
        
        private float CalculatePenConfidence(double area, double aspectRatio, double brightness)
        {
            float confidence = 65f;
            if (aspectRatio > 4.0 || aspectRatio < 0.25) confidence += 10f; // Çok uzun
            if (area > 1000 && area < 3000) confidence += 5f; // İdeal kalem boyutu
            return Math.Min(confidence, 80f);
        }
        
        private bool IsWatch(double area, double aspectRatio, double circularity, double brightness)
        {
            return circularity > 0.8 && area > 2000 && area < 15000 && 
                   aspectRatio >= 0.8 && aspectRatio <= 1.2 && brightness > 60;
        }
        
        private float CalculateWatchConfidence(double area, double aspectRatio, double circularity)
        {
            float confidence = 70f;
            if (circularity > 0.9) confidence += 10f; // Mükemmel daire
            if (Math.Abs(aspectRatio - 1.0) < 0.05) confidence += 5f; // Mükemmel oran
            return Math.Min(confidence, 90f);
        }
        
        private bool IsGlasses(double area, double aspectRatio, double circularity, double brightness)
        {
            return circularity > 0.7 && area > 1000 && area < 8000 && 
                   brightness > 60 && aspectRatio >= 0.8 && aspectRatio <= 1.2;
        }
        
        private float CalculateGlassesConfidence(double area, double aspectRatio, double circularity)
        {
            float confidence = 65f;
            if (circularity > 0.8) confidence += 10f; // Çok yuvarlak
            if (area > 2000 && area < 5000) confidence += 5f; // İdeal gözlük boyutu
            return Math.Min(confidence, 80f);
        }
        
        private bool IsMouse(double area, double aspectRatio, double rectangularity, double brightness)
        {
            return rectangularity > 0.6 && aspectRatio >= 1.2 && aspectRatio <= 2.0 && 
                   area > 2000 && area < 10000 && brightness > 50;
        }
        
        private float CalculateMouseConfidence(double area, double aspectRatio, double rectangularity)
        {
            float confidence = 65f;
            if (rectangularity > 0.8) confidence += 10f; // Çok dikdörtgen
            if (aspectRatio >= 1.4 && aspectRatio <= 1.8) confidence += 5f; // İdeal mouse oranı
            return Math.Min(confidence, 80f);
        }
        
        private bool IsKeyboard(double area, double aspectRatio, double rectangularity, double brightness)
        {
            return rectangularity > 0.8 && aspectRatio >= 2.5 && 
                   area > 15000 && area < 80000 && brightness > 40;
        }
        
        private float CalculateKeyboardConfidence(double area, double aspectRatio, double rectangularity)
        {
            float confidence = 70f;
            if (aspectRatio > 3.0) confidence += 10f; // Çok uzun
            if (area > 30000) confidence += 5f; // Büyük klavye
            return Math.Min(confidence, 85f);
        }
        
        private bool IsLaptop(double area, double aspectRatio, double rectangularity, double brightness)
        {
            return rectangularity > 0.8 && aspectRatio >= 1.2 && aspectRatio <= 1.8 && 
                   area > 50000 && brightness > 70;
        }
        
        private float CalculateLaptopConfidence(double area, double aspectRatio, double rectangularity)
        {
            float confidence = 75f;
            if (area > 80000) confidence += 10f; // Büyük laptop
            if (aspectRatio >= 1.4 && aspectRatio <= 1.6) confidence += 5f; // İdeal laptop oranı
            return Math.Min(confidence, 90f);
        }
        
        private bool IsTablet(double area, double aspectRatio, double rectangularity, double brightness)
        {
            return rectangularity > 0.8 && aspectRatio >= 0.6 && aspectRatio <= 0.8 && 
                   area > 20000 && area < 100000 && brightness > 60;
        }
        
        private float CalculateTabletConfidence(double area, double aspectRatio, double rectangularity)
        {
            float confidence = 70f;
            if (aspectRatio >= 0.65 && aspectRatio <= 0.75) confidence += 10f; // İdeal tablet oranı
            if (area > 40000) confidence += 5f; // Büyük tablet
            return Math.Min(confidence, 85f);
        }
        
        private bool IsBag(double area, double aspectRatio, double rectangularity, double brightness)
        {
            return rectangularity > 0.6 && area > 15000 && area < 100000 && 
                   brightness < 120 && aspectRatio >= 0.8 && aspectRatio <= 2.0;
        }
        
        private float CalculateBagConfidence(double area, double aspectRatio, double rectangularity)
        {
            float confidence = 65f;
            if (area > 30000) confidence += 10f; // Büyük çanta
            if (aspectRatio >= 1.2 && aspectRatio <= 1.8) confidence += 5f; // İdeal çanta oranı
            return Math.Min(confidence, 80f);
        }
        
        private bool IsShoe(double area, double aspectRatio, double brightness)
        {
            return aspectRatio >= 1.5 && aspectRatio <= 3.0 && 
                   area > 8000 && area < 50000 && brightness > 30;
        }
        
        private float CalculateShoeConfidence(double area, double aspectRatio, double brightness)
        {
            float confidence = 65f;
            if (aspectRatio >= 2.0 && aspectRatio <= 2.5) confidence += 10f; // İdeal ayakkabı oranı
            if (area > 15000) confidence += 5f; // Büyük ayakkabı
            return Math.Min(confidence, 80f);
        }
        
        private bool IsHat(double area, double aspectRatio, double circularity, double brightness)
        {
            return circularity > 0.6 && area > 5000 && area < 30000 && 
                   brightness < 150 && aspectRatio >= 0.8 && aspectRatio <= 1.2;
        }
        
        private float CalculateHatConfidence(double area, double aspectRatio, double circularity)
        {
            float confidence = 65f;
            if (circularity > 0.8) confidence += 10f; // Çok yuvarlak
            if (area > 10000) confidence += 5f; // Büyük şapka
            return Math.Min(confidence, 80f);
        }

        public void UpdateSettings(DetectionSettings newSettings)
        {
            settings = newSettings;
        }

        public void UpdateDetectionMethod(int method)
        {
            if (method != currentMethod)
            {
                Initialize(method);
            }
        }

        public void Dispose()
        {
            faceCascade?.Dispose();
            hogDescriptor?.Dispose();
            templateImage?.Dispose();
            isInitialized = false;
        }
    }
}
