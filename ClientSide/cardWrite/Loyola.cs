using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Loyola : InterCardWrite
    {
        public string cardReadID(byte[] receiveBuffer, int receivebufferlen)
        {
            string tempid = HexOperations.ToString(receiveBuffer).Substring(0, ((int)(receivebufferlen - 2)) * 2);
            string cardNo = "";
            for (int i = Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalI1]); i < 32; i += 2)
            {
                cardNo += HexOperations.HexString2Ascii(tempid.Substring(i, 2));
            }
            // Replace Patron as null
            cardNo = cardNo.Replace("PATRON", "");
            cardNo = cardNo.Replace("patron", "");

            return cardNo;
        }

        public bool cardReadL1()
        {

            if (DC.cardTypeSel.ReadID(1))
                if (DC.cardTypeSel.ReadID(2))
                    return true;
            return false;
        }

        public string cardReadUID(byte[] receiveBuffer)
        {
            try
            {
                string temp = (HexOperations.ToString(receiveBuffer).Substring(Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalC1]), Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalCn])));
                string temp1 = temp.Substring(6, 2) + temp.Substring(4, 2) + temp.Substring(2, 2) + temp.Substring(0, 2);
                return (Int64.Parse(temp1, System.Globalization.NumberStyles.HexNumber).ToString());
            }
            catch(Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "CardREAD Prob" + e.ToString());
                return "";
            }
        }

        public bool cardWrite(string id)
        {
            return true;
        }

        public byte getKeyType()
        {
            return 0x60;

        }
    }
}
