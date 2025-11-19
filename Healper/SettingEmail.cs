using Company.PL.Healper;
using System;
using System.Net;
using System.Net.Mail;

namespace Company.PL.Helper
{
    public static class EmailSetting
    {
        public static bool SendEmail(Email email)
        {
            try
            {
                var client = new SmtpClient("smtp.gmail.com", 587);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential("m.hussein0074@gmail.com", "kyavstwosnyxpwrw");
                client.Send("m.hussein0074@gmail.com", email.To, email.Subject, email.Body);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
