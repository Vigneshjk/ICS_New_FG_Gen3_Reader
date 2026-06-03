using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class En3CSL : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            int count = 0;
            DC.mainTagReadDataASCII = new char[20];
            DC.DataModelCnt = 20;
            if (DC.tagReadDataASCII[0] == 35 && DC.tagReadDataASCII[1] == 35 && DC.tagReadDataASCII[2] == 35 && DC.tagReadDataASCII[3] == 35)
            {
                DC.mainTagReadDataASCII = new char[11];
                DC.mainTagReadDataASCII[0] = DC.tagReadDataASCII[4];
                DC.mainTagReadDataASCII[1] = DC.tagReadDataASCII[5];
                DC.mainTagReadDataASCII[2] = DC.tagReadDataASCII[6];
                DC.mainTagReadDataASCII[3] = DC.tagReadDataASCII[7];
                DC.mainTagReadDataASCII[4] = DC.tagReadDataASCII[8];
                DC.mainTagReadDataASCII[5] = DC.tagReadDataASCII[9];
                DC.mainTagReadDataASCII[6] = DC.tagReadDataASCII[10];
                DC.mainTagReadDataASCII[7] = DC.tagReadDataASCII[11];
                DC.mainTagReadDataASCII[8] = DC.tagReadDataASCII[12];
                DC.mainTagReadDataASCII[9] = DC.tagReadDataASCII[13];
                DC.mainTagReadDataASCII[10] = DC.tagReadDataASCII[14];
            }
            else if ((byte)DC.tagReadDataASCII[0] == 17)
            {
                DC.mainTagReadDataASCII[0] = DC.tagReadDataASCII[3];
                DC.mainTagReadDataASCII[1] = DC.tagReadDataASCII[4];
                DC.mainTagReadDataASCII[2] = DC.tagReadDataASCII[5];
                DC.mainTagReadDataASCII[3] = DC.tagReadDataASCII[6];
                DC.mainTagReadDataASCII[4] = DC.tagReadDataASCII[7];
                DC.mainTagReadDataASCII[5] = DC.tagReadDataASCII[8];
                DC.mainTagReadDataASCII[6] = DC.tagReadDataASCII[9];
                DC.mainTagReadDataASCII[7] = DC.tagReadDataASCII[10];
                DC.mainTagReadDataASCII[8] = DC.tagReadDataASCII[11];
                DC.mainTagReadDataASCII[9] = DC.tagReadDataASCII[12];
            }
            else if ((byte)DC.tagReadDataASCII[0] == 1 && (byte)DC.tagReadDataASCII[10] == 133)
            {
                try
                {
                    DC.mainTagReadDataASCII[count++] = 'H';
                    DC.mainTagReadDataASCII[count++] = 'T';
                }
                catch
                {

                }
                byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 64), (byte)DC.tagReadDataASCII[8] };
                char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                for (int i = 0; i < data.Length; i++)
                {
                    DC.mainTagReadDataASCII[count++] = data[i];
                }
            }
            else if ((byte)DC.tagReadDataASCII[0] == 1 && (byte)DC.tagReadDataASCII[1] == 85 && DC.tagReadDataASCII[10] == 68 && DC.tagReadDataASCII[11] == 5)
            {
                try
                {
                    DC.mainTagReadDataASCII[count++] = 'T';
                    DC.mainTagReadDataASCII[count++] = 'H';
                }
                catch
                {

                }
                byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 128), (byte)DC.tagReadDataASCII[8] };
                char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                for (int i = 0; i < data.Length; i++)
                {
                    DC.mainTagReadDataASCII[count++] = data[i];
                }
            }
            else if ((byte)DC.tagReadDataASCII[0] == 1 && (byte)DC.tagReadDataASCII[1] == 85 && Char.IsUpper(DC.tagReadDataASCII[10]) && char.IsUpper(DC.tagReadDataASCII[11]))
            {
                try
                {
                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[11];
                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
                }
                catch
                {

                }
                byte[] temp = { (byte)(DC.tagReadDataASCII[9]), (byte)DC.tagReadDataASCII[8] };
                char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                for (int i = 0; i < data.Length; i++)
                {
                    DC.mainTagReadDataASCII[count++] = data[i];
                }
            }
            else if ((byte)DC.tagReadDataASCII[0] == 1 && ((byte)DC.tagReadDataASCII[1] == 85 || (byte)DC.tagReadDataASCII[1] == 4) && Char.IsUpper(DC.tagReadDataASCII[9]) && char.IsUpper(DC.tagReadDataASCII[10]))
            {
                try
                {
                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[9];
                }
                catch
                {

                }
                byte[] temp = { (byte)DC.tagReadDataASCII[8] };
                char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                for (int i = 0; i < data.Length; i++)
                {
                    DC.mainTagReadDataASCII[count++] = data[i];
                }
            }
            else if ((byte)DC.tagReadDataASCII[0] == 1 && ((byte)DC.tagReadDataASCII[1] == 85 || (byte)DC.tagReadDataASCII[1] == 61) && DC.tagReadDataASCII[10] == 36 && DC.tagReadDataASCII[11] == 5)
            {
                try
                {
                    DC.mainTagReadDataASCII[count++] = 'R';
                    DC.mainTagReadDataASCII[count++] = 'H';
                }
                catch
                {

                }
                byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 128), (byte)DC.tagReadDataASCII[8] };
                char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                for (int i = 0; i < data.Length; i++)
                {
                    DC.mainTagReadDataASCII[count++] = data[i];
                }
            }
            else if ((byte)DC.tagReadDataASCII[0] != 0)
            {
                try
                {
                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[11];
                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
                }
                catch
                {

                }
                byte[] temp = { (byte)(DC.tagReadDataASCII[9]), (byte)DC.tagReadDataASCII[8] };
                char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                for (int i = 0; i < data.Length; i++)
                {
                    DC.mainTagReadDataASCII[count++] = data[i];
                }
            }
            else
                DC.mainTagReadDataASCII = "".ToCharArray();
            DC.DataModelCnt = DC.mainTagReadDataASCII.Length;
            dml1.BlankIndicator(DC.mainTagReadDataASCII);
            DC.checkSumVerify = true;
            DC.indiviItemPiecePos = 1;
            DC.indivItemNoOfPieces = 1;
        }


        public void DMWrite()
        {
           
                // Create a new array of size 36
                DC.mainTagWriteData = new byte[64];

                // Write the tag data
                DC.mainTagWriteData[0] = 35;
                DC.mainTagWriteData[1] = 35;
                DC.mainTagWriteData[2] = 35;
                DC.mainTagWriteData[3] = 35;
                DC.mainTagWriteData[4] = DC.tagWriteDataByte[0];
                DC.mainTagWriteData[5] = DC.tagWriteDataByte[1];
                DC.mainTagWriteData[6] = DC.tagWriteDataByte[2];
                DC.mainTagWriteData[7] = DC.tagWriteDataByte[3];
                DC.mainTagWriteData[8] = DC.tagWriteDataByte[4];
                DC.mainTagWriteData[9] = DC.tagWriteDataByte[5];
                DC.mainTagWriteData[10] = DC.tagWriteDataByte[6];
                DC.mainTagWriteData[11] = DC.tagWriteDataByte[7];
                DC.mainTagWriteData[12] = DC.tagWriteDataByte[8];
                DC.mainTagWriteData[13] = DC.tagWriteDataByte[9];
                DC.mainTagWriteData[14] = DC.tagWriteDataByte[10];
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
            return 36;
        }

    }
}
