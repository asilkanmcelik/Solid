using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.S
{
    public class MessageService
    {
        public void SendMessage(string message) 
        {
            Console.WriteLine("Sending message: " + message);
        }
    }
}
