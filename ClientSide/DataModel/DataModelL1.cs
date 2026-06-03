using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class DataModelL1
    {
        // To indicate if Unprogrammed
        public void BlankIndicator(byte[] tempData)
        {
            int cnt = 0;
            DC.blankIndicator = 0;
            for (cnt = 0; cnt < DC.DataModelCnt; cnt++)
            {
                if (tempData[cnt] != '\0')
                {
                    DC.blankIndicator = 1;
                    break;
                }
            }
        }

        public void BlankIndicator(char[] tempData)
        {
            int cnt = 0;
            DC.blankIndicator = 0;
            for (cnt = 0; cnt < DC.DataModelCnt; cnt++)
            {
                if (tempData[cnt] != '\0')
                {
                    DC.blankIndicator = 1;
                    break;
                }
            }
        }


        public char[] GetCountryCode()
        {
            return (DC.dAHolder[(int)DC.dAName.CountryCodeN].ToCharArray());
        }

        // To get the Library code
        public byte[] GetLibraryCode()
        {
            // For counting
            int i;
            byte[] tempLibCode = new byte[11];
            // Iterate the loop for its specified length
            for (i = 0; ((i < DC.dAHolder[(int)DC.dAName.LibraryCodeN].Length) && (i < 11)); i++)
            {
                tempLibCode[i] = (byte)((char)DC.dAHolder[(int)DC.dAName.LibraryCodeN][i]);
            }
            return tempLibCode;
        }

    }
}
