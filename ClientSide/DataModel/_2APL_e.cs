using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class _2APL_e : InterDataModel
    {
        private static DES des = new DES();
        DataModelL1 dml1 = new DataModelL1();
        public void DMWrite()
        {
            // Create a new array of size 36
            DC.mainTagWriteData = new byte[64];
            string temp = des.DesEncryption(DC.tagWriteDataString, UTF8Encoding.UTF8.GetBytes("BrAHIom19Upslx5c".ToCharArray()), UTF8Encoding.UTF8.GetBytes("7sE45B9i".ToCharArray()));
            if (temp.Contains("===="))
            {
                temp = temp.Replace("====", "");
                temp += "end4";
            }
            else if (temp.Contains("==="))
            {
                temp = temp.Replace("===", "");
                temp += "ende";
            }
            else if (temp.Contains("=="))
            {
                temp = temp.Replace("==", "");
                temp += "endt";
            }
            else if (temp.Contains("="))
            {
                temp = temp.Replace("=", "");
                temp += "end";
            }
            else
            {

            }
            DC.tagWriteData = temp.ToCharArray();
            // Iterate the llop, to get the data to be written
            for (int i = 0; i < (DC.tagWriteData.Length); i++)
            {
                DC.mainTagWriteData[i] = (byte)DC.tagWriteData[i];
            }
            // Only 20 digits 
            for (int i = (DC.tagWriteData.Length); i < 40; i++)
            {
                DC.mainTagWriteData[i] = 0;
            }
            DC.DataModelCnt = 40;
        }
        public void DMRead()
        {
            try
            {
                DC.mainTagReadDataASCII = new char[40];
                string temp1 = "";
                for (int i = 0; i < DC.tagReadDataASCII.Length; i++)
                {
                    if (DC.tagReadDataASCII[i] != 0 && DC.tagReadDataASCII[i] != ' ')
                        temp1 += DC.tagReadDataASCII[i];
                }
                // string temp1 = new string(DC.tagReadDataASCII);
                if (temp1.Contains("end4"))
                {
                    temp1 = temp1.Replace("end4", "");
                    temp1 += "====";
                }
                else if (temp1.Contains("ende"))
                {
                    temp1 = temp1.Replace("ende", "");
                    temp1 += "===";
                }
                else if (temp1.Contains("endt"))
                {
                    temp1 = temp1.Replace("endt", "");
                    temp1 += "==";
                }
                else if (temp1.Contains("end"))
                {
                    temp1 = temp1.Replace("end", "");
                    temp1 += "=";
                }
                else
                {

                }
                string result = des.DecryptStringFromBytes(temp1, UTF8Encoding.UTF8.GetBytes("BrAHIom19Upslx5c".ToCharArray()), UTF8Encoding.UTF8.GetBytes("7sE45B9i".ToCharArray()));
                DC.mainTagReadDataASCII = result.ToCharArray();
                DC.DataModelCnt = DC.mainTagReadDataASCII.Length;
                dml1.BlankIndicator(DC.mainTagReadDataASCII);
                DC.checkSumVerify = true;
                DC.indiviItemPiecePos = 1;
                DC.indivItemNoOfPieces = 1;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "E2_EEn31001:" + e.ToString());
                DC.ErrorLogFile(DC.ERRFILELOC, "Error1:" + DC.DataModelCnt);

            }
        }

        public int getDataModelCnt()
        {
            return 40;
        }
    }
}
