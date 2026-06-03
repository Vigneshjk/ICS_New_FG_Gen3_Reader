using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2CQR
{
    public class SipHs : Sip, InterConnectivity
    {
        public override bool ServerConnection()
        {
            return true;
        }
        public override bool Start()
        {
            return base.connectRoutine();
        }

        public override void Stop()
        {
            base.ClosingComm();
        }
    }
}
