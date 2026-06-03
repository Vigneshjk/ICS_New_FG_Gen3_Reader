using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace _2CQR
{
    public class SelectFunc
    {
        public void SelectFunMethod()
        {
            selectConnectivity();
            selectSipVariant();
         //   selectSecurityType();
            selectDataModel();
            selectReader();
            selectInputMethod();
            selectBioConnTypeMethod();
            selectSms();
            selectPrint();
            selectEM();
            selectSound();
            selectCardRead();
            variableDeclaration();
            selectLang();
            selectPayFineQRCode();
            selectBookEligible();
        }

        //private void selectSecurityType()
        //{
        //    switch (DC.dAHolder[(int)DC.dAName.TagTypeSecurity])
        //    {
        //        case "Default":
        //            DC.secTypeSel = new Default();
        //            break;
        //        case "Type 1":
        //            DC.secTypeSel = new Eas();
        //            break;
        //        case "Type 2":
        //            DC.secTypeSel = new DsfidAfi();
        //            break;
        //        case "Nalsar":
        //            DC.secTypeSel = new AfiNalsar();                  
        //            break;
        //        case "Type D1":
        //            DC.secTypeSel = new AfiEas();
        //            break;
        //        case "Type R1":
        //            DC.secTypeSel = new reas();
        //            break;
        //        case "UOK":
        //            DC.secTypeSel = new UOKAFIEAS();
        //            break;
        //        default:
        //            DC.secTypeSel = new Default();
        //            break;
        //    }
        //}

        public void selectCardRead()
        {
            switch (DC.dAHolder[(int)DC.dAName.CardReadType])
            {
                case "Default":
                    DC.cardWriteSel = new CaWrDefault();
                    break;
                case "VITC":
                    DC.cardWriteSel = new CaWrVITC();
                    break;
                case "AU":
                    DC.cardWriteSel = new CaWrAnna();
                    break;
                case "Loyola":
                    DC.cardWriteSel = new Loyola();
                    break;
                case "EvCh":
                    DC.cardWriteSel = new CaWrChar();
                    break;
                case "Bemina":
                    DC.cardWriteSel = new CaWrBemina();
                    break;
                case "NMCard":
                    DC.cardWriteSel = new CaWrDefault();
                    break;
                default:
                    DC.cardWriteSel = new CaWrDefault();
                    break;
            }
            DC.cardTypeSel = new DefaultCard();
        }

        public void variableDeclaration()
        {
            DC.connTypeSel.Stop();
            DC.connTypeSel.Start();
            try
            {
                DC.tempIdStoreCnt = 0;
                DC.snoCnt = 0;
                DC.noOfBookAllowed = int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]);
                DC.prevSerialNumber = new string[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
                DC.oDetails = new Int32[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
                DC.tempIDStoreDB = new string[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
                DC.tempIdStore = new string[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
                DC.ItemNoOfPieces = new int[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
                DC.ItemPiecePos = new int[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
                DC.SkipItemID = new bool[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
                DC.lloginid = new string[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
                DC.opString = "";
                DC.readerOpString = "";
                DC.textboxvalue = "";
                DC.inputTypeSel.inputVarDeclaration();
                DC.cardTypeSel.variableDeclaration();
                DC.Bio_eID = "-";
            }
            catch (Exception e)
            {
                DC.textboxvalue = "";
                DC.tempIdStoreCnt = 0;
                DC.prevSerialNumber = new string[11];
                DC.oDetails = new Int32[11];
                DC.tempIDStoreDB = new string[11];
                DC.tempIdStore = new string[11];
                DC.ItemNoOfPieces = new int[11];
                DC.ItemPiecePos = new int[11];
                DC.SkipItemID = new bool[11];
                DC.lloginid = new string[11];
                DC.noOfBookAllowed = 11;
                DC.ErrorLogFile(DC.ERRFILELOC, "E002:" + e.ToString());
                DC.opString = "";
                DC.Bio_eID = "-";

            }
        }

        public void selectConnectivity()
        {
            // Select Connectivity Type
            switch (DC.dAHolder[(int)DC.dAName.MeansOfComm])
            {
                case "SIP":
                    DC.connTypeSel = new Sip();
                    break;
                case "Beichuang":
                    DC.connTypeSel = new Sip();
                    break;
                case "SIPAL":
                    DC.connTypeSel = new Sip();
                    break;
                case "SIPKoha":
                    DC.connTypeSel = new Sip();
                    break;
                case "SIPSoul":
                case "SIPAgaKhan":
                    DC.connTypeSel = new Sip();
                    break;
                case "SIPIIHS":
                    DC.connTypeSel = new Sip();
                    break;
                case "SipNewGen":
                    DC.connTypeSel = new Sip();
                    break;
                case "SIP1":
                    DC.connTypeSel = new Sip();
                    break;
                case "SIPv2":
                    DC.connTypeSel = new Sip();
                    break;
                case "DBSRMCv2":
                    DC.connTypeSel = new SRMCv2();
                    break;
                case "DBBit":
                    DC.connTypeSel = new BITSql();
                    break;
                case "DBDol":
                    DC.connTypeSel = new DolSql();
                    break;
                case "DBDol1":
                    DC.connTypeSel = new DolSql1();
                    break;
                case "DBLIB":
                    DC.connTypeSel = new LibSoftSql();
                    break;
                case "VMHomeo":
                    DC.connTypeSel = new VMHomeo();
                    break;
                case "Demo":
                    DC.connTypeSel = new Demo();
                    break;
                case "Excel":
                    DC.connTypeSel = new Excel();
                    break;
                case "eGrantalaya":
                    DC.connTypeSel = new eGrantalaya();
                    break;
                case "eGrantalaya_Web":
                    DC.connTypeSel = new eranweb();
                    break;
                case "NCIP":
                    DC.connTypeSel = new NCIP();
                    break;
                case "Patna":
                    DC.connTypeSel = new Patna();
                    break;
                case "NCIPBelgaum":
                    // DC.connTypeSel = new NCIP();
                    DC.connTypeSel = new NCIPBelgaum();
                    break;
                case "NCIPIon":
                    DC.connTypeSel = new NCIPIon();
                    break;
                case "NCIPAlli":
                    DC.connTypeSel = new NCIPSt2();
                    break;
                case "SIPKoha_Hs":
                    DC.connTypeSel = new SipHs();
                    break;
               case "PalPap":
                    DC.connTypeSel = new PalPap();
                    break;
                case "SIPCTAE":
                    DC.connTypeSel = new Sip();
                    break;
                case "BNMIT":
                    DC.connTypeSel = new BNMIT();
                    break;
                case "LNCT":
                    DC.connTypeSel = new LNCT();
                    break;
                case "Nirmals":
                    DC.connTypeSel = new Nirmals();
                    break;
                case "JSSLibSoft":
                    DC.connTypeSel = new JSSLibSoft();
                    break;
                case "KohaAPI":
                    DC.connTypeSel = new KohaAPI();
                    break;
                case "Oriental":
                    DC.connTypeSel = new Oriental();
                    break;
                case "LawCollege":
                    DC.connTypeSel = new LawCollege();
                    break;
                case "NCIP_TCP":
                    DC.connTypeSel = new NCIP_TCP();
                    break;
                default:
                    DC.connTypeSel = new Demo();
                    break;
            }
            switch (DC.dAHolder[(int)DC.dAName.DBlog])
            {
                case "Y":
                    DC.logtypesel = new DBLog();
                    break;
                case "W":
                    DC.logtypesel = new WebLog();
                    break;
                case "B":
                    DC.logtypesel = new CombinedLogCALD();
                    break;
                default:
                    DC.logtypesel = new Nolog();
                    break;
            }

            switch (DC.dAHolder[(int)DC.dAName.SIPHandShake])
            {
                case "Y":
                    DC.connTypeSel = new SipHs();
                    break;
                default:
                    break;
            }
        }

        public void selectSipVariant()
        {
            switch (DC.dAHolder[(int)DC.dAName.MeansOfComm])
            {
                case "SIP":
                    DC.sipVariantTypeSel = new SIPMain();
                    break;
                case "Beichuang":
                    DC.sipVariantTypeSel = new Beichuang();
                    break;
                case "SIPv2":
                    DC.sipVariantTypeSel = new SIPvChina();
                    break;
                case "SIPAL":
                    DC.sipVariantTypeSel = new SIPAutoLib();
                    break;
                case "SIPKoha":
                case "SIPCTAE":
                    DC.sipVariantTypeSel = new SIPKoha();
                    break;
                case "SipNewGen":
                    DC.sipVariantTypeSel = new SipNewGen();
                    break;
                case "SIPKoha_Hs":
                    DC.sipVariantTypeSel = new SIPKoha();
                    break;
                default:
                    DC.sipVariantTypeSel = new SIPMain();
                    break;
            }
        }

        public void selectDataModel()
        {
            DC.secTypeSel = new Default();
            switch (DC.dAHolder[(int)DC.dAName.DataModelN])
            {
                case "_2APL_e":
                    DC.datamodelTypeSel = new _2APL_e();
                    break;
                case "D-Danish":
                    DC.datamodelTypeSel = new DDanish();
                    break;
                case "Danish":
                    DC.datamodelTypeSel = new Danish();
                    break;
                case "C-Danish":
                    DC.datamodelTypeSel = new CDanish();
                    break;
                case "C-DanishKL":
                    DC.datamodelTypeSel = new CDanish();
                    DC.secTypeSel = new reas();
                    break;
                case "Theresa":
                    DC.datamodelTypeSel = new Theresa();
                    break;
                case "0010":
                    DC.datamodelTypeSel = new SRM();
                    break;
                case "Dharamaram":
                    DC.datamodelTypeSel = new Dharmaram();
                    break;
                case "0011":
                    DC.datamodelTypeSel = new Serc();
                    break;
                case "ISO28560":
                    DC.datamodelTypeSel = new ISO28560();
                    break;
                case "D_UHF":
                    DC.datamodelTypeSel = new D_UHF();
                    break;
                case "D_UHF_Cipet":
                    DC.datamodelTypeSel = new D_UHF_Cipet();
                    break;
                case "En2ALU":
                    DC.datamodelTypeSel = new En2ALU();
                    break;
                case "En2CUTN":
                    DC.datamodelTypeSel = new En2CUTN();
                    break;
                case "En2ACL":
                    DC.datamodelTypeSel = new En2ACL();                 
                    break;
                case "En2ACLSikkim":
                    DC.datamodelTypeSel = new En2ACLSikkim();
                    break;
                case "En2ACLReas":
                    DC.datamodelTypeSel = new En2ACL();
                    DC.secTypeSel = new reas();
                    break;
                case "En3":
                    DC.datamodelTypeSel = new En3();
                    break;
                case "En3VIT":
                    DC.datamodelTypeSel = new En3();
                    DC.secTypeSel = new reas();
                    break;
                case "En3Lbsnaa":
                    DC.datamodelTypeSel = new En3Lbsnaa();
                    DC.secTypeSel = new reas();
                    break;
                case "SRMG":
                    DC.datamodelTypeSel = new SRMG();
                    DC.secTypeSel = new AfiEas();
                    break;
                case "En3CSL":
                    DC.datamodelTypeSel = new En3CSL();
                    break;
                case "En3CSLIMU":
                    DC.datamodelTypeSel = new En3CSLIMU();
                    DC.secTypeSel = new reas();
                    break;
                case "EN1Jamia":
                    DC.datamodelTypeSel = new EN1Jamia();
                    DC.secTypeSel = new reas();
                    break;
                //case "OMAN":
                //    DC.datamodelTypeSel = new OMAN();
                //    break;
                default:
                    DC.datamodelTypeSel = new _2APL();
                    break;
            }
        }

        public void selectReader()
        {
            switch (DC.dAHolder[(int)DC.dAName.ReaderTypeN])
            {
                case "FEIG":
                    DC.readerTypeSel = new FgReader();
                    break;
                case "FGGen3":
                    DC.readerTypeSel = new FGGen3();
                    break;
                case "FEIGUid":
                    DC.readerTypeSel = new FgReader_UID();
                    break;
                case "ZigZagee":
                    DC.readerTypeSel = new ZgReader();
                    break;
                case "AIssue":
                    DC.readerTypeSel = new AIssueReader();
                    break;
                case "UHFFeig":
                    DC.readerTypeSel = new UHFFgReader();
                    break;
                case "UHFFeig1":
                    DC.readerTypeSel = new UHFFgEC();
                    break;
                case "KeyBoardReader":
                    DC.readerTypeSel = new KeyBoardReader();
                    break;
                case "H003":
                    DC.readerTypeSel = new H003();
                    break;               
                default:
                    DC.readerTypeSel = new DemoReader();
                    break;
            }
        }

        public void selectBookEligible()
        {
            switch (DC.dAHolder[(int)DC.dAName.BookBlockDuplicateUid])
            {
                case "N":
                    DC.bookchecker = new DemoBookChecker();
                    break;
                case "Y":
                    DC.bookchecker = new BookEligible();
                    break;
                default:
                    DC.bookchecker = new DemoBookChecker();
                    break;
            }
        }

        public void selectInputMethod()
        {
            switch (DC.dAHolder[(int)DC.dAName.InputType1])
            {
                case "KeyBoardInput":
                    DC.inputTypeSel = new KeyBoardInput();
                    break;
                case "TagReader":
                    DC.inputTypeSel = new TagReader();
                    break;
                case "BioMetric":
                    DC.inputTypeSel = new BioMetric();
                    break;
                case "BioMetric_eF":
                    DC.inputTypeSel = new BioMetric_e();
                    break;
                case "BioMetric_eAll":
                case "BioMetric_eFKCT":
                    DC.inputTypeSel = new BioMetric_e();
                    break;
                case "CardReader1":
                    DC.inputTypeSel = new CardReader1();
                    break;
                case "UIDReader":
                    DC.inputTypeSel = new UIDReader();
                    break;
                case "UH001":
                    DC.inputTypeSel = new UH001();
                    break;
                case "UH001v2":
                    DC.inputTypeSel = new UH001v2();
                    break;
                case "CardReader":
                    DC.inputTypeSel = new CardReaderMT();
                    break;
                case "DemoBioAdmin":
                    DC.inputTypeSel = new BioMetric();
                    break;
                default:
                    DC.inputTypeSel = new KeyBoardInput();
                    break;

            }
        }
        

        public void selectBioConnTypeMethod()
        {
            switch (DC.dAHolder[(int)DC.dAName.BioDBType])
            {
                case "KOHA":
                    DC.bioConnTypeSel = new KOHA();
                    break;
                default:
                    DC.bioConnTypeSel = new BioDemo();
                    break;
            }
        }

        public void selectSms()
        {
            // If sendsms activated
            if (DC.dAHolder[(int)DC.dAName.SendSMS] == "Y")
                DC.smsTypeSel = new bitSms();
            else
                DC.smsTypeSel = new demoSms();
        }

        public void selectPrint()
        {
            // If Instant print
            switch (DC.dAHolder[(int)DC.dAName.Print])
            {
                case "I":
                    DC.printTypeSel = new InstantPrint();
                    break;
                case "O":
                    DC.printTypeSel = new OptionPrint();
                    break;
                default:
                    DC.printTypeSel = new NoPrint();
                    break;
            }
        }
        public void selectSound()
        {
            switch (DC.dAHolder[(int)DC.dAName.Sound])
            {
                case "Y":
                    DC.SoundTypeSel = new Sound();
                    break;
                case "N":
                    DC.SoundTypeSel = new NoSound();
                    break;
            }
        }

        public void selectEM()
        {
            switch (DC.dAHolder[(int)DC.dAName.EMMode])
            {
                case "Y":
                    DC.EmTypeSel = new FormEM();
                    DC.EMdAHolder = new bool[] { true, true, true, true, true, true, true, true, true, false, false, false, false };
                    break;
                case "P":
                    DC.EmTypeSel = new FormEM();
                    DC.EMdAHolder = new bool[] { false, false, false, false, false, false, false, true, true, true, true, true, true };
                    break;
                case "N":
                    DC.EmTypeSel = new DemoEM();
                    DC.EMdAHolder = new bool[] { false, false, false, false, false, false, false, false, false, false, false, false, false };
                    break;
                case "NIT":
                    DC.EmTypeSel = new FormEM();
                    DC.EMdAHolder = new bool[] { true, true, true, true, false, false, false, true, true, false, false, false, false };
                    break;
                default:
                    DC.EmTypeSel = new DemoEM();
                    DC.EMdAHolder = new bool[] { false, false, false, false, false, false, false, false, false, false, false, false, false };
                    break;
            }
        }
        public void selectLang()
        {
            switch (DC.dAHolder[(int)DC.dAName.RegionLang])
            {
                case "T":
                    DC.LangTypeSel = new Tamil();
                    break;
                case "UOK":
                    DC.LangTypeSel = new UOKLang();
                    break;
                case "DK":
                    DC.LangTypeSel = new DKoha();
                    break;
                case "H":
                    DC.LangTypeSel = new Hindi();
                    break;
                case "K":
                    DC.LangTypeSel = new Kannada();
                    break;
                case "B":
                    DC.LangTypeSel = new Bengali();
                    break;
                default:
                    DC.LangTypeSel = new DLang();
                    break;
            }
        }
        private void selectPayFineQRCode()
        {
            switch (DC.dAHolder[(int)DC.dAName.QRPayfine])
            {
                case "N":
                    DC.PayFineTypeSel = new DemoFineQRCode();
                    break;
                case "Y":
                    DC.PayFineTypeSel = new ACLFineQRCode();
                    break;
                default:
                    DC.PayFineTypeSel = new DemoFineQRCode();
                    break;
            }
        }
    }
}
