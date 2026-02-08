using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var notification = new Notification(
                recipient: "user@mail.com",
                type: NotificationType.OrderShipped,
                data: new Dictionary<string, string>()
                {
                    { "OrderId", "123" },
                    { "Date", "2024-01-01" }
                }
            );

            INotificationFormatter formatter = new SimpleNotificationFormatter();

            var channels = new List<IChannel>()
            {
                new EmailChannel(),
                new PushChannel()
            };

            var notificationService = new NotificationService(formatter, channels);

            notificationService.Send(notification);
        }
    }
}
