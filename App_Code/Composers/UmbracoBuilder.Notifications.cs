using Umbraco.Cms.Core.Notifications;
using UmbracoProject1.App_Code.Notifications;

namespace UmbracoProject1.App_Code.Composers
{
    public static partial class UmbracoBuilder
    {
        public static IUmbracoBuilder AddCustomNotificationServices(this IUmbracoBuilder builder)
        {
            builder.AddNotificationHandler<ContentPublishingNotification, GoogleSearchAPIKeyNotification>();
            builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, RunCustomDBContextMirgrationNotification>();

            return builder;
        }
    }
}
