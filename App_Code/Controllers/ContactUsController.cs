using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Persistence.EFCore.Scoping;
using Umbraco.Cms.Web.Common.Controllers;
using UmbracoProject1.App_Code.CustomDBContexts;
using UmbracoProject1.App_Code.ExternalServices.IServices.GoogleRecaptchaService;
using UmbracoProject1.App_Code.Models.CustomEntities.ContactUs;
using UmbracoProject1.App_Code.Models.ExternalServiceModels.GoogleReCaptchaModels;

namespace UmbracoProject1.App_Code.Controllers
{
    public class ContactUsController : UmbracoApiController
    {
        private readonly IEFCoreScopeProvider<CustomDBContext> _efCoreScopeProvider;
        private readonly IGoogleRecaptchaService _googleRecaptchaService;

        public ContactUsController(IEFCoreScopeProvider<CustomDBContext> eFCoreScopeProvider, IGoogleRecaptchaService googleRecaptchaService)
        {
            _efCoreScopeProvider = eFCoreScopeProvider;
            _googleRecaptchaService = googleRecaptchaService;
    }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            using IEfCoreScope<CustomDBContext> scope = _efCoreScopeProvider.CreateScope();
            IEnumerable<ContactUs> feedback = await scope.ExecuteWithContextAsync(async db => db.ContactUs.ToArray());

            scope.Complete();
            return Ok(feedback);

        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            using IEfCoreScope<CustomDBContext> scope = _efCoreScopeProvider.CreateScope();
            ContactUs? feedbacks = await scope.ExecuteWithContextAsync(async db => db.ContactUs.FirstOrDefault(x => x.Id == id));

            scope.Complete();
            return Ok(feedbacks);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(ContactUs feedback)
        {
            GoogleReCaptcha googleReCaptchaResponse = await _googleRecaptchaService
            .SiteVerify(new GoogleReCaptcha { GoogleRecaptchaToken = feedback.GoogleRecaptchaToken });

            if (googleReCaptchaResponse.success)
            {
                return new BadRequestResult();
            }

            using IEfCoreScope<CustomDBContext> scope = _efCoreScopeProvider.CreateScope();
            await scope.ExecuteWithContextAsync<Task>(async db =>
            {
                db.ContactUs.Add(feedback);
                await db.SaveChangesAsync();
            });

            scope.Complete();
             return Ok();
        }

    }
}
