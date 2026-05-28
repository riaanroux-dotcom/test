using System;
using System.Collections.Generic;
using System.Text;

namespace SectionC___CodeRecap
{

    public class Ticket
    {
        public string ClientName { get; set; }

        public string IssueDiscription { get; set; }

        public Ticket(string clientName, string issueDiscription)
        {
            ClientName = clientName;
            IssueDiscription = issueDiscription;
        }

        
    }
}
