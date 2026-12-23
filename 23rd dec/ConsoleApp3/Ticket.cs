using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Ticket
    {
        public int TicketId;
        public string Description;
        public string Status;
        public Ticket(int ticketId, string description, string status)
        {
            TicketId = ticketId;
            Description = description;
            Status = status;
        }
    }
}
