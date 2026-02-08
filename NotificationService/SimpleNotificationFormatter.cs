using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService
{
    internal class SimpleNotificationFormatter : INotificationFormatter
    {
        public string Format(Notification notification)
        {
            var data = string.Join(", ",
                notification.Data.Select(kv => $"{kv.Key}={kv.Value}"));

            return $"{notification.Type}: {data}";
        }
    }
}
