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
            //Application.Run(new PP());
            // Application.Run(new WC());
            //Application.SetCompatibleTextRenderingDefault(false);
            //  Application.Run(new MailsEntry_Once());//To insert Email transactions
            //     Application.Run(new SMS_Mails_Every5Mins());//To send Email/SMS
            // Application.Run(new SMS_Mails_Every5Mins_Other());//To send others
            //    Application.Run(new AI());
            //Application.Run(new Whatsapp());
            //Application.Run(new Florida());
            //Application.Run(new MergePDF());

            // Application.Run(new Cleanup());

            // Application.Run(new _3Shape());

            // Application.Run(new iModify());

            // Application.Run(new ReportComponent());
            // Application.Run(new Cometchat());
            //  Application.Run(new JsonActivity());

            //Application.Run(new Medit());
            //Application.Run(new AutoInvoice());
            Application.Run(new MailsEntry_Once());
        }
    }
}
