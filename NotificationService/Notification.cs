using System.Collections.Generic;

namespace NotificationService
{
    public class Notification
    {
        public string Recipient { get; }
        public NotificationType Type { get; }
        public IReadOnlyDictionary<string, string> Data {  get;}

        public Notification(
            string recipient,
            NotificationType type,
            IReadOnlyDictionary<string, string> data)
        {
            Recipient = recipient;
            Type = type;
            Data = data;
        }
    }
}