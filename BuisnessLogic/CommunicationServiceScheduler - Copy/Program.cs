using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CommunicationServiceScheduler
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MailsEntry_Once());//To insert Email transactions
            Application.Run(new SMS_Mails_Every5Mins());//To send Email/SMS
           
        }
    }
}
