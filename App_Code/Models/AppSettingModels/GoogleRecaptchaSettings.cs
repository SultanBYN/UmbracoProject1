namespace UmbracoProject1.App_Code.Models.AppSettingModels
{
    public class GoogleRecaptchaSettings
    {
        public const string GoogleRecaptchaSetting = "GoogleRecaptchaSettings";
        public string SiteKey { get; set; }
        public string SecretKey { get; set; }
    }
}
