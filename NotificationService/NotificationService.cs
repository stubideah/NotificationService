using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService
{
    internal class NotificationService
    {
        private readonly IEnumerable<IChannel> _channels;
        private readonly INotificationFormatter _formatter;
        
        public NotificationService(IEnumerable<IChannel> channels, INotificationFormatter formatter)
        {
            _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
            _channels = channels ?? throw new ArgumentNullException(nameof(channels));
        }

        public NotificationService(INotificationFormatter formatter, List<IChannel> channels)
        {
            _formatter = formatter;
            _channels = channels;
        }

        public void Send(Notification notification)
        {
            if (notification == null) throw new ArgumentNullException(nameof(notification));

            var message = _formatter.Format(notification);

            foreach (var channel in _channels)
            {
                channel.Send(message, notification.Recipient);
            }
        }
    }
}
