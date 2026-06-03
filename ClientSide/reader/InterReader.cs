using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public interface InterReader
    {
        bool initRfidReader();

        bool tagDetection();

        bool tagRead(int cntNoOfTags);

        bool tagWrite();

        int writeAfi(int cntNoOfTags);

        int writeAfi(string sno);

        int writeDsfid(int cntNoOfTags);

        int writeDsfid(string sno);

        int writeEas(int cntNoOfTags);

        int writeEas(string sno);

        int writeReas(int cntNoOfTags);

        int writeReas(string sno);

        int writeAfiUOK(int cntNoOfTags);

        int writeAfiUOK(string sno);
        int writeAfiNalsar(int cntNoOfTags);

        int writeAfiNalsar(string sno);


        int getNoOfTags();

        int SetOutput(int relayNo, int onOff, int time);

        void closeRFIDReader();

        string GetReaderDetails();
    }
}
