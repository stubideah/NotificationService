using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService
{
    internal class EmailChannel : IChannel
    {
        public void Send(string message, string recipient)
        {
            Console.WriteLine($"{recipient} отправил сообщение {message}");
        }
    }
}
