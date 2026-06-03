using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public interface InterCardWrite
    {

        string cardReadUID(byte[] receiveBuffer);

        string cardReadID(byte[] receiveBuffer, int receivebufferlen);
        bool cardReadL1();

        byte getKeyType();
    }
}
