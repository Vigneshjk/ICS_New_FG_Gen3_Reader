using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2CQR
{
    public class EN1Jamia : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            DC.mainTagReadDataASCII = new char[20];
            DC.DataModelCnt = 20;

            try
            {
                byte b4 = DC.tagReadData[4], b8 = DC.tagReadData[8], b9 = DC.tagReadData[9], b10 = DC.tagReadData[10], b11 = DC.tagReadData[11];
                byte[] tagData = null;
                string alpha = "";

                if ((byte)DC.tagReadDataASCII[0] == 35 && (byte)DC.tagReadDataASCII[1] == 35 &&
                    (byte)DC.tagReadDataASCII[2] == 35 && (byte)DC.tagReadDataASCII[3] == 35)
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
                    DC.DataModelCnt = DC.mainTagReadDataASCII.Length;
                }
                else
                {
                    if (b4 == 0)
                    {
                        if (b11 == 0)
                        {
                            if (b9 == 69 && b10 == 2)
                            {
                                tagData = new[] { b8 };
                                alpha = "P";
                            }
                            else if (b10 == 69)
                            {
                                tagData = new[] { b8 };
                                alpha = "U";
                            }
                            else if (b9 == 68 && b10 == 2)
                            {
                                tagData = new[] { b8 };
                                alpha = "A";
                            }
                            else
                            {
                                tagData = new[] { b8 };
                                if (b10 >= 65 && b10 <= 90) alpha += (char)b10;
                                if (b9 >= 65 && b9 <= 90) alpha += (char)b9;
                            }
                        }
                        else if (b10 == 84 && b11 == 5)
                        {
                            tagData = new[] { (byte)(b9 & 0x0F), b8 };
                            alpha = "UH";
                        }
                        else if (b10 == 20 && b11 == 4)
                        {
                            tagData = new[] { (byte)(b9 & 0x0F), b8 };
                            alpha = "AH0";
                        }
                        else if (b10 == 69 && b11 == 2)
                        {
                            tagData = new[] { (byte)(b9 & 0x0F), b8 };
                            int prefix = (b9 & 0xF0) >> 4;
                            switch (prefix)
                            {
                                case 0:
                                    alpha = "P";
                                    break;
                                case 5:
                                    alpha = "U";
                                    break;
                                default:
                                    alpha = "";
                                    break;
                            }
                        }
                        else if (b10 == 68 && b11 == 2)
                        {
                            tagData = new[] { (byte)(b9 & 0x0F), b8 };
                            alpha = "A";
                        }
                        else if (b11 == 36)
                        {
                            tagData = new[] { b9, b8 };
                            alpha = ((char)b10).ToString();
                        }
                        else if (b11 == 2)
                        {
                            tagData = new[] { b8 };
                            if (b10 >= 65 && b10 <= 90) alpha += (char)b10;
                            if (b9 >= 65 && b9 <= 90) alpha += (char)b9;
                        }
                        else
                        {
                            tagData = new[] { b9, b8 };
                            if (b11 >= 65 && b11 <= 90) alpha += (char)b11;
                            if (b10 >= 65 && b10 <= 90) alpha += (char)b10;
                        }
                    }
                    else if (b4 == 2)
                    {
                        tagData = new byte[] { (byte)(b10 & 0x0F), b9, b8 };
                        if (b11 == 68)
                        {
                            alpha = ((char)(64 + ((b10 & 0xF0) >> 4))).ToString();
                        }
                        else if (b11 == 69)
                        {
                            int prefix = (b10 & 0xF0) >> 4;
                            switch (prefix)
                            {
                                case 0:
                                    alpha = "P";
                                    break;
                                case 5:
                                    alpha = "U";
                                    break;
                                default:
                                    alpha = "";
                                    break;
                            }
                        }
                    }

                    if (tagData != null)
                    {
                        string hex = BitConverter.ToString(tagData).Replace("-", "").ToLower();
                        string numeric = alpha + long.Parse(hex, System.Globalization.NumberStyles.HexNumber).ToString();
                        DC.mainTagReadDataASCII = numeric.ToCharArray();
                    }
                }

                // Common final block
                dml1.BlankIndicator(DC.mainTagReadDataASCII);
                DC.checkSumVerify = true;
                DC.indiviItemPiecePos = 1;
                DC.indivItemNoOfPieces = 1;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "JD:" + e.ToString());
                DC.checkSumVerify = false;
            }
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
