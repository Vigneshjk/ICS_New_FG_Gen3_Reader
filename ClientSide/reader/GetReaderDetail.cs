using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OBID;

namespace _2CQR
{
    public partial class GetReaderDetail
    {
        FedmIscReader reader;
        // Variable declared for doing reader operations

        public void NewInstanceReader()
        {
            // Create new instance of FedmIscReader
            reader = new FedmIscReader();
        }
        public string GetReaderDetails()
        {
            int cnt = 0;
            string SInfo = null;
            NewInstanceReader();
            // Setting table size is mandatory. The table size depends on number of tags that can be read at a time(17496 Bytes)
            // Set as 128
            reader.SetTableSize(FedmIscReaderConst.ISO_TABLE, 128);
            for (cnt = 0; cnt < 5; cnt++)
            {
                try
                {
                    // Open connection to the USB Reader
                    reader.ConnectUSB(0);
                    reader.SetData(OBID.ReaderCommand._0x66.Req.MODE, (uint)1); // identical with [0x65]
                    //reader.SetData(ReaderCommand._0x66.Req.MODE, (uint)1); // LRU1000: AC-Controller
                    reader.SendProtocol(0x66);
                    reader.GetData(OBID.ReaderCommand._0x66.Rsp.READER_INFO, out SInfo);
                    reader.DisConnect();
                    SInfo = SInfo.Substring(0, 8);
                    break;
                }
                catch
                {

                }
            }
            return SInfo;
        }
    }
}
