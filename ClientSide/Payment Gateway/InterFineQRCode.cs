using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public interface InterFineQRCode
    {
        PayFineReqVar IsFineChecking(float fine);
        string requery(String paymentId);
    }
}
