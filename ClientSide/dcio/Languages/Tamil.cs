using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Tamil : InterLang
    {
        public string Translated(string temp2)
        {
            try
            {
                byte[] temp3 = Encoding.Default.GetBytes(temp2);
                string temp4 = Encoding.UTF8.GetString(temp3);
                byte[] temp5 = Encoding.GetEncoding(57004).GetBytes(temp4);
                return (Encoding.GetEncoding(57004).GetString(temp5));
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ELaTa1001:" + e.ToString());
                return "";
            }
        }
        public string TranslatedPatronname(string temp2)
        {
            return Translated(temp2);
        }
    }
}
