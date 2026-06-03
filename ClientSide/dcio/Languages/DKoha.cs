using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class DKoha: InterLang
    {
        public string Translated(string temp2)
        {
            try
            {
                MySqlL1 mySql = new MySqlL1();
                if (mySql.initConnection())
                {
                    if (mySql.MySqlFunction("select title from biblio where biblionumber in (select biblionumber from items where barcode = '" + DC.ItemId + "')", "SelectTitle"))
                    {
                        temp2 = DC.TitleId;
                    }
                    mySql.closeConnection();
                }
                return DC.TitleId;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ELaDKo1001:" + e.ToString());
                return "";
            }
        }
        public string TranslatedPatronname(string temp2)
        {
            try
            {
                MySqlL1 mySql = new MySqlL1();
                if (mySql.initConnection())
                {
                    //select CONCAT_WS(' ',title,surname,firstname) as Name from borrowers where cardnumber = "L1ayk"
                    if (mySql.MySqlFunction("SELECT CONCAT_WS(' ',title,surname,firstname) AS Name FROM borrowers WHERE cardnumber = '" + DC.dpID + "';", "PatronNameRetreive"))
                    {
                        temp2 = DC.userName;
                    }
                    mySql.closeConnection();
                }
                return DC.userName;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ELaDKo1002:" + e.ToString());
                return "";
            }
        }
    }
}
