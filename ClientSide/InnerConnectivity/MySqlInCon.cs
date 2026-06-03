using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class MySqlInCon
    {
        MySqlL1 sql = new MySqlL1();
        public bool initConnection()
        {
            return sql.initConnection();
        }
        public bool sqlFunction(string query, string func)
        {
            if (!(sql.MySqlFunction(query, func)))
            {
                closeConnection();
                initConnection();
                return false;
            }
            return true;
        }
        public bool closeConnection()
        {
            return sql.closeConnection();
        }
    }
}
