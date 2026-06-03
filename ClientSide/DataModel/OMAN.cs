//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.RegularExpressions;

//namespace _2CQR
//{
//    public class OMAN : InterDataModel
//    {
//        DataModelL1 dml1 = new DataModelL1();
//        private int remainder;
//        public void DMRead()
//        {
//            DC.mainTagReadDataASCII = new char[8];
//            DC.DataModelCnt = 8;
//            try
//            {
//                //number logic
//                if (DC.tagReadDataASCII[0] == 17)
//                {
//                    byte[] temp = { (byte)(DC.tagReadDataASCII[2]), (byte)DC.tagReadDataASCII[3], (byte)DC.tagReadDataASCII[4], (byte)DC.tagReadDataASCII[5] };
//                    DC.mainTagReadDataASCII = (Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString()).ToCharArray();
//                }
//                else if (DC.tagReadDataASCII[0] == 65)
//                {
//                    //Alphalogic();
//                    string Tagno = "";
//                    switch (DC.tagReadDataASCII[2])
//                    {
//                        case (char)77:
//                            Tagno = (int)DC.tagReadDataASCII[3] >= 44 ? "SR" : "SP";
//                            break;
//                        case (char)8:                         
//                            Tagno = "BK";
//                            break;
//                        case (char)11:
//                            Tagno = "B";
//                            break;
//                        case (char)40:
//                            Tagno = "JE";
//                            break;
//                        default:
//                            Tagno = "Unknown";
//                            break;
//                    }
//                    //Alpha2 digit and number 4 digit or 5 digit
//                    if (DC.tagReadDataASCII[1] == 5 || DC.tagReadDataASCII[1] == 6 || DC.tagReadDataASCII[1] == 3)
//                    {
//                        int MainNo = 0;
//                        if (DC.tagReadDataASCII[1] == 5 || DC.tagReadDataASCII[1] == 6)
//                        {
//                             MainNo = Tagno.Contains("SR") ? 11312 : (Tagno.Contains("BK") ? 48176 : 0);
//                        }
//                        else
//                        {
//                             MainNo = Tagno.Contains("SP") ? 3120 : (Tagno.Contains("JE") ? 23600 : 0);

//                        }
//                        // common function for reading both logic
//                        Tagno = ProcessTagData(Tagno, MainNo);
//                        DC.mainTagReadDataASCII = Tagno.ToCharArray();
//                    }                  
//                    //4 digit one alpha -> 1st digit alpha and 4 digit number
//                    else if (DC.tagReadDataASCII[1] == 4)
//                    {
//                        byte[] temp = { (byte)DC.tagReadDataASCII[3], (byte)DC.tagReadDataASCII[4] };
//                        // convert to hex 3rd and 4th
//                        string hexString = Util.ByteArrayToString(temp);
//                       // Convert to decimal
//                        int value1 = int.Parse(hexString, System.Globalization.NumberStyles.HexNumber);
//                       //first digit
//                        int firstDigit = value1 / 4096;
//                        int remainder = value1 % 4096;
//                        int value2 = remainder - 3120;
//                       //second digit
//                        int secondDigit = value2 / 64;
//                        //third digit
//                        int thirdDigit = value2 % 64;
//                        int data = DC.tagReadDataASCII[5];
//                        //4th digit
//                        int fourthDigit = (data - 194) / 4;
//                        Tagno += firstDigit.ToString() + secondDigit.ToString() + thirdDigit.ToString() + fourthDigit.ToString();
//                        DC.mainTagReadDataASCII = Tagno.ToCharArray();
//                    }
//                    else
//                    {
//                        DC.blankIndicator = 0;
//                        DC.indiviItemPiecePos = 1;
//                        DC.indivItemNoOfPieces = 1;                     
//                    }
//                }
//                else
//                {
//                    DC.mainTagReadDataASCII = "".ToCharArray();
//                    DC.DataModelCnt = DC.mainTagReadDataASCII.Length;
//                    DC.checkSumVerify = true;
//                    dml1.BlankIndicator(DC.mainTagReadDataASCII);
//                    DC.indiviItemPiecePos = 1;
//                    DC.indivItemNoOfPieces = 1;
//                }
//            }
//            catch(Exception ex)
//            {
//                DC.blankIndicator = 0;
//                DC.indiviItemPiecePos = 1;
//                DC.indivItemNoOfPieces = 1;
//                DC.ErrorLogFile(DC.ERRFILELOC, "EDaOman1001:" + ex.ToString());
//            }
//        }

