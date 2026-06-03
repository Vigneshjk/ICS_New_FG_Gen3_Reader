using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class DefaultCard : InterCardType
    {
        //Send Buffer in SCardTransmit
        Byte[] sendBuffer = new Byte[255];
        //Receive Buffer in SCardTransmit               
        Byte[] receiveBuffer = new Byte[255];
        private static bool OnceDone = false;
        //Card handle
        IntPtr hCard;
        //Protocol used currently                                
        IntPtr protocol;
        //Send and Receive Buffer length in SCardTransmit 
        int sendbufferlen, receivebufferlen;
        // To hold the send protocol
        static HiDWinscard.SCARD_IO_REQUEST sioreq;
        // To hold the receive protcol
        static HiDWinscard.SCARD_IO_REQUEST rioreq;

        static string cardNo = null;
        static string cardUid = null;

        public void init(HiDWinscard.SCARD_IO_REQUEST sio, HiDWinscard.SCARD_IO_REQUEST rio)
        {
            sioreq = sio;
            rioreq = rio;
           // cardNo = null;
           // cardUid = null;
        }

        public void variableDeclaration()
        {
            cardNo = null;
            cardUid = null;
        }
        // Function to connect to Card
        public bool ConnectToCard(IntPtr hContext, string readerName)
        {
            // Connect to card
            if (HID.SCardConnect(hContext, readerName, HiDWinscard.SCARD_SHARE_SHARED, HiDWinscard.SCARD_PROTOCOL_T1, ref hCard, ref protocol) == 0)
            {
                if (OnceDone == false)
                {
                    LoadKey();
                    OnceDone = true;
                }
                // Authenticate Block 0 and Read UID
                if (AuthenticateBlock(0))
                    return ReadUID();
                else
                {
                    cardUid = null;
                    cardNo = null;
                    DC.ErrorLogFile(DC.ERRFILELOC, "Authentication Failed");
                    return false;
                }
            }
            else
            {
                cardUid = null;
                cardNo = null;
                return false;
            }

        }

        // Function to Authenticate Block
        public bool AuthenticateBlock(byte blockNo)
        {
            // Load the send buffer, length and receive buffer length
            sendBuffer[0] = 0xFF;
            sendBuffer[1] = 0x86;
            sendBuffer[2] = 0x0;
            sendBuffer[3] = 0x0;
            sendBuffer[4] = 0x5;
            sendBuffer[5] = 0x1;// version 1
            sendBuffer[6] = 0x0;// MSB
            sendBuffer[7] = blockNo; // LSB, CurrentBlock
            sendBuffer[8] = DC.cardWriteSel.getKeyType(); //Key Type A
            sendBuffer[9] = 0;  //Key Number
            sendbufferlen = 0xA;
            receivebufferlen = 255;
            // return the status of transmit card
              return ((HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen) == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x90) && (receiveBuffer[receivebufferlen - 1] == 0)));
        }

        // Function to load key
        public void LoadKey()
        {
            // Load the send buffer, length and receive buffer length
            sendBuffer[0] = 255;
            sendBuffer[1] = 130;
            sendBuffer[2] = 32;
            sendBuffer[3] = 0x0;
            sendBuffer[4] = 6;
            sendBuffer[5] = 255;// version 1
            sendBuffer[6] = 255;// MSB
            sendBuffer[7] = 255; // LSB, CurrentBlock
            sendBuffer[8] = 255; //Key Type A
            sendBuffer[9] = 255;
            sendBuffer[10] = 255;//Key Number
            sendbufferlen = 0xB;
            receivebufferlen = 255;
            // return the status of transmit card
            if ((HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen) == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x90) && (receiveBuffer[receivebufferlen - 1] == 0)))
                DC.ErrorLogFile(DC.ERRFILELOC, "Load Key Success");
            else
                DC.ErrorLogFile(DC.ERRFILELOC, "Load Key Failed");
        }

        // Function To Read UID
        public bool ReadUID()
        {
            // To hold the actual UID
            string tempUID = ",";
            // Load the send buffer, length and recieve buffer length
            sendBuffer[0] = 0xFF;
            sendBuffer[1] = 0xB0;
            sendBuffer[2] = 0x0;
            sendBuffer[3] = 0;
            sendBuffer[4] = 0x0;
            sendbufferlen = 0x5;
            receivebufferlen = 0x12;
            // If the data has been transmitted successfully
            if ((HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen) == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x90) && (receiveBuffer[receivebufferlen - 1] == 0)))
            {
                // Return the required bytes of the UID
                tempUID = DC.cardWriteSel.cardReadUID(receiveBuffer); //here only uid value getting
                // If previous uid not equal to actual UID
                if (cardUid != tempUID)
                {
                    // Copy the actual to UID
                    cardUid = tempUID;
                    DC.ErrorLogFile(DC.ERRFILELOC, "carduid: " + cardUid);

                    // Make ID Null
                    cardNo = null;
                    // Read Block 1 and 2
                    if (DC.cardWriteSel.cardReadL1())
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

        // Function To Read ID
        public bool ReadID(byte blockNo)
        {
            // If Authenticate Succeeded
            if (AuthenticateBlock(blockNo))
            {
                // Load the send buffer, length and recieve buffer length
                sendBuffer[0] = 0xFF;
                sendBuffer[1] = 0xB0;
                sendBuffer[2] = 0x00;
                sendBuffer[3] = blockNo;
                sendBuffer[4] = 0x0;
                sendbufferlen = 0x5;
                receivebufferlen = 0x12;
                int pts = 0, qts = 0, rts = 0;

                // Transmit the data to the card
                if (((pts = HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen)) == 0) && (((qts = receiveBuffer[receivebufferlen - 2]) == 0x90) && ((rts = receiveBuffer[receivebufferlen - 1]) == 0)))
                {
                    // Convert byte to Hexstring and then to ASCII
                    cardNo += DC.cardWriteSel.cardReadID(receiveBuffer,receivebufferlen);
                    return true;
                }
                // else Make the variables null and log 
                else
                {
                    cardNo = null;
                    cardUid = null;
                    DC.ErrorLogFile(DC.ERRFILELOC, "Card Transmit Read id failed PTS:" + pts.ToString() + " QTS:" + qts.ToString() + " rts:" + rts.ToString());
                    return false;
                }
            }
            // else Make the variables null and log 
            else
            {
                cardNo = null;
                cardUid = null;
                DC.ErrorLogFile(DC.ERRFILELOC, "Authenticate Read Failed - " + blockNo);
                return false;
            }
            DC.ErrorLogFile(DC.ERRFILELOC, "cardno: " + cardNo);

        }

        // Function to select display id
        public void dpIDSelect()
        {
            switch (DC.dAHolder[(int)DC.dAName.CardReaderDetails])
            {
                case "0":
                    DC.dpID = cardNo;
                    break;
                case "1":
                    DC.dpID = DC.dAHolder[(int)DC.dAName.CardNoPre] + cardUid;
                    break;
                default:
                    DC.dpID = cardUid;
                    break;
            }
            DC.ErrorLogFile(DC.ERRFILELOC, "select: " + DC.dpID);
        }


    
        // Function to Write in the card
        public bool WriteID(string toWrite, byte blockNo)
        {
            // Remove the spaces in test_check-display
            toWrite = toWrite.Replace(" ", "");
            int discarded;
            // Get Bytes from string
            Byte[] str1 = HexOperations.GetBytes(toWrite, out discarded);
            // Load the sendBuffer,length and receive buffer length
            sendBuffer[0] = 0xFF;
            sendBuffer[1] = 0XD6;
            sendBuffer[2] = 0X0;
            sendBuffer[3] = blockNo;
            sendBuffer[4] = 0x10;
            for (int k1 = 0; k1 <= (str1.Length - 1); k1++)
                sendBuffer[k1 + 5] = str1[k1];
            sendbufferlen = 0x15;
            receivebufferlen = 0x12;
            // Send Transmit msg to write the data in the card and return the status
            return ((HID.SCardTransmit(hCard, ref sioreq, sendBuffer, sendbufferlen, ref rioreq, receiveBuffer, ref receivebufferlen) == 0) && ((receiveBuffer[receivebufferlen - 2] == 0x90) && (receiveBuffer[receivebufferlen - 1] == 0)));
        }
    }
}
