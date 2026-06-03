using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Theresa : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        public void DMRead()
        {
            string temp = "";
            if (DC.tagReadData[0] == 33 && DC.tagReadData[1] == 3)
            {
                temp += DC.tagReadData[2].ToString("X2");
                temp += DC.tagReadData[3].ToString("X2");
                temp += DC.tagReadData[4].ToString("X2");
                temp = temp.Replace("F", "");
            }
            else if (DC.tagReadData[0] == 17 && DC.tagReadData[1] == 3)
            {
                temp += DC.tagReadData[2].ToString("X2");
                temp += DC.tagReadData[3].ToString("X2");
                temp += DC.tagReadData[4].ToString("X2");
                temp = int.Parse(temp, System.Globalization.NumberStyles.HexNumber).ToString();
            }
            else if (DC.tagReadData[0] == 17 && DC.tagReadData[1] == 2)
            {
                temp += DC.tagReadData[2].ToString("X2");
                temp += DC.tagReadData[3].ToString("X2");
                temp = int.Parse(temp, System.Globalization.NumberStyles.HexNumber).ToString();
            }
            DC.mainTagReadDataASCII = temp.ToCharArray();
            DC.DataModelCnt = DC.mainTagReadDataASCII.Length;
            dml1.BlankIndicator(DC.mainTagReadDataASCII);
            DC.indiviItemPiecePos = 1;
            DC.indivItemNoOfPieces = 1;
        }


        public void DMWrite()
        {
          
        }

        public int getDataModelCnt()
        {
            return 16;
        }
    }
}
