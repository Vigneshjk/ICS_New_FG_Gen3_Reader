using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Printing;

namespace _2CQR
{
     public class OptionPrint : InterPrint
    {
         public void Print()
         {
         }
         public void PrintSub()
         {
             new PrintL1().PrintFunctionality();
           //  this.Close();
         }

        public void OutOfPaper()
        {
            if (!new OutOfPaper().SpotTroubleUsingProperties(new LocalPrintServer().DefaultPrintQueue))
                DC.OpenErrorForm();
        }
    }
}
