using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class UOKLang : InterLang
    {
        public string Translated(string temp2)
        {
            try
            {
                byte[] temp3 = Encoding.Default.GetBytes(temp2);
                string temp = Encoding.UTF8.GetString(temp3);
                return temp;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ELaUOKla1001:" + e.ToString());
            }
            return "?";
        }
        public string TranslatedPatronname(string temp2)
        {
            return Translated(temp2);
        }
    }
}