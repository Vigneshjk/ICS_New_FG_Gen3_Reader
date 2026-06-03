using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class _2APL : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            DC.mainTagReadDataASCII = new char[20];
            DC.DataModelCnt = 20;
            DC.mainTagReadDataASCII[0] = DC.tagReadDataASCII[0];
            DC.mainTagReadDataASCII[1] = DC.tagReadDataASCII[7];
            DC.mainTagReadDataASCII[2] = DC.tagReadDataASCII[6];
            DC.mainTagReadDataASCII[3] = DC.tagReadDataASCII[5];
            DC.mainTagReadDataASCII[4] = DC.tagReadDataASCII[4];
            DC.mainTagReadDataASCII[5] = DC.tagReadDataASCII[11];
            DC.mainTagReadDataASCII[6] = DC.tagReadDataASCII[10];
            DC.mainTagReadDataASCII[7] = DC.tagReadDataASCII[9];
            DC.mainTagReadDataASCII[8] = DC.tagReadDataASCII[8];
            DC.mainTagReadDataASCII[9] = DC.tagReadDataASCII[15];
            DC.mainTagReadDataASCII[10] = DC.tagReadDataASCII[14];
            DC.mainTagReadDataASCII[11] = DC.tagReadDataASCII[13];
            DC.mainTagReadDataASCII[12] = DC.tagReadDataASCII[12];
            DC.mainTagReadDataASCII[13] = DC.tagReadDataASCII[19];
            DC.mainTagReadDataASCII[14] = DC.tagReadDataASCII[18];
            DC.mainTagReadDataASCII[15] = DC.tagReadDataASCII[17];
            DC.mainTagReadDataASCII[16] = DC.tagReadDataASCII[16];
            DC.mainTagReadDataASCII[17] = DC.tagReadDataASCII[23];
            DC.mainTagReadDataASCII[18] = DC.tagReadDataASCII[22];
            DC.mainTagReadDataASCII[19] = DC.tagReadDataASCII[21];
            dml1.BlankIndicator(DC.mainTagReadDataASCII);
            DC.indiviItemPiecePos = DC.tagReadDataASCII[1];
            DC.indivItemNoOfPieces = DC.tagReadDataASCII[2];
        }

        public void DMWrite()
        {
            // Create a new array of size 36
            DC.mainTagWriteData = new byte[64];

            // 1st digit
            DC.mainTagWriteData[0] = DC.tagWriteDataByte[0];
            // Part of the pieces to write
            DC.mainTagWriteData[1] = (byte)DC.indexNo;
            // No of pieces to write
            DC.mainTagWriteData[2] = (byte)DC.noOfPieces;
            // Standard 7b {
            DC.mainTagWriteData[3] = (byte)0x7b;
            // Write 2nd to 17th digit in reverse order of 4
            DC.mainTagWriteData[4] = DC.tagWriteDataByte[4];
            DC.mainTagWriteData[5] = DC.tagWriteDataByte[3];
            DC.mainTagWriteData[6] = DC.tagWriteDataByte[2];
            DC.mainTagWriteData[7] = DC.tagWriteDataByte[1];
            DC.mainTagWriteData[8] = DC.tagWriteDataByte[8];
            DC.mainTagWriteData[9] = DC.tagWriteDataByte[7];
            DC.mainTagWriteData[10] = DC.tagWriteDataByte[6];
            DC.mainTagWriteData[11] = DC.tagWriteDataByte[5];
            DC.mainTagWriteData[12] = DC.tagWriteDataByte[12];
            DC.mainTagWriteData[13] = DC.tagWriteDataByte[11];
            DC.mainTagWriteData[14] = DC.tagWriteDataByte[10];
            DC.mainTagWriteData[15] = DC.tagWriteDataByte[9];
            DC.mainTagWriteData[16] = DC.tagWriteDataByte[16];
            DC.mainTagWriteData[17] = DC.tagWriteDataByte[15];
            DC.mainTagWriteData[18] = DC.tagWriteDataByte[14];
            DC.mainTagWriteData[19] = DC.tagWriteDataByte[13];
            // Standard 7c }
            DC.mainTagWriteData[20] = 0x7c;
            // Write 18th to 20th digit
            DC.mainTagWriteData[21] = DC.tagWriteDataByte[19];
            DC.mainTagWriteData[22] = DC.tagWriteDataByte[18];
            DC.mainTagWriteData[23] = DC.tagWriteDataByte[17];
            // Get the country code and write Country code digit 2
            char[] tempCntryCode = dml1.GetCountryCode();
            DC.mainTagWriteData[24] = (byte)tempCntryCode[1];
            DC.mainTagWriteData[25] = (byte)tempCntryCode[0];
            // Encoding digit 1 and 2
            DC.mainTagWriteData[26] = 0;
            DC.mainTagWriteData[27] = 0;
            // Library code digit 1 to 8
            byte[] tempLibCode = dml1.GetLibraryCode();
            DC.mainTagWriteData[28] = tempLibCode[3];
            DC.mainTagWriteData[29] = tempLibCode[2];
            DC.mainTagWriteData[30] = tempLibCode[1];
            DC.mainTagWriteData[31] = tempLibCode[0];
            DC.mainTagWriteData[32] = tempLibCode[7];
            DC.mainTagWriteData[33] = tempLibCode[6];
            DC.mainTagWriteData[34] = tempLibCode[5];
            DC.mainTagWriteData[35] = tempLibCode[4];
        }

        public int getDataModelCnt()
        {
            return 20;
        }
    }
}
