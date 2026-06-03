using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _2CQR
{
    public class Util
    {
        // String to Byte[]
        public static byte[] StringToByteArray(String hex)
        {
            try
            {
                int NumberChars = hex.Length;
                byte[] bytes = new byte[NumberChars / 2];
                for (int i = 0; i < NumberChars; i += 2)
                    bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
                return bytes;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EDcUt1001:" + e.ToString());
                return null;
            }
        }

        // Byte[] to string
        public static string ByteArrayToString(byte[] ba)
        {
            try
            {
                StringBuilder hex = new StringBuilder(ba.Length * 2);
                foreach (byte b in ba)
                    hex.AppendFormat("{0:x2}", b);
                int i = hex.Length;
                return hex.ToString();
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EDcUt1002:" + e.ToString());
                return null;
            }
        }

        // Asciito Hex
        public string ascii2hex(string asci)
        {
            char[] array = asci.ToCharArray();
            string final = "";
            foreach (var i in array)
            {
                string hex = String.Format("{0:X}", Convert.ToInt32(i));
                final += hex;
            }
            final = final.TrimEnd();
            return (final);
        }

        public static string ByteArrayToStringUID(byte[] data)
        {
            return BitConverter.ToString(data).Replace("-", "");
        }

        public static Image LoadImage(string base64)
        {
            //data:image/gif;base64,
            //this image is a single pixel (black)
            byte[] bytes = Convert.FromBase64String(base64);

            Image image;
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                image = Image.FromStream(ms);
            }

            return image;
        }
    }
}
