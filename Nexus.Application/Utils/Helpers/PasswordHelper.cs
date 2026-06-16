using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace NexusApi.Application.Utils.Helpers
{
    public static class PasswordHelper
    {
        public static string GeneratePassword(int length)
        {
            const string allowedChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            byte[] randomBytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            var result = new StringBuilder(length);
            foreach (byte b in randomBytes)
            {
                result.Append(allowedChars[b % allowedChars.Length]);
            }
            return result.ToString();
        }
    }
}
