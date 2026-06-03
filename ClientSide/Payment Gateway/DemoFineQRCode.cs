using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2CQR
{
    public class DemoFineQRCode : InterFineQRCode
    {
        public PayFineReqVar IsFineChecking(float fine)
        {
            PayFineReqVar payFineVar = new PayFineReqVar();
            return payFineVar;
        }

        public string requery(string paymentId)
        {
           return "ERROR";
        }


    }
}
