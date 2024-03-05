using Umbraco.Cms.Web.Common.ApplicationBuilder;
namespace UmbracoProject1.App_Code.UmbracoEndpointsBuilders;
public static class UmbracoEndpointsBuilder
{
    public static IUmbracoEndpointBuilderContext UseCustomRouting(this IUmbracoEndpointBuilderContext context) 
    {
        if (!context.RuntimeState.UmbracoCanBoot())
            return context;
        context.EndpointRouteBuilder.MapControllerRoute(
            "Admin",
            "umbraco/backoffice/Feedbacks",
            new { Controller =  "Feedback", Action = "GetAllFeedbacks" });

        return context;
    }
}
