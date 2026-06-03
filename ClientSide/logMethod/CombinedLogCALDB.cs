using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace _2CQR
{
    public class CombinedLogCALD :  DBLog, InterLogMethod
    {
        WebLog logweb = new WebLog();

        public override void logdata(string data)
        {
            base.logdata(data);
            logweb.logdata(data);
        }

        public override void onlinests(bool value)
        {
            base.onlinests(value);
            logweb.onlinests(value);
        }

    }
}

    
