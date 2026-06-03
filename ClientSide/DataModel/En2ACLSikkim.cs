using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class En2ACLSikkim : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            try
            {
                string temp = "";
                DC.mainTagReadDataASCII = new char[8];
                DC.DataModelCnt = 8;
                for (int i = 3; i >= 0; i--)
                {
                    if ((DC.tagReadData[i] > 47 && DC.tagReadData[i] < 58) || (DC.tagReadData[i] > 64 && DC.tagReadData[i] < 91) || (DC.tagReadData[i] > 96 && DC.tagReadData[i] < 123))
                        temp += DC.tagReadDataASCII[i];
                }
                for (int i = 7; i >= 4; i--)
                {
                    if ((DC.tagReadData[i] > 47 && DC.tagReadData[i] < 58) || (DC.tagReadData[i] > 64 && DC.tagReadData[i] < 91) || (DC.tagReadData[i] > 96 && DC.tagReadData[i] < 123))
                        temp += DC.tagReadDataASCII[i];
                }
               // temp = temp.TrimStart('0');
                DC.mainTagReadDataASCII = temp.ToCharArray();
                dml1.BlankIndicator(DC.mainTagReadDataASCII);
                DC.indiviItemPiecePos = 1;
                DC.indivItemNoOfPieces = 1;
                DC.checkSumVerify = true;
            }
            catch
            {
                DC.blankIndicator = 0;
                DC.indiviItemPiecePos = 1;
                DC.indivItemNoOfPieces = 1;
            }
        }

        public int getDataModelCnt()
        {
            return DC.DataModelCnt;
        }

        public void DMWrite()
        {
            // Create a new array of size 36
            DC.mainTagWriteData = new byte[64];
            try
            {
                int j = 0;

                for (int i = 0; i < 10; i++)
                    DC.mainTagWriteData[i] = 0;
                for (int i = DC.tagWriteData.Length - 5; (i < 4) && (i >= 0); i--)
                {
                    if ((DC.tagWriteDataByte[i] > 47 && DC.tagWriteDataByte[i] < 58) || (DC.tagWriteDataByte[i] > 64 && DC.tagWriteDataByte[i] < 91) || (DC.tagWriteDataByte[i] > 96 && DC.tagWriteDataByte[i] < 123))
                        DC.mainTagWriteData[j++] = DC.tagWriteDataByte[i];
                }
                j = 4;
                for (int i = DC.tagWriteData.Length - 1; i > DC.tagWriteData.Length - 5; i--)
                {
                    if ((DC.tagWriteDataByte[i] > 47 && DC.tagWriteDataByte[i] < 58) || (DC.tagWriteDataByte[i] > 64 && DC.tagWriteDataByte[i] < 91) || (DC.tagWriteDataByte[i] > 96 && DC.tagWriteDataByte[i] < 123))
                        DC.mainTagWriteData[j++] = DC.tagWriteDataByte[i];
                }
            }
            catch
            {
            }

        }
    }
}
