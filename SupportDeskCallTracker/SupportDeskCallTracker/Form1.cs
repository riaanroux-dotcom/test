using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SupportDeskCallTracker
{
    public class CallLog
    {
        public string ClientName { get; set; }
        public string TicketRef { get; set; }
        public int Duration { get; set; }

        //Constructor to build our object
        public CallLog(string clientName, string ticketRef, int duration)
        {
            ClientName = clientName;
            TicketRef = ticketRef;
            Duration = duration;
        }
    }
    public partial class Form1 : Form
    {
        //1. Defiine the blueprint for the call Record
        private List<CallLog> callList = new List<CallLog>();

        public Form1()
        {
            InitializeComponent();
        }

        //Save a record
        private void btnSaveCall_Click(object sender, EventArgs e)
        {
            string client = txtClientName.Text.Trim();
            string ticket = txtTicketRef.Text.Trim();
            string rawDuration = txtDuration.Text.Trim();

            //Check for empty inputs

            if (string.IsNullOrEmpty(client) || string.IsNullOrEmpty(ticket) || string.IsNullOrEmpty(rawDuration))
            {
                MessageBox.Show("Error : Please enter the needed values in all the fields");
                return;
            }

            //Numericv validation for rawDuration 

            if (!int.TryParse(rawDuration, out int durationInMinutes) || durationInMinutes <= 0)
            {
                MessageBox.Show("Error : Call duration must be a whole number ");
                return;
            }

            //All checks passed -> Instantiate object and add it to our list
            CallLog newCall = new CallLog(client, ticket, durationInMinutes);
            callList.Add(newCall);

            MessageBox.Show($"Success : Ticket {ticket} has been logged");

            txtClientName.Clear();
            txtTicketRef.Clear();
            txtDuration.Clear();
            
        }



    }
}
