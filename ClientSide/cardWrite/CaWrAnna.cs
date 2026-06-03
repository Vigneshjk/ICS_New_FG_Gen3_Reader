using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    // Card write Anna University 
    public class CaWrAnna : InterCardWrite
    {

        public string cardReadUID(byte[] receiveBuffer)
        {
            return (HexOperations.ToString(receiveBuffer).Substring(Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalC1]), Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalCn])));
        }

        public string cardReadID(byte[] receiveBuffer, int receivebufferlen)
        {
            try
            {
                string tempid = HexOperations.ToString(receiveBuffer).Substring(0, ((int)(receivebufferlen - 2)) * 2);
                string op1s = "";
                int cnt = 0;
                char[] finder = new char[4];
                for (int count = 0; count < 8; count += 2)
                    finder[cnt++] = (char)(tempid[count]);
                int count1 = 0;
                cnt = 0;
                for (count1 = 0; count1 < 21; count1 += 2, cnt++)
                {
                    if (tempid[count1] != finder[cnt % 4])
                        break;
                }
                for (int count = 1; count < count1; count += 2)
                    op1s += tempid.Substring(count, 1);
                string op2s = tempid.Substring(25, 1) + tempid.Substring(27, 1) + tempid.Substring(29, 1) + tempid.Substring(31, 1);
                for (int count = 4; count < op1s.Length; count++)
                {
                    op2s += op2s[count % 4];
                }
                long op2 = long.Parse(op2s, System.Globalization.NumberStyles.HexNumber);
                long op1 = long.Parse(op1s, System.Globalization.NumberStyles.HexNumber);
                return (op2 ^ op1).ToString("X");
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECaWrAn1002" + e.ToString());
                return "";
            }
        }

        public byte getKeyType()
        {
            return 0x61;
        }

        public bool cardReadL1()
        {
            // 10 BLOCK FOR NEW CARDS. tO FIND FOR PREVIOUS OLD CARDS
            if (DC.cardTypeSel.ReadID(10))
                return true;
            return false;
        }


    }
}