using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Suprema;

namespace _2CQR
{
    public class BioDemo : InterBioConnectivity
    {
        public bool initConnection()
        {
            string szConnection = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + @"C:\2CQR\BioMetric\BioDatabase.mdb" + ";";
            UFD_STATUS ufd_res;
            DC.demobioDatabase = new UFDatabase();
            ufd_res = DC.demobioDatabase.Open(szConnection, null, null);
            if (ufd_res != UFD_STATUS.OK)
            {
                DC.errMsg = "EInBi1003:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
            deleteDataBase();
            return true;
        }

        public void deleteDataBase()
        {
            UFD_STATUS ufd_res;

            ufd_res = DC.demobioDatabase.RemoveAllData();
        }
        public bool closeConnection()
        {
            return true;
        }
        // Get Database cOUNT
        public bool GetDataCount()
        {
            string ErrMsg = "";
            UFD_STATUS ufd_res;
            ufd_res = DC.demobioDatabase.GetDataNumber(out DC.noOfUsers);
            if (ufd_res != UFD_STATUS.OK)
            {
                UFDatabase.GetErrorString(ufd_res, out ErrMsg);
                DC.errMsg = "EInBi1004:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ErrMsg);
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
            UFD_STATUS ufd_res;
            int DBTemplateNum;
            if (DC.noOfUsers == 0)
                return true;
            ufd_res = DC.demobioDatabase.GetTemplateListWithSerial(out DC.DBTemplateK, out DC.DBTemplateSizeK, out DBTemplateNum, out DC.DBSerial);
            if (ufd_res != UFD_STATUS.OK)
            {
                DC.errMsg = "EInBi1006:";
                DC.ErrorLogFile(DC.ERRFILELOC, "EInBi1006:");
                return false;
            }
            return true;
        }

        public bool GetSpecData(int MatchIndex)
        {

            UFD_STATUS ufd_res;
            int temp1;
            string ErrMsg = "";
            byte[] Template1 = new byte[1024];
            byte[] Template2 = new byte[1024];
            int Template1Size;
            int Template2Size;
            string Memo;
            ufd_res = DC.demobioDatabase.GetDataBySerial(DC.DBSerial[MatchIndex], out DC.dpID, out temp1, Template1, out Template1Size, Template2, out Template2Size, out Memo);
            if (ufd_res != UFD_STATUS.OK)
            {
                UFDatabase.GetErrorString(ufd_res, out ErrMsg);
                DC.errMsg = "EInBi1018:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ErrMsg);
                return false;
            }
            return true;
        }

        public bool AddDatabase(string id)
        {
            UFD_STATUS ufd_res;
            ufd_res = DC.demobioDatabase.AddData(id, 0, DC.VerifyTemplate, DC.VerifyTemplateSize, null, 0, "Demo");
            if(ufd_res == UFD_STATUS.ERR_SAME_FINGER_EXIST)
            {
                DC.errMsg = "Duplicate Entry";
                return false;
            }
            else if (ufd_res != UFD_STATUS.OK)
            {
                string Error;
                UFDatabase.GetErrorString(ufd_res, out Error);
                DC.ErrorLogFile(DC.ERRFILELOC, "EInBi1016" + Error);
                DC.errMsg = "Enroll Data Failed";
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
