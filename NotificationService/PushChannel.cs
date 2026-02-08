using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService
{
    internal class PushChannel : IChannel
    {
        public void Send(string message, string recipient)
        {
            Console.WriteLine($"[PUSH to {recipient}] {message}");
        }
    }
}
