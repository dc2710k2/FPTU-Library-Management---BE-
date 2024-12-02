using PostmarkDotNet;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using CRUD.Service;

public class EmailService : IEmailService
{
    private readonly string _postmarkApiKey;
    private readonly string _postmarkFromAddress;

    public EmailService(IConfiguration configuration)
    {
        _postmarkApiKey = configuration["EmailSettings:PostmarkApiKey"];
        _postmarkFromAddress = configuration["EmailSettings:PostmarkFromAddress"];
        //_postmarkFromAddress = configuration["EmailSettings:PostmarkFromAddress"];
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var client = new PostmarkClient(_postmarkApiKey);

        var message = new PostmarkMessage
        {
            From = _postmarkFromAddress,
            To = toEmail,
            Subject = subject,
            TextBody = body
        };

        var response = await client.SendMessageAsync(message);

      
        if (response.Status == PostmarkStatus.Success)
        {
            Console.WriteLine("Email sent successfully.");
        }
        else
        {
            Console.WriteLine($"Failed to send email. Status: {response.Status}");
        }
    }
}
