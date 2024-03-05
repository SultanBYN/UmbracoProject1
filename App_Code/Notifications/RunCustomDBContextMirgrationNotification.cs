using Microsoft.EntityFrameworkCore;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;
using UmbracoProject1.App_Code.CustomDBContexts;

namespace UmbracoProject1.App_Code.Notifications
{
    public class RunCustomDBContextMirgrationNotification : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
    {
        private readonly CustomDBContext _customDBContexts;

        public RunCustomDBContextMirgrationNotification(CustomDBContext customDBContexts) =>
            _customDBContexts = customDBContexts;
        public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
        {
            try
            {
                IEnumerable<string> pendingMigrations = _customDBContexts.Database.GetPendingMigrations();

                if (pendingMigrations.Any())
                {
                    _customDBContexts.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}
