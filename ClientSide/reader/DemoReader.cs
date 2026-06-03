using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class DemoReader : InterReader
    {
        public static int firstTime = 0;
        public static int firstTimeserila = 0;
        public bool initRfidReader()
        {
            return true;
        }

        public int getNoOfTags()
        {
            return 1;
        }
        public bool tagDetection()
        {
            DC.serialNumber = new string[12];
          //  if (firstTimeserila == 0)
            {
                DC.readerOpString = "";
                DC.serialNumber[0] = "102E23";
              
                firstTimeserila = 1;
                DC.noOfTags = 1;
                return true;
            }
          //  else
          //      return false;

//           else if (firstTime == 1)
  //          {
    //            DC.serialNumber[0] = "102E22323";
            //    DC.ItemId = "test0002";
            
              //  DC.noOfTags = 1;
                //firstTime = 2;
               // return true;

           // }
            //    else if (firstTime == 2)
            //     {
            //      DC.serialNumber[0] = "102E223234";
            //      DC.ItemId = "00000014";

            //       DC.noOfTags = 1;
            //       firstTime = 3;
                 // return true;
           // return false;

        }

        public bool tagRead(int cntNoOfTags)
        {
            if (firstTime == 0)
            {
                DC.ItemId = "1";
                firstTime = 1;
            }
          /*  else if (firstTime == 1)
            {
                DC.ItemId = "15";
                firstTime = 2;
            }
            else if(firstTime == 2)
            {
                DC.ItemId = "3";
                firstTime = 3;
            }

            else if(firstTime == 3)
            {
                DC.ItemId = "4";
                firstTime = 4;
            }
            else if (firstTime == 4)
            {
                DC.ItemId = "5";
                firstTime = 5;
            }
            else if (firstTime == 5)
            {
                DC.ItemId = "6";
                firstTime = 6;
            }
            else if (firstTime == 6)
            {
                DC.ItemId = "7";
                firstTime = 7;
            }
            else if (firstTime == 7)
            {
                DC.ItemId = "8";
                firstTime = 8;
            }
            else if (firstTime == 8)
            {
                DC.ItemId = "9";
                firstTime = 9;
            }
            else if (firstTime == 9)
            {
                DC.ItemId = "10";
                firstTime = 10;
            }
            else if (firstTime == 10)
            {
                DC.ItemId = "11";
                firstTime = 11;
            }
            else if (firstTime == 11)
            {
                DC.ItemId = "12";
                firstTime = 0;
            }*/
            else
            {

            }
                return true;
        }

        public bool tagWrite()
        {
            return true;
        }

        public int writeAfi(int cntNoOfTags)
        {
            return 0;
        }

        public int writeAfi(string sno)
        {
            return 0;
        }

        public int writeDsfid(int cntNoOfTags)
        {
            return 0;
        }
        public int writeDsfid(string cntNoOfTags)
        {
            return 0;
        }

        public int writeAfiNalsar(int cntNoOfTags)
        {
            return 0;
        }

        public int writeAfiNalsar(string sno)
        {
            return 0;
        }
        public void closeRFIDReader()
        {
        }

        public int writeEas(int cntNoOfTags)
        {
            return 0;
        }
        public int writeEas(string cntNoOfTags)
        {
            return 0;
        }

        public int writeReas(int cntNoOfTags)
        {
            return 0;
        }

        public int writeReas(string cntNoOfTags)
        {
            return 0;
        }

        public int SetOutput(int relayNo, int onOff, int time)
        {
            return 0;
        }

        public string GetReaderDetails()
        {
            return "1432567";
        }

        public int writeAfiUOK(int cntNoOfTags)
        {
            throw new NotImplementedException();
        }
        public int writeAfiUOK(string sno)
        {
            throw new NotImplementedException();
        }
    }
}
