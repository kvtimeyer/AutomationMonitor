using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace AutomationMonitor
{
    class Email
    {
        private static System.Collections.Specialized.NameValueCollection DataCollection = ConfigurationManager.AppSettings;


        // Send New email
        public static void SendEmail(StringCollection emails, string body, string subject, string attachement)
        {
            string todaysDate = DateTime.Now.ToString("MM/dd/yyyy");

            // Create Email Object 
            MailMessage message = new MailMessage();
            SmtpClient smtp = new SmtpClient();
            foreach (string email in emails) { message.To.Add(new MailAddress(email)); }
            message.From = new MailAddress("noreply@kvnational.com");
            message.Subject = $"{subject} {todaysDate}";
            message.Body = body;
            if (attachement != null) {  
                Attachment attach = new Attachment(attachement);
                message.Attachments.Add(attach);
            }

            // SMTP vars
            smtp.Port = Int32.Parse(DataCollection["EmailPort"]);
            smtp.Host = DataCollection["EmailHost"];
            smtp.EnableSsl = bool.Parse(DataCollection["EmailEnableSsl"]);
            smtp.UseDefaultCredentials = bool.Parse(DataCollection["EmailUseDefaultCredentials"]);
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
          
            
            // Send
            smtp.Send(message);

            Log.log($"--Sent");
            
        }
    }
}
