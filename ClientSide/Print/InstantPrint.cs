using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Printing;

namespace _2CQR
{
   public  class InstantPrint:InterPrint
    {
       public void Print()
       {
           // Do print functionality and close all the forms
           new PrintL1().PrintFunctionality();
          // this.Close();
       }

       public void PrintSub()
       {
       }

        public void OutOfPaper()
        {
            if (!new OutOfPaper().SpotTroubleUsingProperties(new LocalPrintServer().DefaultPrintQueue))
                DC.OpenErrorForm();
        }
    }
}
