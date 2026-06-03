using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class ISO28560 : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        bool upperAlpha = false;
        bool upperAlphaNumber = false;
        bool all = false;
        private static int OIDStartingIndex = 0;
        private static string decode = null;
        private static char[] tempLibData = null;
        private static bool libUpperAlpha = true;
        private static bool libLowerAlpha = false;
        public void DMRead()
        {
            try
            {
                DC.checkSumVerify = true;
                int setNoOfParts = 0;
                Int16 tempInt = 0;
                byte[] tempTagReadData = new byte[DC.tagReadData[1]];
                int cnt1 = 0, i = 0;
                Array.Copy(DC.tagReadData, 2, tempTagReadData, 0, DC.tagReadData[1]);
                switch ((DC.tagReadData[0] >> 4) & 0x07)
                {
                    case 1:
                        {
                            char[] s = new char[50];
                            string tempString1 = string.Concat(tempTagReadData.Select(b => Convert.ToString(b, 16).PadLeft(2, '0')));
                            DC.mainTagReadDataASCII = Int64.Parse(tempString1, System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
                            break;
                        }
                    case 2:
                        {

                            char[] s = new char[50];
                            string tempString1 = string.Concat(tempTagReadData.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
                            DC.mainTagReadDataASCII = new char[tempString1.Length / 4];
                            for (i = 0; i < (tempString1.Length / 4); i++)
                            {
                                tempInt = Convert.ToInt16(tempString1.Substring(i * 4, 4), 2);
                                if ((tempInt >= 0) && (tempInt <= 9))
                                    DC.mainTagReadDataASCII[cnt1++] = Convert.ToChar(tempInt + 48);
                            }
                            break;
                        }
                    case 3:
                        {

                            string tempString1 = string.Concat(tempTagReadData.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
                            DC.mainTagReadDataASCII = new char[tempString1.Length / 5];
                            for (i = 0; i < (tempString1.Length / 5); i++)
                            {
                                tempInt = Convert.ToInt16(tempString1.Substring(i * 5, 5), 2);
                                if (tempInt > 0 && tempInt < 27)
                                    DC.mainTagReadDataASCII[cnt1++] = Convert.ToChar(tempInt + 64);
                            }

                            break;
                        }
                    case 4:
                        {
                            string tempString1 = string.Concat(tempTagReadData.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
                            DC.mainTagReadDataASCII = new char[tempString1.Length / 6];
                            for (i = 0; i < tempString1.Length / 6; i++)
                            {
                                tempInt = Convert.ToInt16(tempString1.Substring(i * 6, 6), 2);
                                if ((tempInt >= 32 && tempInt <= 63) || (tempInt >= 0 && tempInt <= 31))
                                {
                                    DC.mainTagReadDataASCII[cnt1++] = Convert.ToChar((tempInt >= 32) ? tempInt : tempInt + 64);
                                }
                            }
                            break;
                        }
                    case 5:
                        {
                            string tempString1 = string.Concat(tempTagReadData.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
                            DC.mainTagReadDataASCII = new char[tempString1.Length / 7];
                            for (i = 0; i < tempString1.Length / 7; i++)
                            {
                                tempInt = Convert.ToInt16(tempString1.Substring(i * 7, 7), 2);
                                if (tempInt >= 32 && tempInt <= 126)
                                {
                                    DC.mainTagReadDataASCII[cnt1++] = Convert.ToChar(tempInt);
                                }
                            }
                            break;
                        }
                    case 6:
                        {
                            DC.mainTagReadDataASCII = new char[tempTagReadData.Length];
                            for (i = 0; i < tempTagReadData.Length; i++)
                            {
                                DC.mainTagReadDataASCII[i] = Convert.ToChar(tempTagReadData[i]);
                            }
                            break;
                        }
                    default:
                        {
                            DC.checkSumVerify = false;
                            break;
                        }
                }
                DC.DataModelCnt = DC.mainTagReadDataASCII.Length;// + 1;
                if (((DC.tagReadData[tempTagReadData.Length + 4]) & 0x80) == 0x80)
                {
                    if (((DC.tagReadData[tempTagReadData.Length + 4]) & 0x40) == 0x40)
                    {
                        int relativeoidLength = DC.tagReadData[tempTagReadData.Length + 3];
                        int libraryCodeLength = DC.tagReadData[tempTagReadData.Length + 3 + relativeoidLength + 2];
                        int setofPartsLength = DC.tagReadData[tempTagReadData.Length + 3 + relativeoidLength + 2 + libraryCodeLength + 2];
                        if (setofPartsLength == 1)
                        {
                            setNoOfParts = DC.tagReadData[tempTagReadData.Length + 3 + relativeoidLength + 2 + libraryCodeLength + 2 + 1];
                            DC.indivItemNoOfPieces = setNoOfParts / 10;
                            DC.indiviItemPiecePos = setNoOfParts % 10;
                        }
                        else if (setofPartsLength == 2)
                        {

                            int temp1 = DC.tagReadData[tempTagReadData.Length + 4 + relativeoidLength + 2 + libraryCodeLength + 2 + 1];
                            int temp2 = DC.tagReadData[tempTagReadData.Length + 4 + relativeoidLength + 2 + libraryCodeLength + 2 + 2];

                        }
                    }
                    else
                    {
                        DC.indiviItemPiecePos = 1;
                        DC.indivItemNoOfPieces = 1;
                    }
                    dml1.BlankIndicator(DC.mainTagReadDataASCII);
                }
                else
                {
                    DC.blankIndicator = 0;
                }
            }
            catch (Exception ex)
            {
                DC.blankIndicator = 0;
                DC.ErrorLogFile(DC.ERRFILELOC, "Errcode 023: ISO Blank" + ex.ToString());
            }

        }

        public void DMWrite()
        {
            try
            {
                DC.mainTagWriteData = new byte[64];
                IntegerWriteCompaction();
            }
            catch
            {
                CheckOtherCompactionTypes();
                if (all)
                {
                    if (DC.tagWriteData.Length < 8)
                    {
                        OctetWriteCompaction();
                    }
                    else
                    {
                        USANSIIWriteCompaction();
                    }
                }
                else if (upperAlphaNumber)
                {
                    UpperAlphaNumberCompaction();
                }
                else if (upperAlpha)
                {
                    UpperAlphaWriteCompaction();
                }
                else
                {
                    // Do Nothing
                }
            }
            RelativeOIDIndexWriting();
            LibraryCodeWriting();
            SetOfPartsWriting();
        }

        public void SetOfPartsWriting()
        {
            if (DC.noOfPieces > 1)
            {
                DC.mainTagWriteData[OIDStartingIndex++] = 0x04;
                DC.mainTagWriteData[OIDStartingIndex++] = 0x01;
                DC.mainTagWriteData[OIDStartingIndex] = byte.Parse(DC.noOfPieces.ToString() + DC.indexNo.ToString());
            }
        }

        public void IntegerWriteCompaction()
        {
            string tempHex = Int64.Parse(DC.tagWriteDataString).ToString("X");
            if (DC.tagWriteDataString.StartsWith("0"))
            {
                string[] tempData = new string[16];
                int tempDataCnter = 0;
                if (DC.tagWriteDataString.Length % 2 != 0)
                {
                    DC.tagWriteDataString += "10";
                }
                for (int cnter = 0; cnter < DC.tagWriteDataString.Length;)
                {
                    tempData[tempDataCnter++] = DC.numericString[int.Parse(DC.tagWriteDataString.Substring(cnter++, 1))] + DC.numericString[int.Parse(DC.tagWriteDataString.Substring(cnter++, 1))];
                }
                byte[] Data = new byte[tempDataCnter];
                for (int cnter = 0; cnter < tempDataCnter; cnter++)
                {
                    Data[cnter] = Convert.ToByte(tempData[cnter], 2);
                }
                DC.mainTagWriteData[0] = 0x21;
                DC.mainTagWriteData[1] = (byte)Data.Length;
                Array.Copy(Data, 0, DC.mainTagWriteData, 2, Data.Length);
                DC.DataModelCnt = DC.tagWriteDataString.Length + 1;
                OIDStartingIndex = Data.Length;
            }
            else
            {
                if (tempHex.Length % 2 == 1)
                    tempHex = "0" + tempHex;
                byte[] Data;
                Data = Enumerable.Range(0, tempHex.Length)
                 .Where(x => x % 2 == 0)
                 .Select(x => Convert.ToByte(tempHex.Substring(x, 2), 16))
                 .ToArray();
                DC.mainTagWriteData[0] = 0x11;
                DC.mainTagWriteData[1] = (byte)Data.Length;
                Array.Copy(Data, 0, DC.mainTagWriteData, 2, Data.Length);
                DC.DataModelCnt = DC.tagWriteDataString.Length + 1;
                OIDStartingIndex = Data.Length;
            }

        }

        public void CheckOtherCompactionTypes()
        {
            upperAlpha = false;
            upperAlphaNumber = false;
            all = false;
            for (int i = 0; i < DC.tagWriteData.Length; i++)
            {
                if (char.IsUpper(DC.tagWriteData[i]))
                {
                    upperAlpha = true;
                }
                else if ((DC.tagWriteData[i] > 32) && (DC.tagWriteData[i] < 60))
                {
                    upperAlphaNumber = true;
                }
                else
                {
                    all = true;
                }
            }
        }

        public void OctetWriteCompaction()
        {
            DC.mainTagWriteData[0] = 0x61;
            DC.mainTagWriteData[1] = (byte)(DC.tagWriteData.Length);
            for (int i = 2; i < DC.tagWriteData.Length + 2; i++)
            {
                DC.mainTagWriteData[i] = DC.tagWriteDataByte[i - 2];
            }
            DC.DataModelCnt = DC.tagWriteData.Length + 1;
            OIDStartingIndex = DC.tagWriteData.Length;
        }

        public void USANSIIWriteCompaction()
        {
            string tempString = null;
            string[] tempData = new string[DC.tagWriteData.Length];
            int lengthCount = DC.tagWriteData.Length;
            for (int i = 0; i < lengthCount; i++)
            {
                if (DC.tagWriteDataByte[i] >= 32 && DC.tagWriteDataByte[i] <= 126)
                {
                    tempData[i] = Convert.ToString(DC.tagWriteDataByte[i], 2).PadLeft(7, '0');
                    tempString = tempString + tempData[i];
                }
                else
                {
                    lengthCount--;
                    i--;
                }

            }
            if (tempString.Length % 8 != 0)
            {
                tempString = tempString.PadRight(tempString.Length + 8 - (tempString.Length % 8), '1');
            }
            DC.mainTagWriteData[0] = 0x51;
            DC.mainTagWriteData[1] = (byte)(tempString.Length / 8);
            for (int i = 2; i < (tempString.Length / 8) + 2; i++)
            {
                DC.mainTagWriteData[i] = Convert.ToByte((tempString.Substring((i - 2) * 8, 8)), 2);
            }
            DC.DataModelCnt = DC.tagWriteDataString.Length + 1;
            OIDStartingIndex = tempString.Length / 8;

        }

        public void UpperAlphaNumberCompaction()
        {
            string tempString = null;
            string[] tempData = new string[DC.tagWriteData.Length];
            for (int i = 0; i < DC.tagWriteData.Length; i++)
            {
                if (DC.tagWriteDataByte[i] < 65)
                    tempData[i] = Convert.ToString(DC.tagWriteDataByte[i], 2).PadLeft(6, '0');
                else
                    tempData[i] = Convert.ToString(DC.tagWriteDataByte[i] - 64, 2).PadLeft(6, '0');
                tempString = tempString + tempData[i];

            }
            if (tempString.Length % 8 != 0)
            {
                tempString += "1";
                tempString = (tempString.Length % 8 != 0) ? tempString.PadRight(tempString.Length + (8 - (tempString.Length % 8)), '0') : tempString;
            }
            DC.mainTagWriteData[0] = 0x41;
            DC.mainTagWriteData[1] = (byte)(tempString.Length / 8);
            for (int i = 2; i < (tempString.Length / 8) + 2; i++)
            {
                DC.mainTagWriteData[i] = Convert.ToByte(tempString.Substring((i - 2) * 8, 8), 2);
            }
            DC.DataModelCnt = DC.tagWriteDataString.Length + 1;
            OIDStartingIndex = tempString.Length / 8;

        }

        public void UpperAlphaWriteCompaction()
        {
            string tempString = null;
            string[] tempData = new string[DC.tagWriteData.Length];
            for (int i = 0; i < DC.tagWriteData.Length; i++)
            {
                tempData[i] = Convert.ToString(DC.tagWriteDataByte[i] - 64, 2).PadLeft(5, '0');
                tempString = tempString + tempData[i];

            }
            if (tempString.Length % 8 != 0)
            {
                tempString = tempString.PadRight(tempString.Length + (8 - (tempString.Length % 8)), '0');
            }
            DC.mainTagWriteData[0] = 0x31;
            DC.mainTagWriteData[1] = (byte)(tempString.Length / 8);
            for (int i = 2; i < (tempString.Length / 8) + 2; i++)
            {
                DC.mainTagWriteData[i] = Convert.ToByte(tempString.Substring((i - 2) * 8, 8), 2);
            }
            DC.DataModelCnt = DC.tagWriteDataString.Length + 1;
            OIDStartingIndex = tempString.Length / 8;

        }

        public void RelativeOIDIndexWriting()
        {

            DC.mainTagWriteData[OIDStartingIndex + 2] = 0x02;
            DC.mainTagWriteData[OIDStartingIndex + 3] = 0x01;
            DC.mainTagWriteData[OIDStartingIndex + 4] = 0x80;
            if (DC.noOfPieces > 1)
            {
                DC.mainTagWriteData[OIDStartingIndex + 4] = (byte)(DC.mainTagWriteData[OIDStartingIndex + 4] | 0x40);
            }

            OIDStartingIndex = OIDStartingIndex + 5;
        }

        public void LibraryCodeWriting()
        {
            DC.mainTagWriteData[OIDStartingIndex] = 0x03;
            decode = null;
            libUpperAlpha = true;
            libLowerAlpha = false;
            tempLibData = DC.dAHolder[(int)DC.dAName.LibraryCodeN].ToCharArray();
            if (tempLibData.Length >= 1)
            {
                for (int i = 0; i < tempLibData.Length; i++)
                {
                    if (libUpperAlpha)
                    {
                        libUpperAlphaEncoding(i, tempLibData.Length);
                    }
                    else if (libLowerAlpha)
                    {
                        libLowerAlphaEncoding(i, tempLibData.Length);
                    }
                    else
                    {
                        libNumberEncoding(i, tempLibData.Length);
                    }
                }
                if (decode.Length % 8 > 0)
                {
                    decode = decode.PadRight(decode.Length + (8 - decode.Length % 8), '1');
                }
                DC.mainTagWriteData[OIDStartingIndex++] = 0x03;
                DC.mainTagWriteData[OIDStartingIndex++] = (byte)(decode.Length / 8);
                for (int i = 0; i < decode.Length; i = i + 8)
                {
                    DC.mainTagWriteData[OIDStartingIndex++] = Convert.ToByte(decode.Substring(i, 8), 2);
                }

            }
            else
            {
                //No ISIL
            }
        }

        public void libUpperAlphaEncoding(int i, int length)
        {
            if ((char.IsUpper(tempLibData[i])) || (tempLibData[i] == ':') || (tempLibData[i] == '-'))
            {
                if ((char.IsUpper(tempLibData[i])))
                    decode += Convert.ToString((tempLibData[i] - 64), 2).PadLeft(5, '0');
                else if ((tempLibData[i] == ':'))
                    decode += "11011";
                else
                    decode += "00000";
            }
            else if ((char.IsLower(tempLibData[i])) || (tempLibData[i] == '/') || (tempLibData[i] == '-'))
            {
                string temp1 = null;
                if ((i + 1) < length)
                {
                    if ((char.IsLower(tempLibData[i + 1])) || (tempLibData[i + 1] == '/') || (tempLibData[i + 1] == '-'))
                    {
                        temp1 = "11100";
                        libLowerAlpha = true;
                        libUpperAlpha = false;
                    }
                    else
                    {
                        temp1 = "11101";
                    }
                }
                else
                {
                    temp1 = "11101";
                }
                if (char.IsLower(tempLibData[i]))
                    decode += temp1 + Convert.ToString((tempLibData[i] - 96), 2).PadLeft(5, '0');
                else if ((tempLibData[i] == '/'))
                    decode += temp1 + "11011";
                else
                    decode += temp1 + "00000";
            }
            else if ((char.IsNumber(tempLibData[i])) || (tempLibData[i] == ':') || (tempLibData[i] == '-'))
            {
                string temp1 = null;
                if ((i + 1) < tempLibData.Length)
                {
                    if ((char.IsNumber(tempLibData[i + 1])) || (tempLibData[i + 1] == ':') || (tempLibData[i + 1] == '-'))
                    {
                        temp1 = "11110";
                        libUpperAlpha = false;
                    }
                    else
                    {
                        temp1 = "11111";
                    }
                }
                else
                {
                    temp1 = "11111";
                }
                if (char.IsNumber(tempLibData[i]))
                    decode += temp1 + Convert.ToString(tempLibData[i] - 48, 2).PadLeft(4, '0');
                else if (tempLibData[i] == ':')
                    decode += temp1 + "1011";
                else
                    decode += temp1 + "1010";

            }
            else
            {
                //Do Nothing
            }
        }

        public void libLowerAlphaEncoding(int i, int length)
        {
            if ((char.IsLower(tempLibData[i])) || (tempLibData[i] == '/') || (tempLibData[i] == '-'))
            {
                if (char.IsLower(tempLibData[i]))
                    decode += Convert.ToString((tempLibData[i] - 96), 2).PadLeft(5, '0');
                else if ((tempLibData[i] == ':'))
                    decode += "11011";
                else
                    decode += "00000";
            }
            else if ((char.IsUpper(tempLibData[i])) || (tempLibData[i] == ':') || (tempLibData[i] == '-'))
            {
                string temp1 = null;
                if ((i + 1) < length)
                {
                    if ((char.IsUpper(tempLibData[i + 1])) || (tempLibData[i + 1] == ':') || (tempLibData[i + 1] == '-'))
                    {
                        temp1 = "11100";
                        libLowerAlpha = false;
                        libUpperAlpha = true;
                    }
                    else
                    {
                        temp1 = "11101";
                    }
                }
                else
                {
                    temp1 = "11101";
                }
                if (char.IsUpper(tempLibData[i]))
                    decode += temp1 + Convert.ToString((tempLibData[i] - 64), 2).PadLeft(5, '0');
                else if ((tempLibData[i] == ':'))
                    decode += temp1 + "11011";
                else
                    decode += temp1 + "00000";
            }
            else if ((char.IsNumber(tempLibData[i])) || (tempLibData[i] == ':') || (tempLibData[i] == '-'))
            {
                string temp1 = null;
                if ((i + 1) < tempLibData.Length)
                {
                    if ((char.IsNumber(tempLibData[i + 1])) || (tempLibData[i + 1] == ':') || (tempLibData[i + 1] == '-'))
                    {
                        temp1 = "11110";
                        libLowerAlpha = false;
                    }
                    else
                    {
                        temp1 = "11111";
                    }
                }
                else
                {
                    temp1 = "11111";
                }
                if (char.IsNumber(tempLibData[i]))
                    decode += temp1 + Convert.ToString(tempLibData[i] - 48, 2).PadLeft(4, '0');
                else if (tempLibData[i] == ':')
                    decode += temp1 + "1011";
                else
                    decode += temp1 + "1010";

            }
            else
            {
                //Do Nothing
            }
        }

        public void libNumberEncoding(int i, int length)
        {
            if ((char.IsNumber(tempLibData[i])) || (tempLibData[i] == ':') || (tempLibData[i] == '-'))
            {
                if (char.IsNumber(tempLibData[i]))
                    decode += Convert.ToString(tempLibData[i] - 48, 2).PadLeft(4, '0');
                else if ((tempLibData[i] == ':'))
                    decode += "1011";
                else
                    decode += "1010";
            }
            else if ((char.IsUpper(tempLibData[i])) || (tempLibData[i] == ':') || (tempLibData[i] == '-'))
            {
                string temp1 = null;
                if ((i + 1) < length)
                {
                    if ((char.IsUpper(tempLibData[i + 1])) || (tempLibData[i + 1] == ':') || (tempLibData[i + 1] == '-'))
                    {
                        temp1 = "1100";
                        libUpperAlpha = true;
                    }
                    else
                    {
                        temp1 = "1101";
                    }
                }
                else
                {
                    temp1 = "1101";
                }
                if (char.IsUpper(tempLibData[i]))
                    decode += temp1 + Convert.ToString((tempLibData[i] - 64), 2).PadLeft(5, '0');
                else if ((tempLibData[i] == ':'))
                    decode += temp1 + "11011";
                else
                    decode += temp1 + "00000";
            }
            else if ((char.IsLower(tempLibData[i])) || (tempLibData[i] == '/') || (tempLibData[i] == '-'))
            {
                string temp1 = null;
                if ((i + 1) < length)
                {
                    if ((char.IsLower(tempLibData[i + 1])) || (tempLibData[i + 1] == '/') || (tempLibData[i + 1] == '-'))
                    {
                        temp1 = "1110";
                        libLowerAlpha = true;
                        libUpperAlpha = false;
                    }
                    else
                    {
                        temp1 = "1111";
                    }
                }
                else
                {
                    temp1 = "1111";
                }
                if (char.IsLower(tempLibData[i]))
                    decode += temp1 + Convert.ToString((tempLibData[i] - 96), 2).PadLeft(5, '0');
                else if ((tempLibData[i] == '/'))
                    decode += temp1 + "11011";
                else
                    decode += temp1 + "00000";
            }
        }
        // Dont know , simply
        public int getDataModelCnt()
        {
            return 20;
        }
    }
}
