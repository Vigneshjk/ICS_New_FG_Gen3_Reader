using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class KeyBoardReader : InterReader
    {
        // Initialize RFID Interface
        public bool initRfidReader()
        {
            return true;
        }

        public int getNoOfTags()
        {
            try
            {
                string[] temp = DC.textboxvalue.Split(';');
                DC.noOfTags = temp.Length - 1;
                return (DC.noOfTags < 0 ? 0 : DC.noOfTags);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EreFg2011:" + e.ToString());
            }
            return 0;
        }

        public bool tagDetection()
        {
            try
            {
                string[] temp = DC.textboxvalue.Split(';');
                if (temp.Length >= 1)
                {
                    DC.noOfTags = (temp.Length - 1) < 0 ? 0 : (temp.Length - 1);
                    DC.serialNumber = new string[DC.noOfTags];
                    for (int i = 0; i < temp.Length - 1; i++)
                    {
                        DC.serialNumber[i] = temp[i];
                    }
                    if (DC.noOfTags > int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]))
                    {
                        DC.noOfTags = int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]);
                    }
                    return true;
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EreFg2006:" + e.ToString());
            }
            return false;
        }

        public bool tagRead(int cntNoOfTags)
        {
            try
            {
                string[] temp = DC.textboxvalue.Split(';');
                if (cntNoOfTags < temp.Length)
                {
                    DC.ItemId = temp[cntNoOfTags];
                    DC.ItemPiecePos[cntNoOfTags] = DC.indiviItemPiecePos;
                    DC.ItemNoOfPieces[cntNoOfTags] = DC.indivItemNoOfPieces;
                    return true;
                }
            }
            catch(Exception ex)
            {
                DC.errMsg = "EreFg2010:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
            }
            return false;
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

        public int writeDsfid(string sno)
        {
            return 0;
        }

        public int writeEas(int cntNoOfTags)
        {
            return 0;
        }

        public int writeEas(string sno)
        {
            return 0;
        }

        public int writeReas(int cntNoOfTags)
        {
            return 0;
        }

        public int writeReas(string sno)
        {
            return 0;
        }

        public int writeAfiUOK(int cntNoOfTags)
        {
            throw new NotImplementedException();
        }

        public int writeAfiUOK(string sno)
        {
            throw new NotImplementedException();
        }
        public int writeAfiNalsar(int cntNoOfTags)
        {
            return 0;
        }

        public int writeAfiNalsar(string sno)
        {
            return 0;
        }
        public int SetOutput(int relayNo, int onOff, int time)
        {
            return 0;
        }

        public string GetReaderDetails()
        {
            return "12345678";
        }

        public void closeRFIDReader()
        {
        }
    }
}