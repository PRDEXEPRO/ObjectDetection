using System;
using System.Drawing;
using OpenCvSharp;

namespace ObjScanner.Core
{
    public class CameraManager : IDisposable
    {
        private VideoCapture capture = null!;
        private Mat currentFrame = null!;
        private bool isRunning;
        private int cameraIndex;

        public bool IsRunning => isRunning;

        public CameraManager(int cameraIndex = 0)
        {
            this.cameraIndex = cameraIndex;
            isRunning = false;
        }

        public void StartCamera()
        {
            try
            {
                capture = new VideoCapture(cameraIndex);
                
                if (!capture.IsOpened())
                {
                    throw new Exception("Kamera açılamadı. Lütfen kamera bağlantısını kontrol edin.");
                }

                // Kamera ayarları
                capture.Set(VideoCaptureProperties.FrameWidth, 640);
                capture.Set(VideoCaptureProperties.FrameHeight, 480);
                capture.Set(VideoCaptureProperties.Fps, 30);

                isRunning = true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Kamera başlatma hatası: {ex.Message}");
            }
        }

        public void StopCamera()
        {
            isRunning = false;
            capture?.Release();
            capture?.Dispose();
            currentFrame?.Dispose();
        }

        public Mat GetCurrentFrame()
        {
            if (!isRunning || capture == null)
                return null;

            try
            {
                currentFrame?.Dispose();
                currentFrame = new Mat();
                
                if (capture.Read(currentFrame) && !currentFrame.Empty())
                {
                    return currentFrame.Clone();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Frame okuma hatası: {ex.Message}");
            }

            return null;
        }

        public void SetCameraIndex(int index)
        {
            if (isRunning)
            {
                StopCamera();
            }
            cameraIndex = index;
        }

        public int GetCameraIndex()
        {
            return cameraIndex;
        }

        public void Dispose()
        {
            StopCamera();
        }
    }
}
