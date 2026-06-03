using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public interface InterBioConnectivity 
    {
        bool initConnection();
        bool GetDataCount();
        bool GetDataBaseData();
        bool GetSpecData(int MatchIndex);
        bool AddDatabase(string id);
        bool closeConnection();
    }
}
