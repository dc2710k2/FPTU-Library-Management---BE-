using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using IronOcr;
using System;
using System.IO;

namespace Tesseract_OCR
{
    public class OcrService
    {
        private readonly string _licenseKey;

        public OcrService(IConfiguration configuration)
        {
            _licenseKey = configuration["LicenseKey"];
            if (!string.IsNullOrEmpty(_licenseKey))
            {
                var ocr = new IronTesseract();
                IronOcr.Installation.LicenseKey = _licenseKey;
            }
            else
            {
                throw new Exception("IronOCR License Key is not configured.");
            }
        }
        public string PerformOcr(byte[] imageBytes)
        {
            try
            {

                IronOcr.License.LicenseKey =
License.LicenseKey = _licenseKey;
                var croppedBytes = CropToTargetTextRegion(imageBytes);
                Console.WriteLine("Cropped image saved as debug_cropped_image.png");
                var processedBytes = PreprocessImage(croppedBytes);

                var ocr = new IronTesseract();
                ocr.Language = OcrLanguage.English;
                ocr.Configuration.TesseractVariables["tessedit_char_whitelist"] = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ/-";
                ocr.Configuration.PageSegmentationMode = TesseractPageSegmentationMode.AutoOsd;
                ocr.Configuration.ReadBarCodes = false;

                using (var input = new OcrInput(processedBytes))
                {
                    var result = ocr.Read(input);

                    if (!string.IsNullOrEmpty(result.Text))
                    {
                        Console.WriteLine($"Raw OCR Output: {result.Text}");
                        return PostProcessOcrOutput(result.Text);
                    }

                    Console.WriteLine("No text detected in OCR result.");
                    return "No text detected.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during OCR processing: {ex.Message}");
                return "Error during OCR.";
            }
        }

        private string PostProcessOcrOutput(string text)
        {
            Console.WriteLine($"Raw OCR Output: {text}");
            var lines = text.Split(new[] { "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
            lines = lines.Where(line => line.Length > 5).ToArray();
            text = string.Join("", lines);
            Console.WriteLine($"Cleaned OCR Output: {text}");

            var corrections = new Dictionary<string, string>
            {
                { "1K", "TK" },
                { "IK", "TK" },
                { "7K", "TK" },
                { "CAHL6", "CAHL0" },
                { "O", "0" }
            };

            foreach (var correction in corrections)
            {
                if (text.Contains(correction.Key))
                {
                    text = text.Replace(correction.Key, correction.Value);
                }
            }
            Console.WriteLine($"Corrected OCR Output: {text}");

            var patterns = new List<string>
            {
                @"TK/[A-Z]{4}\d{6}",
                @"[T1I7]/[A-Z]{4}\d{6}",
                @"TK/[A-Z]{4}\d{6}[A-Z]?",
                @"[A-Z]{2}/[A-Z]{4}\d{6}",
                @"[A-Z]{2}/[A-Z]{4}\d{6}.*"
            };

            foreach (var pattern in patterns)
            {
                var regex = new System.Text.RegularExpressions.Regex(pattern);
                var match = regex.Match(text);

                if (match.Success)
                {
                    Console.WriteLine($"Regex Matched Text: {match.Value}");
                    return match.Value;
                }
            }

            Console.WriteLine($"No regex match found. Final processed text: {text}");
            return "INVALID_FORMAT";
        }

        private byte[] CropToTargetTextRegion(byte[] imageBytes)
        {
            using (var image = Image.Load<Rgba32>(imageBytes))
            {
                Console.WriteLine($"Image dimensions: Width={image.Width}, Height={image.Height}");
                int x = (int)(image.Width * 0.1);
                int y = (int)(image.Height * 0.6);
                int width = (int)(image.Width * 0.75);
                int height = (int)(image.Height * 0.3);

                if (x < 0 || y < 0 || x + width > image.Width || y + height > image.Height)
                    throw new ArgumentException("Crop rectangle exceeds image bounds.");

                image.Mutate(ctx => ctx.Crop(new Rectangle(x, y, width, height)));

                using (var croppedStream = new MemoryStream())
                {
                    image.SaveAsPng(croppedStream);
                    byte[] croppedBytes = croppedStream.ToArray();
                    File.WriteAllBytes("debug_cropped_image.png", croppedBytes);
                    Console.WriteLine("Cropped image saved as debug_cropped_image.png");
                    return croppedBytes;
                }
            }
        }

        private byte[] PreprocessImage(byte[] imageBytes)
        {
            using (var image = Image.Load<Rgba32>(imageBytes))
            {
                image.Mutate(ctx =>
                {
                    ctx.Grayscale();
                    ctx.Brightness(0.4f);
                    ctx.Contrast(1.0f);
                    ctx.GaussianSharpen(1.5f);
                });

                using (var memoryStream = new MemoryStream())
                {
                    image.SaveAsPng(memoryStream);
                    byte[] preprocessedBytes = memoryStream.ToArray();
                    File.WriteAllBytes("debug_preprocessed_image.png", preprocessedBytes);
                    Console.WriteLine("Preprocessed image saved as debug_preprocessed_image.png");
                    return preprocessedBytes;
                }
            }
        }
    }
}
