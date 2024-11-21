using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using Tesseract;

namespace Tesseract_OCR
{
    public class OcrService
    {
        private readonly string _tessDataPath;

        public OcrService(string tessDataPath)
        {
            _tessDataPath = tessDataPath;
        }

        public string PerformOcr(byte[] imageBytes)
        {
            string ocrResult = string.Empty;

            try
            {
                using (var engine = new TesseractEngine(_tessDataPath, "eng+vie", EngineMode.Default))
                {
                    using (var image = Image.Load<Rgba32>(imageBytes))
                    {
                        // Preprocess the image for OCR
                        var processedImage = PreprocessImage(image);

                        using (var memoryStream = new MemoryStream())
                        {
                            processedImage.SaveAsPng(memoryStream);
                            memoryStream.Seek(0, SeekOrigin.Begin);

                            using (var pix = Pix.LoadFromMemory(memoryStream.ToArray()))
                            {
                                using (var page = engine.Process(pix))
                                {
                                    ocrResult = page.GetText();
                                }
                            }
                        }
                    }
                }
            }
            catch (TesseractException tex)
            {
                throw new Exception($"Tesseract OCR error: {tex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during OCR processing: {ex.Message}");
            }

            return ocrResult;
        }



        private Image<Rgba32> PreprocessImage(Image<Rgba32> img)
        {
            // Resize the image
            int newWidth = 900; // Set your desired width
            int newHeight = 900; // Set your desired height

            img.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(newWidth, newHeight),
            }));

            // Optional: Apply contrast adjustment to enhance text visibility
            img.Mutate(x => x.Contrast(1.2f)); // Increase contrast slightly

            // Optional: Apply a sharpen filter
            

            return img; // return the processed image without converting to grayscale
        }


    }
}
