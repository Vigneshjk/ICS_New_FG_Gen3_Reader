using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class D_UHF_Cipet : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            DC.mainTagReadDataASCII = new char[8];
            DC.DataModelCnt = 8;
            DC.mainTagReadDataASCII[0] = DC.tagReadDataASCII[11];
            DC.mainTagReadDataASCII[1] = DC.tagReadDataASCII[10];
            DC.mainTagReadDataASCII[2] = DC.tagReadDataASCII[9];
            DC.mainTagReadDataASCII[3] = DC.tagReadDataASCII[8];
            DC.mainTagReadDataASCII[4] = DC.tagReadDataASCII[7];
            DC.mainTagReadDataASCII[5] = DC.tagReadDataASCII[6];
            DC.checkSumVerify = true;
            dml1.BlankIndicator(DC.mainTagReadDataASCII);
            DC.indiviItemPiecePos = 1;
            DC.indivItemNoOfPieces = 1;

        }

        public void DMWrite()
        {
            // Create a new array of size 36
            DC.mainTagWriteData = new byte[12];
            DC.DataModelCnt = 16;

            // Write the tag data
            DC.mainTagWriteData[11] = DC.tagWriteDataByte[1];
            DC.mainTagWriteData[10] = DC.tagWriteDataByte[0];
            DC.mainTagWriteData[9] = DC.tagWriteDataByte[3];
            DC.mainTagWriteData[8] = DC.tagWriteDataByte[2];
            DC.mainTagWriteData[7] = DC.tagWriteDataByte[5];
            DC.mainTagWriteData[6] = DC.tagWriteDataByte[4];
            DC.mainTagWriteData[0] = 7;
            DC.mainTagWriteData[1] = 0;

        }

        public int getDataModelCnt()
        {
            return 16;
        }
    }
}
