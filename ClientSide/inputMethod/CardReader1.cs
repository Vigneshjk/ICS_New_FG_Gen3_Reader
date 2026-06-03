using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _2CQR
{
    public class CardReader1 : InterInputMethod
    {
        //Context Handle value
        IntPtr hContext;
        //Scope of the resource manager context 
        uint dwscope = 2;
        //Object of SCARD_READERSTATE  
        HiDWinscard.SCARD_READERSTATE ReaderState;
        // To hold the send protocol
        HiDWinscard.SCARD_IO_REQUEST sioreq;
        // To hold the receive protcol
        HiDWinscard.SCARD_IO_REQUEST rioreq;
        // Init input method
        public bool initInputMethod(Control control)
        {
            SoftwareLicense.LicCheck lic = new SoftwareLicense.LicCheck();
            lic.SoftwareNo = 3;
            lic.SoftwareTypeDisplay = "2CQR_CardReader";
            lic.PathWorkingDirectory = @"C:\2CQR\CardReader\";
            lic.SInfo = "ZA57tyr5";
            lic.OverLap = true;
            if (lic.LicChecker() == true)
            {
                return initCardReader();
            }
            else
            {
                DC.errMsg = "License Required for CardReader \r" + lic.ResultData + " \r Err Msg - \r " + lic.ErrMsg;
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
        }

        public void inputVarDeclaration()
        {

        }
        // Read Id
        public bool readId()
        {
            // Check for Card Status
            if (CheckCardStatus())
            {
                // Connect to Card
                return DC.cardTypeSel.ConnectToCard(hContext, ReaderState.RdrName);
            }
            // else
            else
            {
                return false;
            }
        }

        // Init card reader
        public bool initCardReader()
        {
            // To get the reader count
            uint pcchReaders = 0;
            bool sts = true;
            // Establish context.
            if (HID.SCardEstablishContext(dwscope, IntPtr.Zero, IntPtr.Zero, out hContext) == 0)
            {
                // Get Reader Count
                if (HID.SCardListReaders(hContext, null, null, ref pcchReaders) == 0)
                {
                    // To hold the reader name in bytes
                    byte[] mszReaders = new byte[pcchReaders];
                    // Fill readers buffer with second call.
                    if (HID.SCardListReaders(hContext, null, mszReaders, ref pcchReaders) == 0)
                    {
                        string temp = Encoding.ASCII.GetString(mszReaders);
                        // Get the reader name and if matches with OMNIKEY
                        if (temp == "OMNIKEY CardMan 5x21-CL 0\0\0" || temp == "HID Global OMNIKEY 5022 Smart Card Reader 0\0\0")
                        {
                            // Make card reader valid variable to true
                            ReaderState.RdrName = temp;
                            ReaderState.UserData = "Mifare Card";
                            sioreq.dwProtocol = 0x2;
                            sioreq.cbPciLength = 8;
                            rioreq.dwProtocol = 0x2;
                            rioreq.cbPciLength = 8;
                            DC.cardTypeSel = new DefaultCard();
                            DC.cardTypeSel.init(sioreq, rioreq);
                        }
                        // else display the error message in message box and log the respective error 
                        else
                            sts = CR1ErrHand("Card Reader Not Initialized Properly", "Not the Desired CR1 Reader" + ReaderState.RdrName);
                    }
                    else
                        sts = CR1ErrHand("Card Reader Not Initialized Properly", "Get Reader Name Failed CR1");
                }
                else
                    sts = CR1ErrHand("Card Reader Not Initialized Properly", "List Readers Failed CR1");
            }
            else
                sts = CR1ErrHand("Card Reader Not Initialized Properly", "Establish Context Failed CR1");
            return sts;
        }

        // To Handle the Error Message on Initialization
        public bool CR1ErrHand(string dispMsg, string errMsg)
        {
            //Log the Error and display in Message Box
            DC.ErrorLogFile(DC.ERRFILELOC, errMsg);
            DC.errMsg = dispMsg;
            return false;
        }

        // Function to check if card is inserted/removed
        public bool CheckCardStatus()
        {
            // Make the current and event state to Initial
            bool sts = false;
            ReaderState.RdrCurrState = HiDWinscard.SCARD_STATE_UNAWARE;
            ReaderState.RdrEventState = 0;
            // If card is present and if the card is Mifare 1K or Mifare 4K Card return true
            if ((HID.SCardGetStatusChange(hContext, 0, ref ReaderState, 1) == 0) && (ReaderState.ATRLength != 0))
            {
                if (ReaderState.ATRValue[ReaderState.ATRLength - 0x6].Equals(1) || ReaderState.ATRValue[ReaderState.ATRLength - 0x6].Equals(2))
                {
                    DC.cardTypeSel = new DefaultCard();
                    DC.cardTypeSel.init(sioreq, rioreq);
                    sts = true;
                }
                else if (ReaderState.ATRValue[ReaderState.ATRLength - 0x6].Equals(59))
                {
                    DC.cardTypeSel = new DesFire();
                    DC.cardTypeSel.init(sioreq, rioreq);
                    sts = true;
                }
                else if (ReaderState.ATRValue[ReaderState.ATRLength - 0x6].Equals(0) && DC.dAHolder[(int)DC.dAName.CardReadType] == "NMCard")
                {
                    DC.cardTypeSel = new DefaultCard();
                    DC.cardTypeSel.init(sioreq, rioreq);
                    sts = true;
                }
                else
                {
                    sts = false;
                }
            }
            return sts;
        }

        public void unInitInputMethod()
        {
        }

        public bool verifyEnroll()
        {
            return CheckCardStatus();
        }

        public bool writeData(string data)
        {
            return true;
        }

        public void getItemNo()
        {
        }
    }
}


