using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService
{
    internal interface INotificationFormatter
    {
        string Format(Notification notification);
    }
}
