using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace OOP_Depedency_Injection_Assignments
{
    public class IEmailSender
    {
        public virtual void SendEmail(string to, string subject, string body)
        {

        }
    }

    public class SmtpEmailSender : IEmailSender
    {
        public override void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Sending email via SMTP to {to} with subject '{subject}' and body '{body}'");
        }
    }

    public class ConsoleEmailSender : IEmailSender
    {
        public override void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Sending email via Console to {to} with subject '{subject}' and body '{body}'");
        }
    }

    public class NotificationService
    {
        private readonly IEmailSender _emailSender;
        public NotificationService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }
        public void NotifyUser(string to, string subject, string body)
        {
            _emailSender.SendEmail(to, subject, body);
            Console.WriteLine("Notification sent successfully.");
        }
    }
}
