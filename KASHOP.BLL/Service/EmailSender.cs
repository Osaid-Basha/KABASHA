
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;

namespace KASHOP.BLL.Service
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {

            var clinet = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("albashaosayd@gmail.com", "ddzf ejbj pttj zurk")


            };
            return clinet.SendMailAsync(
                new MailMessage(from: "albashaosayd@gmail.com",to:email,subject: subject,body: htmlMessage)
                {
                    IsBodyHtml = true
                }
                );



        }
    }
}
