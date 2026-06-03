using System;
using System.Security.Cryptography;
using System.Text;

namespace _2CQR
{
    // To do the Hashing of Password
    public partial class HashClass
    {
        // Checks if the strings hash match with the hash saved in database
        public bool md5check(string tempPassword)
        {
            try
            {
                // Create MD5
                using (MD5 md5Hash = MD5.Create())
                {
                    // Verify if the MD5 hash matcher
                    if (VerifyMd5Hash(md5Hash, tempPassword, DC.passwordDB))
                        return true;
                    else
                        return false;

                }
            }
            // Catch exception if any and return false
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
                return false;
            }
        }

        // Get the MD5 hash of the input string
        public string GetMd5Hash(MD5 md5Hash, string input)
        {
            // Convert the input string to a byte array and compute the hash. 
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes 
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data  
            // and format each one as a hexadecimal string. 
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string. 
            return sBuilder.ToString();
        }

        // Verify a hash against a string. 
        public bool VerifyMd5Hash(MD5 md5Hash, string input, string hash)
        {
            // Hash the input. 
            string hashOfInput = GetMd5Hash(md5Hash, input);

            // Create a StringComparer an compare the hashes.
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            if (0 == comparer.Compare(hashOfInput, hash))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
