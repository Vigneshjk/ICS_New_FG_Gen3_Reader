using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    // Card write for access in SRM: "Patron"
    public class CaWrAccess : InterCardWrite
    {

        public byte getKeyType()
        {
            return 0x60;
        }
        public string cardReadUID(byte[] receiveBuffer)
        {
            return (HexOperations.ToString(receiveBuffer).Substring(Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalC1]), Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalCn])));
        }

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
    }
}
