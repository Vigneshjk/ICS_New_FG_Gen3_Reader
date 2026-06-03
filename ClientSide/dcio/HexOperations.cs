using System;
using System.Text;

namespace _2CQR
{
    //**************************************************************************
    //class for Hexidecimal to Byte and Byte to Hexidecimal conversion
    //**************************************************************************
    public class HexOperations
    {
        public static byte[] GetBytes(string hexString, out int discarded)
        {
            discarded = 0;
            string newString = "";
            char c;
            // remove all none A-F, 0-9, characters
            for (int i = 0; i < hexString.Length; i++)
            {
                c = hexString[i];
                if (IsHexDigit(c))
                    newString += c;
                else
                    discarded++;
            }
            // if odd number of characters, discard last character
            if (newString.Length % 2 != 0)
            {
                discarded++;
                newString = newString.Substring(0, newString.Length - 1);
            }

            int byteLength = newString.Length / 2;
            byte[] bytes = new byte[byteLength];
            string hex;
            int j = 0;
            for (int i = 0; i < bytes.Length; i++)
            {
                hex = new String(new Char[] { newString[j], newString[j + 1] });
                bytes[i] = HexToByte(hex);
                j = j + 2;
            }
            return bytes;
        }

        public static string ToString(byte[] bytes)
        {
            string hexString = "";
            for (int i = 0; i < bytes.Length; i++)
            {
                hexString += bytes[i].ToString("X2");
            }
            return hexString;
        }

        public static bool IsHexDigit(Char c)
        {
            int numChar;
            int numA = Convert.ToInt32('A');
            int num1 = Convert.ToInt32('0');
            c = Char.ToUpper(c);
            numChar = Convert.ToInt32(c);
            if (numChar >= numA && numChar < (numA + 6))
                return true;
            if (numChar >= num1 && numChar < (num1 + 10))
                return true;
            return false;
        }

        private static byte HexToByte(string hex)
        {
            if (hex.Length > 2 || hex.Length <= 0)
                throw new ArgumentException("hex must be 1 or 2 characters in length");
            byte newByte = byte.Parse(hex, System.Globalization.NumberStyles.HexNumber);
            return newByte;
        }

        // To convert Hex to ASCII
        public static string HexString2Ascii(string hexString)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i <= hexString.Length - 2; i += 2)
            {
                Int32 temp = Int32.Parse(hexString.Substring(i, 2), System.Globalization.NumberStyles.HexNumber);
                if (((temp > 47) && (temp < 58)) || ((temp > 64) && (temp < 91)) || ((temp > 96) && (temp < 123)))
                    sb.Append(Convert.ToString(Convert.ToChar(temp)));
            }
            return sb.ToString();
        }

        // To convert Hex to ASCII
        public static string HexString2AsciiWithSpace(string hexString)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i <= hexString.Length - 2; i += 2)
            {
                Int32 temp = Int32.Parse(hexString.Substring(i, 2), System.Globalization.NumberStyles.HexNumber);
                if (((temp > 47) && (temp < 58)) || ((temp > 64) && (temp < 91)) || (temp == 32) || ((temp > 96) && (temp < 123)))
                    sb.Append(Convert.ToString(Convert.ToChar(temp)));
            }
            return sb.ToString();
        }



        public static string HexString2AsciiChar(string hexString)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i <= hexString.Length - 2; i += 2)
            {
                Int32 temp = Int32.Parse(hexString.Substring(i, 2), System.Globalization.NumberStyles.HexNumber);
                if ((temp > 32) && (temp < 123))
                    sb.Append(Convert.ToString(Convert.ToChar(temp)));
            }
            return sb.ToString();
        }


    }
}
