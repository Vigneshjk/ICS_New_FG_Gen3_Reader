using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
   public class En2ALU : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();

        public void DMWrite()
        {
            // Create a new array of size 36
            DC.mainTagWriteData = new byte[64];
            try
            {
                int j = 0;
                if (DC.tagWriteData.Length > 2 && Char.IsLetter(DC.tagWriteData[0]) && Char.IsLetter(DC.tagWriteData[1]))
                {
                    for (int i = 0; i < 10; i++)
                        DC.mainTagWriteData[i] = 0;
                    DC.mainTagWriteData[9] = 0;
                    for (int i = DC.tagWriteData.Length - 1; i >= 0 && i < 10; i--)
                    {
                        DC.mainTagWriteData[j++] = DC.tagWriteDataByte[i];
                    }
                }
                else if (Char.IsLetter(DC.tagWriteData[0]))
                {
                    for (int i = 0; i < 10; i++)
                        DC.mainTagWriteData[i] = 0;
                    DC.mainTagWriteData[9] = 0;
                    for (int i = DC.tagWriteData.Length - 1; i >= 0 && i < 10; i--)
                    {
                        DC.mainTagWriteData[j++] = DC.tagWriteDataByte[i];
                    }
                }
                else
                {
                    for (int i = 0; i < 8; i++)
                        DC.mainTagWriteData[i] = 0;
                    DC.mainTagWriteData[7] = 0;
                    for (int i = DC.tagWriteData.Length - 4; (i < 3) && (i >= 0); i--)
                    {
                        if ((DC.tagWriteDataByte[i] > 47) && (DC.tagWriteDataByte[i] < 58))
                            DC.mainTagWriteData[j++] = DC.tagWriteDataByte[i];
                    }
                    j = 4;
                    for (int i = DC.tagWriteData.Length - 1; i > DC.tagWriteData.Length - 4; i--)
                    {
                        if ((DC.tagWriteDataByte[i] > 47) && (DC.tagWriteDataByte[i] < 58))
                            DC.mainTagWriteData[j++] = DC.tagWriteDataByte[i];
                    }
                }
            }
            catch
            {
            }

        }

        public void DMRead()
        {
            try
            {
                int j = 0;
                DC.mainTagReadDataASCII = new char[10];
                DC.DataModelCnt = 10;
                bool sts = false;
                for (int i = 0; i < DC.tagReadDataASCII.Length - 1; i++)
                {
                    if (Char.IsLetter(DC.tagReadDataASCII[i]) && Char.IsLetter(DC.tagReadDataASCII[i + 1]))
                    {
                        for (int k = i + 1; k >= 0; k--)
                        {
                            DC.mainTagReadDataASCII[j++] = DC.tagReadDataASCII[k];
                        }
                        sts = true;
                        break;
                    }
                    else if (Char.IsLetter(DC.tagReadDataASCII[i]))
                    {
                        for (int k = i; k >= 0; k--)
                        {
                            DC.mainTagReadDataASCII[j++] = DC.tagReadDataASCII[k];
                        }
                        sts = true;
                        break;
                    }
                }
                if (sts == false)
                {
                    string temp = "";
                    DC.mainTagReadDataASCII = new char[8];
                    DC.DataModelCnt = 8;
                    for (int i = 3; i >= 0; i--)
                    {
                        if ((DC.tagReadData[i] > 47) && (DC.tagReadData[i] < 58))
                            temp += DC.tagReadDataASCII[i];
                    }
                    for (int i = 7; i >= 4; i--)
                    {
                        if ((DC.tagReadData[i] > 47) && (DC.tagReadData[i] < 58))
                            temp += DC.tagReadDataASCII[i];
                    }
                    DC.mainTagReadDataASCII = temp.ToCharArray();
                }
                dml1.BlankIndicator(DC.mainTagReadDataASCII);
                DC.indiviItemPiecePos = 1;
                DC.indivItemNoOfPieces = 1;
            }
            catch
            {
                DC.blankIndicator = 0;
                DC.indiviItemPiecePos = 1;
                DC.indivItemNoOfPieces = 1;
            }
        }

        public int getDataModelCnt()
        {
            return DC.DataModelCnt;
        }
    }
}
