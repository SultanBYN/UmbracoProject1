using UmbracoProject1.App_Code.ExternalServices.IServices.GoogleRecaptchaService;
using UmbracoProject1.App_Code.ExternalServices.Services.GoogleReCaptchaService;
using UmbracoProject1.App_Code.Models.AppSettingModels;

namespace UmbracoProject1.App_Code.ServiceCollections;
public static partial class ServiceCollections
{
    public static IServiceCollection AddCustomGoogleReCaptchaService(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<GoogleRecaptchaSettings>(config.GetSection(GoogleRecaptchaSettings.GoogleRecaptchaSetting));

        services.AddHttpClient<IGoogleRecaptchaService, GoogleRecaptchaService>();

        return services;
    }
}
