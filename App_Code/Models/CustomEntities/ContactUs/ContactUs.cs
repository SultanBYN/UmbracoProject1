using System.ComponentModel.DataAnnotations.Schema;

namespace UmbracoProject1.App_Code.Models.CustomEntities.ContactUs
{
    public class ContactUs
    {
        public int Id { get; set; }

        public string? FullName { get; set; }

        public required string Email { get; set; }

        public required string Subject { get; set; }

        public required string Message { get; set; } = string.Empty;

        [NotMapped]
        public string GoogleRecaptchaToken { get; set; }
    }
}
