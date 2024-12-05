using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]

public class OcrController : ControllerBase
{
    private readonly OcrService _ocrService;

    public OcrController(OcrService ocrService)
    {
        _ocrService = ocrService;
    }

    // POST: api/Ocr/ExtractText
    [HttpPost("ExtractText")]
    
    public async Task<IActionResult> ExtractTextFromImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        using (var memoryStream = new MemoryStream())
        {
            await file.CopyToAsync(memoryStream);
            var imageBytes = memoryStream.ToArray();

            // Call OCR service to get text from image
            var registrationCode = await _ocrService.GetTextFromImageAsync(imageBytes);

            if (string.IsNullOrEmpty(registrationCode))
            {
                return NotFound("No text found in the image.");
            }

            return Ok(new { RecognizedText = registrationCode });
        }
    }
}
