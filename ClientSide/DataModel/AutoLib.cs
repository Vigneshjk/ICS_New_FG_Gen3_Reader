using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
   public class AutoLib : InterDataModel
    {
       DataModelL1 dml1 = new DataModelL1();
       public void DMRead()
       {
           DC.mainTagReadDataASCII = new char[16];
           DC.DataModelCnt = 16;
           DC.mainTagReadDataASCII[0] = DC.tagReadDataASCII[4];
           DC.mainTagReadDataASCII[1] = DC.tagReadDataASCII[5];
           DC.mainTagReadDataASCII[2] = DC.tagReadDataASCII[6];
           DC.mainTagReadDataASCII[3] = DC.tagReadDataASCII[7];
           DC.mainTagReadDataASCII[4] = DC.tagReadDataASCII[8];
           DC.mainTagReadDataASCII[5] = DC.tagReadDataASCII[9];
           DC.mainTagReadDataASCII[6] = DC.tagReadDataASCII[10];
           DC.mainTagReadDataASCII[7] = DC.tagReadDataASCII[11];
           DC.mainTagReadDataASCII[8] = DC.tagReadDataASCII[12];
           DC.mainTagReadDataASCII[9] = DC.tagReadDataASCII[13];
           DC.mainTagReadDataASCII[10] = DC.tagReadDataASCII[14];
           DC.mainTagReadDataASCII[11] = DC.tagReadDataASCII[15];
           DC.mainTagReadDataASCII[12] = DC.tagReadDataASCII[16];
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
