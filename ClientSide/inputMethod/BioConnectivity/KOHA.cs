using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class KOHA : InterBioConnectivity
    {
        MySqlInCon sql = new MySqlInCon();
        public bool initConnection()
        {
            return (sql.initConnection());
        }

        public bool closeConnection()
        {
            return (sql.closeConnection());
        }
        // To get DataBase Count
        public bool GetDataCount()
        {
            if (!(sql.sqlFunction("SELECT COUNT(*) FROM borrowers", "SelectDataBaseCount")))
            {
                DC.errMsg = "EInBi1011:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
            else
            {
                DC.DBTemplateK = new byte[DC.noOfUsers][];
                DC.DBTemplateSizeK = new int[DC.noOfUsers];
                DC.DBCardNo = new string[DC.noOfUsers];
                return true;
            }
        }

        // To get DataBase Data
        public bool GetDataBaseData()
        {
            for (int DBCnt = 0; DBCnt < DC.noOfUsers; DBCnt++)
                DC.DBTemplateK[DBCnt] = new byte[1024];
            if (!sql.sqlFunction("SELECT " + DC.dAHolder[(int)DC.dAName.BioTable1] + ", " + DC.dAHolder[(int)DC.dAName.BioTable2] + ", cardnumber FROM borrowers", "SelectDataBaseBioSpec"))
            {
                DC.errMsg = "EInBi1012:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
            return true;
        }

        public bool GetSpecData(int MatchIndex)
        {
            DC.dpID = DC.DBCardNo[MatchIndex];
            return true;
        }

        public bool AddDatabase(string id)
        {
            string result = Util.ByteArrayToString(DC.VerifyTemplate);
            if (sql.sqlFunction("UPDATE borrowers SET " + DC.dAHolder[(int)DC.dAName.BioTable1] + "= '" + result + "', " + DC.dAHolder[(int)DC.dAName.BioTable2] + " = '" + DC.VerifyTemplateSize + "' WHERE cardnumber = '" + id + "'", "Update"))
            {
                if (DC.Sqlsts == true)
                {
                    return true;
                }
                else
                {
                    DC.errMsg = "User Not Registered";
                }
            }
            else
                DC.errMsg = "Enroll Data Failed";
            return false;
        }
    }
}
