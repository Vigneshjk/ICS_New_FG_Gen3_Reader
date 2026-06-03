using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public interface InterCardType
    {
        bool ConnectToCard(IntPtr hContext, string readerName);

        void init(HiDWinscard.SCARD_IO_REQUEST sio, HiDWinscard.SCARD_IO_REQUEST rio);

        bool ReadID(byte blockNo);

        void variableDeclaration();
        

    }
}
