using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class En3Lbsnaa : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            try
            {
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
                else if (DC.tagReadDataASCII[0] == 2 && DC.tagReadDataASCII[1] == 4 && DC.tagReadDataASCII[2] == 83 && DC.tagReadDataASCII[3] == 76)
                {
                    DC.mainTagReadDataASCII = ("XxXx" + (char)DC.tagReadDataASCII[24] + (char)DC.tagReadDataASCII[25] + (char)DC.tagReadDataASCII[26] + (char)DC.tagReadDataASCII[27] + (char)DC.tagReadDataASCII[20] + (char)DC.tagReadDataASCII[21] + (char)DC.tagReadDataASCII[22] + (char)DC.tagReadDataASCII[23] + (char)DC.tagReadDataASCII[16] + (char)DC.tagReadDataASCII[17] + (char)DC.tagReadDataASCII[18] + (char)DC.tagReadDataASCII[19]).ToString().ToCharArray();
                }
                else if (DC.tagReadDataASCII[0] == 1 && DC.tagReadDataASCII[1] == 4 && DC.tagReadDataASCII[2] == 83 && DC.tagReadDataASCII[3] == 76)
                {
                    if (DC.tagReadDataASCII[9] == 68 && DC.tagReadDataASCII[10] == 4)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[8] - 64) };
                        DC.mainTagReadDataASCII = ("DD" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 52 && DC.tagReadDataASCII[11] == 4)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 64), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("CD" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 37 && DC.tagReadDataASCII[11] == 4)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 96), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("BV" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 86 && DC.tagReadDataASCII[11] == 66)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9]), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("BV00" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] >= 48 && DC.tagReadDataASCII[11] == 36)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[10] - 48), (byte)DC.tagReadDataASCII[9], (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("BC" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 100 && DC.tagReadDataASCII[11] == 4)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 48), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("FC" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 68 && DC.tagReadDataASCII[11] == 67)
                    {
                        byte[] temp;
                        if (DC.tagReadDataASCII[8] == 0)
                            temp = new byte[] { (byte)(DC.tagReadDataASCII[9]) };
                        else
                            temp = new byte[] { (byte)(DC.tagReadDataASCII[9]), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("CD" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 69 && DC.tagReadDataASCII[11] == 5)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 64), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("TT" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[9] == 36 && DC.tagReadDataASCII[10] == 4)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[8] - 192) };
                        DC.mainTagReadDataASCII = ("BL00000" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[9] == 68 && DC.tagReadDataASCII[10] == 67)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[8]) };
                        DC.mainTagReadDataASCII = ("CD" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }

                    else if (DC.tagReadDataASCII[9] == 36 && DC.tagReadDataASCII[10] == 36 && DC.tagReadDataASCII[11] == 0)
                    {
                        byte[] temp = { (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[9] == 66 && DC.tagReadDataASCII[10] == 2 && DC.tagReadDataASCII[11] == 0)
                    {
                        DC.mainTagReadDataASCII = (DC.tagReadDataASCII[8] - 64).ToString().ToCharArray();
                    }
                    //is der
                    else if (DC.tagReadDataASCII[10] == 36 && DC.tagReadDataASCII[11] == 36)
                    {
                        byte[] temp = { (byte)DC.tagReadDataASCII[9], (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                    }
                    //// is der
                    else if (DC.tagReadDataASCII[10] == 66 && DC.tagReadDataASCII[11] == 2)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 64), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                    }
                    /// is der
                    else if (DC.tagReadDataASCII[10] >= 65 && DC.tagReadDataASCII[11] == 66)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[10] - 64), (byte)DC.tagReadDataASCII[9], (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 68 && DC.tagReadDataASCII[11] == 4)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 64), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("DD" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 69 && DC.tagReadDataASCII[11] == 5)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 64), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("TT" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else if (DC.tagReadDataASCII[10] == 68 && DC.tagReadDataASCII[11] == 67)
                    {
                        byte[] temp = { (byte)(DC.tagReadDataASCII[9]), (byte)DC.tagReadDataASCII[8] };
                        DC.mainTagReadDataASCII = ("CD" + Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
                    }
                    else
                        DC.mainTagReadDataASCII = "".ToCharArray();
                }
                else
                    DC.mainTagReadDataASCII = "".ToCharArray();
                DC.DataModelCnt = DC.mainTagReadDataASCII.Length;
                dml1.BlankIndicator(DC.mainTagReadDataASCII);
                DC.checkSumVerify = true;
                DC.indiviItemPiecePos = 1;
                DC.indivItemNoOfPieces = 1;
            }
            catch (Exception e)
            {
                DC.mainTagReadDataASCII = "".ToCharArray();
                dml1.BlankIndicator(DC.mainTagReadDataASCII);
                DC.ErrorLogFile(DC.ERRFILELOC, "EDaEn31001:" + e.ToString());
            }
        }

        public void DMWrite()
        {
            if (DC.BookBut == true)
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
            else
            {
                // Create a new array of size 36
                DC.mainTagWriteData = new byte[64];

                // Write the tag data
                DC.mainTagWriteData[0] = 2;
                DC.mainTagWriteData[1] = 4;
                DC.mainTagWriteData[2] = 83;
                DC.mainTagWriteData[3] = 76;
                DC.mainTagWriteData[4] = 0;
                DC.mainTagWriteData[5] = 0;
                DC.mainTagWriteData[6] = 0;
                DC.mainTagWriteData[7] = 0;
                DC.mainTagWriteData[8] = 0;
                DC.mainTagWriteData[9] = 0;
                DC.mainTagWriteData[10] = 0;
                DC.mainTagWriteData[11] = 0;
                DC.mainTagWriteData[12] = 0;
                DC.mainTagWriteData[13] = 0;
                DC.mainTagWriteData[14] = 0;
                DC.mainTagWriteData[15] = 0;
                DC.mainTagWriteData[16] = DC.tagWriteDataByte[12];
                DC.mainTagWriteData[17] = DC.tagWriteDataByte[13];
                DC.mainTagWriteData[18] = DC.tagWriteDataByte[14];
                DC.mainTagWriteData[19] = DC.tagWriteDataByte[15];
                DC.mainTagWriteData[20] = DC.tagWriteDataByte[8];
                DC.mainTagWriteData[21] = DC.tagWriteDataByte[9];
                DC.mainTagWriteData[22] = DC.tagWriteDataByte[10];
                DC.mainTagWriteData[23] = DC.tagWriteDataByte[11];
                DC.mainTagWriteData[24] = DC.tagWriteDataByte[4];
                DC.mainTagWriteData[25] = DC.tagWriteDataByte[5];
                DC.mainTagWriteData[26] = DC.tagWriteDataByte[6];
                DC.mainTagWriteData[27] = DC.tagWriteDataByte[7];
                DC.mainTagWriteData[28] = 0;
                DC.mainTagWriteData[29] = 0;
                DC.mainTagWriteData[30] = 0;
                DC.mainTagWriteData[31] = 0;
                DC.mainTagWriteData[32] = 0;
                DC.mainTagWriteData[33] = 0;
                DC.mainTagWriteData[34] = 0;
                DC.mainTagWriteData[35] = 0;
            }
        }

        public int getDataModelCnt()
        {
            return 36;
        }
    }
}
