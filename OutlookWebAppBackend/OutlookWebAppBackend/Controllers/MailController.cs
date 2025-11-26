using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OutlookWebAppBackend.Models;
using System.Text.Json;

namespace OutlookWebAppBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MailController : ControllerBase
    {
        [HttpPost("send")]
        public async Task<IActionResult> SendMail([FromForm] SendMailRequest request)
        {
            if (string.IsNullOrEmpty(request.Subject))
                return BadRequest(new { error = "חובה לציין נושא (Subject)." });

            var folder = @"C:\OutlookHelper";
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string attachmentPath = null;
            if (request.Attachment != null)
            {
                attachmentPath = Path.Combine(folder, request.Attachment.FileName);
                using (var stream = new FileStream(attachmentPath, FileMode.Create))
                {
                    await request.Attachment.CopyToAsync(stream);
                }
            }

            var recipients = request.Recipients
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim());

            var mails = recipients.Select(r => new MailData
            {
                Subject = request.Subject,
                To = r,
                Body = request.Body,
                AttachmentPath = attachmentPath
            }).ToArray();

            var jsonPath = Path.Combine(folder, "mail.json");
            await System.IO.File.WriteAllTextAsync(jsonPath, JsonSerializer.Serialize(mails));

            return Ok(new { message = "הטיוטות נוצרו בהצלחה ב-OutlookHelper!" });
        }
    }
}