//        private string ProcessTagData(string Tagno, int mainNo)
//        {          
//            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17, 19 };
//            byte[] temp = { (byte)DC.tagReadDataASCII[3], (byte)DC.tagReadDataASCII[4] };
//            //convert to hex 3rd and 4th
//            string hexString = Util.ByteArrayToString(temp);
//            //convert to decimal
//            int value1 = int.Parse(hexString, System.Globalization.NumberStyles.HexNumber);
//            //main no respective to alpha value
//            int value2 = value1 - mainNo;
//            //first digit is quotient 
//            int firstDigit = value2 / 64;
//            // second digit is remainder
//            int secondDigit = value2 % 64;
//            int fifthByteValue = DC.tagReadDataASCII[5];
//            //third digit
//            int thirdDigit = (fifthByteValue - 195) / 4;
//            int sixthByteValue = DC.tagReadDataASCII[6];
//            int quotient = sixthByteValue / 8;
//            remainder = sixthByteValue % 8;
//            //fourth digit
//            int fourthDigitIndex = Array.IndexOf(arr, quotient);
//            // if it is 4 digit
//            if (DC.tagReadDataASCII[1] == 5)
//            {
//                Tagno += firstDigit.ToString() + secondDigit.ToString() + thirdDigit.ToString() + fourthDigitIndex.ToString();
//            }
//            //if it is 5 digit logic
//            else if (DC.tagReadDataASCII[1] == 6)
//            {
//                byte[] temp1 = { (byte)remainder, (byte)DC.tagReadDataASCII[7] };
//                hexString = Util.ByteArrayToString(temp1);
//                int decimalValue = int.Parse(hexString, System.Globalization.NumberStyles.HexNumber);
//                int fifthDigit = (decimalValue - 1056) / 64;
//                //fifth digit
//                Tagno += firstDigit.ToString() + secondDigit.ToString() + thirdDigit.ToString() + fourthDigitIndex.ToString() + fifthDigit.ToString();
//            }
//            if (DC.tagReadDataASCII[1] == 3)
//            {
//                Tagno += firstDigit.ToString() + secondDigit.ToString();              
//            }
//            return Tagno;
//        }

//        public void DMWrite()
//        {
//            // Create a new array of size 36
//            DC.mainTagWriteData = new byte[16];
//            DC.DataModelCnt = 16;
//            try
//            {
//                DC.tagWriteDataString = DC.tagWriteDataString.ToUpper();
//                //check if it is number logic
//                if (DC.tagWriteDataString.All(char.IsDigit))
//                {

//                    string tempHex = Int64.Parse(DC.tagWriteDataString).ToString("X");
//                    DC.mainTagWriteData[0] = 17;
//                    DC.mainTagWriteData[1] = 4;
                    
//                    // Pad the hex string to ensure it is even length
//                    tempHex = tempHex.PadLeft(8, '0');

//                    DC.mainTagWriteData[2] = Convert.ToByte(tempHex.Substring(0, 2), 16);
//                    DC.mainTagWriteData[3] = Convert.ToByte(tempHex.Substring(2, 2), 16);
//                    DC.mainTagWriteData[4] = Convert.ToByte(tempHex.Substring(4, 2), 16);
//                    DC.mainTagWriteData[5] = Convert.ToByte(tempHex.Substring(6, 2), 16);

//                }
//                // alpha logic

//                //2 digit alpha and 4 digit number logic
//                else if (!string.IsNullOrEmpty(DC.tagWriteDataString) && Regex.IsMatch(DC.tagWriteDataString, @"^[A-Z]{2}\d{4}$"))
//                {
                    
//                       SetCommonValues(DC.mainTagWriteData, DC.tagWriteDataString,5);
                    
//                }
//                //2 digit alpha and 5 digit number logic
//                else if (!string.IsNullOrEmpty(DC.tagWriteDataString) && Regex.IsMatch(DC.tagWriteDataString, @"^[A-Z]{2}\d{5}$"))
//                {
//                   SetCommonValues(DC.mainTagWriteData, DC.tagWriteDataString,6);
//                }
//                // //1 digit alpha and 4 digit number logic
//                else if (!string.IsNullOrEmpty(DC.tagWriteDataString) && Regex.IsMatch(DC.tagWriteDataString, @"^[A-Z]{1}\d{4}$"))
//                {
//                    if (DC.tagWriteDataString.StartsWith("B"))
//                    {
//                        int firstDigit = int.Parse(DC.tagWriteDataString.Substring(1, 1));
//                        int secondDigit = int.Parse(DC.tagWriteDataString.Substring(2, 1));
//                        int thirdDigit = int.Parse(DC.tagWriteDataString.Substring(3, 1));
//                        int fourthDigit = int.Parse(DC.tagWriteDataString.Substring(4, 1));
//                        DC.mainTagWriteData[0] = 65;
//                        DC.mainTagWriteData[1] = 4;
//                        DC.mainTagWriteData[2] = 11;


//                        int value1 = (firstDigit * 4096) + (secondDigit * 64) + thirdDigit + 3120;

//                        string hexString = value1.ToString("X4");

