using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class EmailService //Following SRP - only touched when notification services are needed.
    {
        public void SendEmail()
        {
            Console.WriteLine("Sending Email");
        }
    }
}
