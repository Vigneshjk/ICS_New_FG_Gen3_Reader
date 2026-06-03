using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
   public class En1:InterDataModel
    {
       DataModelL1 dml1 = new DataModelL1();
       public void DMRead()
       {
           DC.mainTagReadDataASCII = new char[16];
           DC.DataModelCnt = 16;
           byte[] tempTagReadData = new byte[3];
           tempTagReadData[0] = (byte)(DC.tagReadData[10] & 0x0f);
           tempTagReadData[1] = DC.tagReadData[9];
           tempTagReadData[2] = DC.tagReadData[8];
           try
           {
               string tempString1 = string.Concat(tempTagReadData.Select(b => Convert.ToString(b, 16).PadLeft(2, '0')));
               DC.mainTagReadDataASCII = Int64.Parse(tempString1, System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
               dml1.BlankIndicator(DC.mainTagReadDataASCII);
               DC.indiviItemPiecePos = 1;
               DC.indivItemNoOfPieces = 1;
               DC.checkSumVerify = true;
           }
           catch
           {
               DC.checkSumVerify = false;
           }
           dml1.BlankIndicator(DC.mainTagReadDataASCII);
           DC.indiviItemPiecePos = 1;
           DC.indivItemNoOfPieces = 1;
       }

        public void DMWrite()
        {

        }

        public int getDataModelCnt()
        {
            return 16;
        }
    }
}
