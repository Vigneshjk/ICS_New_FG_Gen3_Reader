using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Hindi : InterLang
    {
        public string Translated(string temp2)
        {
            try
            {
                byte[] temp3 = Encoding.Default.GetBytes(temp2);
                string temp4 = Encoding.UTF8.GetString(temp3);
                byte[] temp5 = Encoding.GetEncoding(57002).GetBytes(temp4);
                return (Encoding.GetEncoding(57002).GetString(temp5));
            }
            //try
            //{
            //    // Convert mojibake Windows-1252 bytes to UTF-8 string
            //    byte[] bytes = Encoding.GetEncoding("Windows-1252").GetBytes(temp2);
            //    string fixedText = Encoding.UTF8.GetString(bytes);
            //    return fixedText;
            //    //Console.OutputEncoding = Encoding.UTF8;
            //    //Console.WriteLine("✅ Fixed Hindi Text: " + fixedText);
            //}

            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ELaHi1001:" + e.ToString());
                return "";
            }
        }
        public string TranslatedPatronname(string temp2)
        {
            return Translated(temp2);
        }
    }
}
