using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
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
            _ocrService = ocrService ?? throw new ArgumentNullException(nameof(ocrService));
        }

        /// <summary>
        /// API endpoint to scan an uploaded image and return OCR results.
        /// </summary>
        [HttpPost("scan")]
        public async Task<IActionResult> ScanImage(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                return BadRequest("No image provided.");
            }

            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    // Copy uploaded file to memory
                    await imageFile.CopyToAsync(memoryStream);
                    byte[] imageBytes = memoryStream.ToArray();

                    // Call the OCR service to perform OCR
                    string extractedText = _ocrService.PerformOcr(imageBytes);

                    // Check if the OCR output is invalid
                    if (extractedText == "INVALID_FORMAT")
                    {
                        return BadRequest("OCR output did not match the expected format.");
                    }

                    // Return OCR result as JSON
                    return Ok(new { Text = extractedText });
                }
            }
            catch (ArgumentException argEx)
            {
                // Handle invalid operation errors
                Console.WriteLine($"Invalid operation: {argEx.Message}");
                return BadRequest($"Invalid operation: {argEx.Message}");
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                Console.WriteLine($"Error during OCR processing: {ex.Message}");
                return StatusCode(500, $"Error during OCR processing: {ex.Message}");
            }
        }
    }
}
