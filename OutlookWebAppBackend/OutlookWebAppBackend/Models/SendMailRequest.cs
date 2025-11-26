using Microsoft.AspNetCore.Http;

namespace OutlookWebAppBackend.Models
{
    public class SendMailRequest
    {
        public string Subject { get; set; }
        public string Recipients { get; set; }
        public string Body { get; set; }
        public IFormFile Attachment { get; set; }
    }

    public class MailData
    {
        public string Subject { get; set; }
        public string To { get; set; }
        public string Body { get; set; }
        public string AttachmentPath { get; set; }
    }
}
