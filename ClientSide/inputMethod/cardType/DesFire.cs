using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class DesFire : InterCardType
    {
        //Send Buffer in SCardTransmit
        Byte[] sendBuffer = new Byte[255];
        //Receive Buffer in SCardTransmit               
        Byte[] receiveBuffer = new Byte[255];
        //Card handle
        IntPtr hCard;
        //Protocol used currently                                
        IntPtr protocol;
        //Send and Receive Buffer length in SCardTransmit 
        int sendbufferlen, receivebufferlen;
        //Context Handle value
        static HiDWinscard.SCARD_IO_REQUEST sioreq;
        // To hold the receive protcol
        static HiDWinscard.SCARD_IO_REQUEST rioreq;

        static string cardNo = null;
        static string cardUid = null;

        public void init(HiDWinscard.SCARD_IO_REQUEST sio, HiDWinscard.SCARD_IO_REQUEST rio)
        {
            sioreq = sio;
            rioreq = rio;
           //// cardNo = null;
          //  cardUid = null;
        }

        public void variableDeclaration()
        {
            cardNo = null;
            cardUid = null;
        }

     
        public bool ConnectToCard(IntPtr hContext, string readerName)
        {
            // Connect to card
            if (HID.SCardConnect(hContext, readerName, HiDWinscard.SCARD_SHARE_SHARED, HiDWinscard.SCARD_PROTOCOL_T1, ref hCard, ref protocol) == 0)
                return ReadUID();
            else
            {
                cardUid = null;
                cardNo = null;
                DC.ErrorLogFile(DC.ERRFILELOC, "Authentication Failed");
                return false;
            }
        }

        public bool ReadUID()
        {
            // To hold the actual UID
            string tempUID = ",";
            // Load the send buffer, length and recieve buffer length
            sendBuffer[0] = 0xFF;
            sendBuffer[1] = 0xCA;
            sendBuffer[2] = 0x00;
            sendBuffer[3] = 0x00;
            sendBuffer[4] = 0x00;
            sendbufferlen = 0x5;
            receivebufferlen = 0x12;
            // If the data has been transmitted successfully
            if ((HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen) == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x90) && (receiveBuffer[receivebufferlen - 1] == 0)))
            {
                // Return the required bytes of the UID
                tempUID = HexOperations.ToString(receiveBuffer).Substring(Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalC1]), Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalCn]));
                // If previous uid not equal to actual UID
                if (cardUid != tempUID)
                {
                    // Copy the actual to UID
                    cardUid = tempUID;
               //     DC.ErrorLogFile(DC.ERRFILELOC, "***" + cardUid);
                    // Make ID Null
                    cardNo = null;
                    // Read Block 1 and 2
                    if (ReadID())
                    {
                        dpIDSelect();
                        return true;
                    }
                    return false;
                }
            }
            else 
            {
                // Make both UID and id as Null
                cardNo = null;
                cardUid = null;
                return false;
            }
            return false;
        }

        public bool ReadID()
        {
            if (SelectApplication())
            {
                for (int count = 0; count < 8; count++) // 6
                {
                    for (int count1 = 0; count1 < 4; count1++) // 4
                    {
                        // Load the send buffer, length and recieve buffer length
                        sendBuffer[0] = 0x90;
                        sendBuffer[1] = 0xBD;
                        sendBuffer[2] = 0x00;
                        sendBuffer[3] = 0x00;
                        sendBuffer[4] = 0x07;
                        sendBuffer[5] = (byte)count;
                        sendBuffer[6] = (byte)(count1 * 50);
                        sendBuffer[7] = 0x00;
                        sendBuffer[8] = 0x00;
                        sendBuffer[9] = 50; //** 50;
                        sendBuffer[10] = 0x00;
                        sendBuffer[11] = 0x00;
                        sendBuffer[12] = 0x00;
                        sendbufferlen = 13;
                        receivebufferlen = 255;
                        // Transmit the data to the card
                        if ((HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen) == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x91) && (receiveBuffer[receivebufferlen - 1] == 0)))
                        {
                            try
                            {
                                // Convert byte to Hexstring and then to ASCII
                                string tempId = HexOperations.ToString(receiveBuffer).Substring(0, ((int)(receivebufferlen - 2)) * 2);
                                for (int i = 0; i < tempId.Length; i += 2)
                                {
                                    cardNo += HexOperations.HexString2AsciiChar(tempId.Substring(i, 2));

                                }
                            }
                            catch (Exception E)
                            {
                                cardNo = null;
                                cardUid = null;
                                DC.ErrorLogFile(DC.ERRFILELOC, "Card Read Data format failed" + E.ToString());
                                return false;
                            }
                        }
                        else
                        {
                            //  cardUid = null;
                            DC.ErrorLogFile(DC.ERRFILELOC, "Card Transmit Read id failed" + receiveBuffer[receivebufferlen - 2].ToString() + receiveBuffer[receivebufferlen - 1].ToString() + "]" + count.ToString() + "]" + count1.ToString());
                            //  return false;
                        }
                    }
                    try { cardNo = cardNo.ToUpper() + ";"; }
                    catch
                    {
                       
                    }
                }
            }
            else
            {
                cardNo = null;
                cardUid = null;
                DC.ErrorLogFile(DC.ERRFILELOC, "Card select Read failed");
                return false;
            }
            return true;
        }

        public bool SelectApplication()
        {
            sendBuffer[0] = 0x90;
            sendBuffer[1] = 0x5A;
            sendBuffer[2] = 0x00;
            sendBuffer[3] = 0x00;
            sendBuffer[4] = 0x03;
            sendBuffer[5] = 0x04;         // ***aid 030000 0x04
            sendBuffer[6] = 0x00;
            sendBuffer[7] = 0x00;
            sendBuffer[8] = 0x00;
            sendbufferlen = 9;
            receivebufferlen = 0x08;
            // Send Transmit msg to write the data in the card and return the status
            int s = HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen);
            if ((s == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x91) && (receiveBuffer[receivebufferlen - 1] == 0)))
                return true;
            else
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Error in selecting application :" + receiveBuffer[receivebufferlen - 2].ToString() + receiveBuffer[receivebufferlen - 1].ToString());
                return false;
            }
        }

              public void dpIDSelect()
        {
            string[] tempCardNo = cardNo.Split(';');
            switch (DC.dAHolder[(int)DC.dAName.CardReaderDetails])
            {
                case "0":
                    DC.dpID = tempCardNo[0];
                    break;
                case "1":
                    DC.dpID = DC.dAHolder[(int)DC.dAName.CardNoPre] + cardUid;
                    break;
                default:
                    DC.dpID = cardUid;
                    break;
            }
        }

        public bool CreateApplication()
        {
            sendBuffer[0] = 0x90;
            sendBuffer[1] = 0x5A;
            sendBuffer[2] = 0x00;
            sendBuffer[3] = 0x00;
            sendBuffer[4] = 0x03;
            sendBuffer[5] = 0x00;         // ***aid 030000 0x04
            sendBuffer[6] = 0x00;
            sendBuffer[7] = 0x00;
            sendBuffer[8] = 0x00;
            sendbufferlen = 9;
            receivebufferlen = 0x08;
            // Send Transmit msg to write the data in the card and return the status
            int s = HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen);
            if ((s == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x91) && (receiveBuffer[receivebufferlen - 1] == 0)))
            {
                sendBuffer[0] = 0x90;
                sendBuffer[1] = 0xCA;
                sendBuffer[2] = 0x00;
                sendBuffer[3] = 0x00;
                sendBuffer[4] = 0x05;
                sendBuffer[5] = 0x04;         // aid 030000 //04
                sendBuffer[6] = 0x00;
                sendBuffer[7] = 0x00;
                sendBuffer[8] = 0x0F;
                sendBuffer[9] = 0x01;
                sendBuffer[10] = 0x00;
                sendbufferlen = 11;
                receivebufferlen = 0x08;
                // Send Transmit msg to write the data in the card and return the status
                s = HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen);
                if (s == 0 && ((receiveBuffer[receivebufferlen - 2] == 0x91 && receiveBuffer[receivebufferlen - 1] == 0) || (receiveBuffer[receivebufferlen - 2] == 0x91 && receiveBuffer[receivebufferlen - 1] == 0xDE)))
                {
                    return true;
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Error in creating 1 :" + receiveBuffer[receivebufferlen - 2].ToString() + receiveBuffer[receivebufferlen - 1].ToString());
                    return true;
                }
            }
            else
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Error in selecting application :" + receiveBuffer[receivebufferlen - 2].ToString() + receiveBuffer[receivebufferlen - 1].ToString());
                return false;
            }
        }

        public bool CreateFile(byte fileid)
        {
            sendBuffer[0] = 0x90;
            sendBuffer[1] = 0xCD;
            sendBuffer[2] = 0x00;
            sendBuffer[3] = 0x00;
            sendBuffer[4] = 0x07;
            sendBuffer[5] = fileid;         // Fid 05
            sendBuffer[6] = 0x00;
            sendBuffer[7] = 0xEE;
            sendBuffer[8] = 0xEE;
            sendBuffer[9] = 200;
            sendBuffer[10] = 0x00;
            sendBuffer[11] = 0x00;
            sendBuffer[12] = 0x00;
            sendbufferlen = 13;
            receivebufferlen = 0x08;
            // Send Transmit msg to write the data in the card and return the status
            int s = HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen);
            if ((s == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x91) && (receiveBuffer[receivebufferlen - 1] == 0)))
                return true;
            else
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Error in creating 1 :" + receiveBuffer[receivebufferlen - 2].ToString() + receiveBuffer[receivebufferlen - 1].ToString());
                return true;
            }
        }

        public bool ReadID(byte blockNo)
        {
            return false;
        }
    }
}
