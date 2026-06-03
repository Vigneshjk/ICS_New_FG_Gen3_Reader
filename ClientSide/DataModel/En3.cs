using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class En3 : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            try
            {
                if (DC.tagReadDataASCII[9] == 36 && DC.tagReadDataASCII[10] == 36 && DC.tagReadDataASCII[11] == 0)
                {
                    byte[] temp = { (byte)DC.tagReadDataASCII[8] };
                    DC.mainTagReadDataASCII = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                }
                else if (DC.tagReadDataASCII[10] == 36 && DC.tagReadDataASCII[11] == 36)
                {
                    byte[] temp = { (byte)DC.tagReadDataASCII[9], (byte)DC.tagReadDataASCII[8] };
                    DC.mainTagReadDataASCII = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                }
                else if (DC.tagReadDataASCII[9] >= 65 && DC.tagReadDataASCII[10] == 66)
                {
                    int temp = (DC.tagReadDataASCII[9] - 64) * 256 + DC.tagReadDataASCII[8];
                    DC.mainTagReadDataASCII = temp.ToString().ToCharArray();
                }
                else
                    DC.mainTagReadDataASCII = "".ToCharArray();
                DC.DataModelCnt = DC.mainTagReadDataASCII.Length;
                dml1.BlankIndicator(DC.mainTagReadDataASCII);
                DC.checkSumVerify = true;
                DC.indiviItemPiecePos = DC.tagReadDataASCII[1];
                DC.indivItemNoOfPieces = DC.tagReadDataASCII[2];
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EDaEn31001:" + e.ToString());
            }
        }

        // En3 Write
        public void DMWrite()
        {
            try
            {
                string tempHex = Int64.Parse(DC.tagWriteDataString).ToString("X");
                if (tempHex.Length % 2 == 1)
                    tempHex = "0" + tempHex;
                byte[] Data;
                Data = Enumerable.Range(0, tempHex.Length)
                 .Where(x => x % 2 == 0)
                 .Select(x => Convert.ToByte(tempHex.Substring(x, 2), 16))
                 .ToArray();
                // Create a new array of size 36
                DC.mainTagWriteData = new byte[64];
                // 1st digit
                DC.mainTagWriteData[0] = 1;
                // Part of the pieces to write
                DC.mainTagWriteData[1] = 4;
                // No of pieces to write
                DC.mainTagWriteData[2] = 83;
                // Write the tag data
                DC.mainTagWriteData[3] = 76;
                DC.mainTagWriteData[4] = 0;
                DC.mainTagWriteData[5] = 204;
                DC.mainTagWriteData[6] = 204;
                DC.mainTagWriteData[7] = 0;
                DC.mainTagWriteData[8] = Data[1];
                DC.mainTagWriteData[9] = Data[0];
                DC.mainTagWriteData[10] = 36;
                DC.mainTagWriteData[11] = 36;
                DC.mainTagWriteData[12] = 0;
                DC.mainTagWriteData[13] = 0;
                DC.mainTagWriteData[14] = 15;
                DC.mainTagWriteData[15] = 0;
                DC.mainTagWriteData[16] = 16;
                DC.mainTagWriteData[17] = 156;
                DC.mainTagWriteData[18] = 2;
                DC.mainTagWriteData[19] = 0;
                DC.mainTagWriteData[20] = 0;
                DC.mainTagWriteData[21] = 0;
                DC.mainTagWriteData[22] = 96;
                DC.mainTagWriteData[23] = 49;
                DC.mainTagWriteData[24] = 0;
                DC.mainTagWriteData[25] = 0;
                DC.mainTagWriteData[26] = 0;
                DC.mainTagWriteData[27] = 0;
                DC.mainTagWriteData[28] = 0;
                DC.mainTagWriteData[29] = 0;
                DC.mainTagWriteData[30] = 0;
                DC.mainTagWriteData[31] = 0;
                DC.mainTagWriteData[32] = 73;
                DC.mainTagWriteData[33] = 78;
                DC.mainTagWriteData[34] = 68;
                DC.mainTagWriteData[35] = 0;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EDcUt1008:" + e.ToString());
            }
        }

        public int getDataModelCnt()
        {
            return 16;
        }
    }
}
