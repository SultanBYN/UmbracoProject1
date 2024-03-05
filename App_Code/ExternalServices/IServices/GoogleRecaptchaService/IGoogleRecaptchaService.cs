using UmbracoProject1.App_Code.Models.ExternalServiceModels.GoogleReCaptchaModels;

namespace UmbracoProject1.App_Code.ExternalServices.IServices.GoogleRecaptchaService;
    public interface IGoogleRecaptchaService
    {
        Task<GoogleReCaptcha> SiteVerify(GoogleReCaptcha googleReCaptcha);
    }
