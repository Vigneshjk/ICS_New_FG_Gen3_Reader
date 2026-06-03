using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Dharmaram : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            DC.mainTagReadDataASCII = new char[10];
            DC.DataModelCnt = 10;
            DC.mainTagReadDataASCII[0] = DC.tagReadDataASCII[0];
            DC.mainTagReadDataASCII[1] = DC.tagReadDataASCII[1];
            DC.mainTagReadDataASCII[2] = DC.tagReadDataASCII[2];
            DC.mainTagReadDataASCII[3] = DC.tagReadDataASCII[3];
            DC.mainTagReadDataASCII[4] = DC.tagReadDataASCII[4];
            DC.mainTagReadDataASCII[5] = DC.tagReadDataASCII[5];
            DC.mainTagReadDataASCII[6] = DC.tagReadDataASCII[6];
            DC.mainTagReadDataASCII[7] = DC.tagReadDataASCII[7];
            DC.mainTagReadDataASCII[8] = DC.tagReadDataASCII[8];
            DC.mainTagReadDataASCII[9] = DC.tagReadDataASCII[9];
            // Remove # only if it is at the end
            string itemId = new string(DC.mainTagReadDataASCII).TrimEnd('#', '\0');

            DC.mainTagReadDataASCII = itemId.PadRight(10, '\0').ToCharArray();
            dml1.BlankIndicator(DC.mainTagReadDataASCII);
            DC.indiviItemPiecePos = 1;
            DC.indivItemNoOfPieces = 1;

        }

        public void DMWrite()
        {
            // Create a new array of size 36
            DC.mainTagWriteData = new byte[64];

            // Write the tag data
            DC.mainTagWriteData[0] = DC.tagWriteDataByte[0];
            DC.mainTagWriteData[1] = DC.tagWriteDataByte[1];
            DC.mainTagWriteData[2] = DC.tagWriteDataByte[2];
            DC.mainTagWriteData[3] = DC.tagWriteDataByte[3];
            DC.mainTagWriteData[4] = DC.tagWriteDataByte[4];
            DC.mainTagWriteData[5] = DC.tagWriteDataByte[5];
            DC.mainTagWriteData[6] = DC.tagWriteDataByte[6];
            DC.mainTagWriteData[7] = DC.tagWriteDataByte[7];
            DC.mainTagWriteData[8] = DC.tagWriteDataByte[8];
            DC.mainTagWriteData[9] = DC.tagWriteDataByte[9];
            DC.mainTagWriteData[10] = 0;
            DC.mainTagWriteData[11] = 0;
            DC.mainTagWriteData[12] = 0;
            DC.mainTagWriteData[13] = 0;
            DC.mainTagWriteData[14] = 0;
            DC.mainTagWriteData[15] = 0;
            DC.mainTagWriteData[16] = 0;
            DC.mainTagWriteData[17] = 0;
            DC.mainTagWriteData[18] = 0;
            DC.mainTagWriteData[19] = 0;
            DC.mainTagWriteData[20] = 0;
            DC.mainTagWriteData[21] = 0;
            DC.mainTagWriteData[22] = 0;
            DC.mainTagWriteData[23] = 0;
            DC.mainTagWriteData[24] = 0;
            DC.mainTagWriteData[25] = 0;
            DC.mainTagWriteData[26] = 0;
            DC.mainTagWriteData[27] = 0;
            DC.mainTagWriteData[28] = 0;
            DC.mainTagWriteData[29] = 0;
            DC.mainTagWriteData[30] = 0;
            DC.mainTagWriteData[31] = 0;
            DC.mainTagWriteData[32] = 0;
            DC.mainTagWriteData[33] = 0;
            DC.mainTagWriteData[34] = 0;
            DC.mainTagWriteData[35] = 0;
        }

        public int getDataModelCnt()
        {
            return 10;
        }
    }
}




