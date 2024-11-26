using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.PixelFormats;
using System.IO;
using System.Threading.Tasks;

namespace Tesseract_OCR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OcrController : ControllerBase
    {
        private readonly OcrService _ocrService;

        public OcrController(OcrService ocrService)
        {
            _ocrService = ocrService;
        }

        [HttpPost("scan")]
        public async Task<IActionResult> ScanImage(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return BadRequest("No image provided.");

            using (var memoryStream = new MemoryStream())
            {
                await imageFile.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();

                // Process the image before OCR
                byte[] processedImageBytes = ProcessImage(imageBytes);

                try
                {
                    // Perform OCR on the processed image
                    string extractedText = _ocrService.PerformOcr(processedImageBytes);
                    return Ok(new { Text = extractedText });
                }
                catch (Exception ex)
                {
                    // Log exception (you may want to use a logging framework tesst)
                    return StatusCode(500, $"Error during OCR processing: {ex.Message}");
                }
            }
        }

        private byte[] ProcessImage(byte[] imageBytes)
        {

          

      

            using (var image = Image.Load<Rgba32>(imageBytes))
            {
                // Standardize the resolution to 300 DPI for better OCR recognition
                image.Metadata.VerticalResolution = 900;
                image.Metadata.HorizontalResolution = 900;

                // Resize the image to maintain the original aspect ratio
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(1280, 900), // Adjust size as needed
                    Mode = ResizeMode.Max
                }));


                // Adjust contrast for better text visibility
                image.Mutate(x => x.Contrast(1.1f)); // Slightly increase contrast

               


                // Save the processed image to a memory stream
                using (var processedStream = new MemoryStream())
                {
                    image.SaveAsPng(processedStream);
                    return processedStream.ToArray();
                }
            }
        }








    }
}