//                        DC.mainTagWriteData[3] = Convert.ToByte(hexString.Substring(0, 2), 16);
//                        DC.mainTagWriteData[4] = Convert.ToByte(hexString.Substring(2, 2), 16);
//                        DC.mainTagWriteData[5] = (byte)(fourthDigit * 4 + 194);
//                    }
//                }
//                //2 digit alpha and 2 digit number logic
//                else if (!string.IsNullOrEmpty(DC.tagWriteDataString) && Regex.IsMatch(DC.tagWriteDataString, @"^[A-Z]{2}\d{2}$"))
//                {
//                    if (DC.tagWriteDataString.StartsWith("JE") || DC.tagWriteDataString.StartsWith("SP"))
//                    {
//                        int MainNo = DC.tagWriteDataString.StartsWith("SP") ? 3120 : (DC.tagWriteDataString.StartsWith("JE") ? 23600 : 0);

//                        int firstDigit = int.Parse(DC.tagWriteDataString.Substring(2, 1));
//                        int secondDigit = int.Parse(DC.tagWriteDataString.Substring(3, 1));

//                        DC.mainTagWriteData[0] = 65;
//                        DC.mainTagWriteData[1] = 3;
//                        if (DC.tagWriteDataString.StartsWith("SP"))
//                        {
//                            DC.mainTagWriteData[2] = 77;
//                        }
//                        else
//                        {
//                            DC.mainTagWriteData[2] = 40;
//                        }

//                        int calculatedValue = (64 * firstDigit + secondDigit) + MainNo;

//                        if (DC.tagWriteDataString.StartsWith("SP"))
//                        {
//                            string hexString = calculatedValue.ToString("X2").PadLeft(2, '0');

//                            DC.mainTagWriteData[3] = Convert.ToByte(hexString.Substring(0, 1), 16);
//                            DC.mainTagWriteData[4] = Convert.ToByte(hexString.Substring(1, 2), 16);

//                        }
//                        else
//                        {
//                            string hexString = calculatedValue.ToString("X4");
//                            DC.mainTagWriteData[3] = Convert.ToByte(hexString.Substring(0, 2), 16);
//                            DC.mainTagWriteData[4] = Convert.ToByte(hexString.Substring(2, 2), 16);
//                        }
//                    }
//                }
//                else 
//                {
//                    return;
//                }
//            }
//            catch(Exception ex)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "EDaOmanW1001:" + ex.ToString());
//            }
//        }

//        private void SetCommonValues(byte[] mainTagWriteData, string tagWriteDataString,  int SecondValue)
//        {
//            try
//            {
//                int MainNo = DC.tagWriteDataString.StartsWith("SR") ? 11312 : (DC.tagWriteDataString.StartsWith("BK") ? 48176 : 0);
//                DC.mainTagWriteData[0] = 65;
//                mainTagWriteData[1] = Convert.ToByte(SecondValue);
//                DC.mainTagWriteData[2] = DC.tagWriteDataString.StartsWith("SR") ? (byte)77 : (byte)8;

//                int firstDigit = int.Parse(tagWriteDataString.Substring(2, 1));
//                int secondDigit = int.Parse(tagWriteDataString.Substring(3, 1));
//                int thirdDigit = int.Parse(tagWriteDataString.Substring(4, 1));
//                int fourthDigit = int.Parse(tagWriteDataString.Substring(5, 1));


//                int calculatedValue = (64 * firstDigit + secondDigit) + MainNo;

//                string hexString = calculatedValue.ToString("X2").PadLeft(4, '0');

//                mainTagWriteData[3] = Convert.ToByte(hexString.Substring(0, 2), 16);
//                mainTagWriteData[4] = Convert.ToByte(hexString.Substring(2, 2), 16);
//                mainTagWriteData[5] = (byte)(thirdDigit * 4 + 195);
//                int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17, 19 };
//                if (tagWriteDataString.Length == 6)
//                {
//                    if (fourthDigit >= 0 && fourthDigit < arr.Length)
//                    {
//                        mainTagWriteData[6] = (byte)(arr[fourthDigit] * 8);
//                    }
//                }

//                else if (tagWriteDataString.Length == 7)
//                {
//                    int fifthDigit = int.Parse(tagWriteDataString.Substring(6, 1));
//                    int valueFour = arr[fourthDigit] * 8;

//                    int calculatedValue1 = (64 * fifthDigit) + 1056;

//                    string hexString1 = calculatedValue1.ToString("X4");
//                    string secondHex = hexString1.Substring(2, 2);
//                    string firstHex = hexString1.Substring(0, 2);
//                    int decimalValue = Convert.ToInt32(secondHex, 16);
//                    int decimalValue1 = Convert.ToInt32(firstHex, 16);
//                    mainTagWriteData[6] = (byte)(valueFour + decimalValue1);// + 6);
//                    mainTagWriteData[7] = (byte)decimalValue;
//                }
//            }
//            catch(Exception ex)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "EDaOmanSetComValues:" + ex.ToString());
//            }
//        }

//        public int getDataModelCnt()
//        {
//            return 16;
//        }
//    }
//}

