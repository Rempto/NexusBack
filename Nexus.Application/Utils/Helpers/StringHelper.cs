using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace NexusApi.Application.Utils.Helpers
{
    public static class StringHelper
    {
        public static bool IsValidEmail(this string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
