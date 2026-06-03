using System;
using System.Windows.Forms;
using System.Drawing;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace _2CQR
{
    // Class Form config
    public partial class FormConfig1 : Form
    {
        // To indicate if changes has been made
        private bool changeMade = false;
        private int[] LocSize = new int[100];
        FormPassword myFormPass;       

        // Field Constructor
        public FormConfig1()
        {
            // Initialize component
            InitializeComponent();
            SetDoubleBuffered(this, true);
            DoItFirst();
            ////   LoadText();
            LoadValues();

        }

        private void SetDoubleBuffered(Control control, bool value)
        {
            try
            {
                control.GetType().GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(control, value, null);
            }
            catch
            {
            }

            foreach (Control child in control.Controls)
            {
                SetDoubleBuffered(child, value);
                foreach (Control childs in child.Controls)
                {
                    SetDoubleBuffered(childs, value);
                }
            }
        }

        public void LoadText()
        {
            DC.setFontTextColor(DC.dpLangConf, this.Config1, (int)dpH.dpC.dpHedConf1);
            DC.setFontTextColor(DC.dpLangConf, this.Config2, (int)dpH.dpC.dpHedConf2);
            DC.setFontTextColor(DC.dpLangConf, this.Config3, (int)dpH.dpC.dpHedConf3);
            DC.setFontTextColor(DC.dpLangConf, this.Config4, (int)dpH.dpC.dpHedConf4);
            DC.setFontTextColor(DC.dpLangConf, this.ButtonPos, (int)dpH.dpC.dpHedPos);
            DC.setFontTextColor(DC.dpLangConf, this.label35, (int)dpH.dpC.dpWarn1);
            DC.setFontTextColor(DC.dpLangConf, this.Elabel1, (int)dpH.dpC.dpRedCom);
            DC.setFontTextColor(DC.dpLangConf, this.Elabel2, (int)dpH.dpC.dpEMCom);
            DC.setFontTextColor(DC.dpLangConf, this.Elabel46, (int)dpH.dpC.dpFontAdd);
            DC.setFontTextColor(DC.dpLangConf, this.label12, (int)dpH.dpC.dpColSuc);
            DC.setFontTextColor(DC.dpLangConf, this.label13, (int)dpH.dpC.dpColFail);
            this.comboBoxColorSuccess.Items.AddRange(new object[] {
                DC.dpLangConf[(int)dpH.dpC.dpColOp1],
                DC.dpLangConf[(int)dpH.dpC.dpColOp2],
                DC.dpLangConf[(int)dpH.dpC.dpColOp3],
                DC.dpLangConf[(int)dpH.dpC.dpColOp4],
                DC.dpLangConf[(int)dpH.dpC.dpColOp5],
                DC.dpLangConf[(int)dpH.dpC.dpColOp6],
                DC.dpLangConf[(int)dpH.dpC.dpColOp7],
                DC.dpLangConf[(int)dpH.dpC.dpColOp8],
                DC.dpLangConf[(int)dpH.dpC.dpColOp9],
                DC.dpLangConf[(int)dpH.dpC.dpColOp10],
                DC.dpLangConf[(int)dpH.dpC.dpColOp11],
                DC.dpLangConf[(int)dpH.dpC.dpColOp12],
                DC.dpLangConf[(int)dpH.dpC.dpColOp13],
                DC.dpLangConf[(int)dpH.dpC.dpColOp14],
                DC.dpLangConf[(int)dpH.dpC.dpColOp15],
                DC.dpLangConf[(int)dpH.dpC.dpColOp16],
                DC.dpLangConf[(int)dpH.dpC.dpColOp17],
                DC.dpLangConf[(int)dpH.dpC.dpColOp18],
                DC.dpLangConf[(int)dpH.dpC.dpColOp19],
                DC.dpLangConf[(int)dpH.dpC.dpColOp20],
                DC.dpLangConf[(int)dpH.dpC.dpColOp21],
                DC.dpLangConf[(int)dpH.dpC.dpColOp22],
                DC.dpLangConf[(int)dpH.dpC.dpColOp23],
                DC.dpLangConf[(int)dpH.dpC.dpColOp24],
            });
            this.comboBoxColorFail.Items.AddRange(new object[] {
                DC.dpLangConf[(int)dpH.dpC.dpColOp1],
                DC.dpLangConf[(int)dpH.dpC.dpColOp2],
                DC.dpLangConf[(int)dpH.dpC.dpColOp3],
                DC.dpLangConf[(int)dpH.dpC.dpColOp4],
                DC.dpLangConf[(int)dpH.dpC.dpColOp5],
                DC.dpLangConf[(int)dpH.dpC.dpColOp6],
                DC.dpLangConf[(int)dpH.dpC.dpColOp7],
                DC.dpLangConf[(int)dpH.dpC.dpColOp8],
                DC.dpLangConf[(int)dpH.dpC.dpColOp9],
                DC.dpLangConf[(int)dpH.dpC.dpColOp10],
                DC.dpLangConf[(int)dpH.dpC.dpColOp11],
                DC.dpLangConf[(int)dpH.dpC.dpColOp12],
                DC.dpLangConf[(int)dpH.dpC.dpColOp13],
                DC.dpLangConf[(int)dpH.dpC.dpColOp14],
                DC.dpLangConf[(int)dpH.dpC.dpColOp15],
                DC.dpLangConf[(int)dpH.dpC.dpColOp16],
                DC.dpLangConf[(int)dpH.dpC.dpColOp17],
                DC.dpLangConf[(int)dpH.dpC.dpColOp18],
                DC.dpLangConf[(int)dpH.dpC.dpColOp19],
                DC.dpLangConf[(int)dpH.dpC.dpColOp20],
                DC.dpLangConf[(int)dpH.dpC.dpColOp21],
                DC.dpLangConf[(int)dpH.dpC.dpColOp22],
                DC.dpLangConf[(int)dpH.dpC.dpColOp23],
                DC.dpLangConf[(int)dpH.dpC.dpColOp24],
            });
            DC.setFontTextColor(DC.dpLangConf, this.buttonFullClose, (int)dpH.dpC.dpButClos);
            DC.setFontTextColor(DC.dpLangConf, this.buttonServerEdit, (int)dpH.dpC.dpButClos);
            DC.setFontTextColor(DC.dpLangConf, this.button1, (int)dpH.dpC.dpButAdv);
            DC.setFontTextColor(DC.dpLangConf, this.label63, (int)dpH.dpC.dpWarn2);
            DC.setFontTextColor(DC.dpLangConf, this.label39, (int)dpH.dpC.dpImgFor);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonImgForPng, (int)dpH.dpC.dpForOp1);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonImgForJPG, (int)dpH.dpC.dpForOp2);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonImgForGif, (int)dpH.dpC.dpForOp3);
            DC.setFontTextColor(DC.dpLangConf, this.label55, (int)dpH.dpC.dpVidFor);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonVideoWmv, (int)dpH.dpC.dpVidOp1);
            DC.setFontTextColor(DC.dpLangConf, this.label51, (int)dpH.dpC.dpButShap);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonButShapeDefault, (int)dpH.dpC.dpShapOp1);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonButShapeRoundret, (int)dpH.dpC.dpShapOp2);
            DC.setFontTextColor(DC.dpLangConf, this.label8, (int)dpH.dpC.dpTabAlgn);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonTabAlignDefault, (int)dpH.dpC.dpTabAlOp1);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonTableAlignCenter, (int)dpH.dpC.dpTabAlOp2);
            DC.setFontTextColor(DC.dpLangConf, this.label53, (int)dpH.dpC.dpScnScrn);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonScanRequire, (int)dpH.dpC.dpScnScrnOp1);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonScanNotRequire, (int)dpH.dpC.dpScnScrnOp1);
            DC.setFontTextColor(DC.dpLangConf, this.label16, (int)dpH.dpC.dpSerIniTim);
            DC.setFontTextColor(DC.dpLangConf, this.label17, (int)dpH.dpC.dpMin);
            DC.setFontTextColor(DC.dpLangConf, this.label21, (int)dpH.dpC.dpSerOnTim);
            DC.setFontTextColor(DC.dpLangConf, this.label20, (int)dpH.dpC.dpMin);
            DC.setFontTextColor(DC.dpLangConf, this.label19, (int)dpH.dpC.dpWaitEachPg);
            DC.setFontTextColor(DC.dpLangConf, this.label18, (int)dpH.dpC.dpSec);
            DC.setFontTextColor(DC.dpLangConf, this.label25, (int)dpH.dpC.dpWaitRes);
            DC.setFontTextColor(DC.dpLangConf, this.label26, (int)dpH.dpC.dpSec);
            DC.setFontTextColor(DC.dpLangConf, this.label27, (int)dpH.dpC.dpMax);
            DC.setFontTextColor(DC.dpLangConf, this.Elabel22, (int)dpH.dpC.dpCurLoc);
            DC.setFontTextColor(DC.dpLangConf, this.Elabel15, (int)dpH.dpC.dpAissInt);
            DC.setFontTextColor(DC.dpLangConf, this.Elabel9, (int)dpH.dpC.dpIntPC);
            DC.setFontTextColor(DC.dpLangConf, this.label24, (int)dpH.dpC.dpSec);
            DC.setFontTextColor(DC.dpLangConf, this.label23, (int)dpH.dpC.dpSec);

            DC.setFontTextColor(DC.dpLangConf, this.label50, (int)dpH.dpC.dpPrint);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonIPrint, (int)dpH.dpC.dpPrintI);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonOPrint, (int)dpH.dpC.dpPrintO);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonNPrint, (int)dpH.dpC.dpPrintN);
            DC.setFontTextColor(DC.dpLangConf, this.label48, (int)dpH.dpC.dpPrnButVis);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonPrintButVisY, (int)dpH.dpC.dpPrnButY);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonPrintButVisNo, (int)dpH.dpC.dpPrnButN);
            DC.setFontTextColor(DC.dpLangConf, this.label54, (int)dpH.dpC.dpPin);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonPinRequire, (int)dpH.dpC.dpPinY);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonPinNotRequire, (int)dpH.dpC.dpPintN);
            DC.setFontTextColor(DC.dpLangConf, this.label56, (int)dpH.dpC.dpBack);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonBackT, (int)dpH.dpC.dpBackY);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonBackF, (int)dpH.dpC.dpBackN);
            DC.setFontTextColor(DC.dpLangConf, this.label57, (int)dpH.dpC.dpFine);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonFineDisplayyes, (int)dpH.dpC.dpFineY);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonFineDisplayNo, (int)dpH.dpC.dpFineN);
            DC.setFontTextColor(DC.dpLangConf, this.label58, (int)dpH.dpC.dpSound);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonSoundYes, (int)dpH.dpC.dpSoundY);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonSoundNo, (int)dpH.dpC.dpSoundN);
            DC.setFontTextColor(DC.dpLangConf, this.label59, (int)dpH.dpC.dpRenewal);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonautoRenewal, (int)dpH.dpC.dpRenewalA);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonManualRenewal, (int)dpH.dpC.dpRenewalM);
            DC.setFontTextColor(DC.dpLangConf, this.label60, (int)dpH.dpC.dpIDRet);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonIDDpRetYes, (int)dpH.dpC.dpIDRetY);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonIDDpRetNo, (int)dpH.dpC.dpIDRetN);
            DC.setFontTextColor(DC.dpLangConf, this.label61, (int)dpH.dpC.dpEmmode);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonEMRequire, (int)dpH.dpC.dpemmodey);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonEMNotRequire, (int)dpH.dpC.dpemmoden);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonPeopleCounter, (int)dpH.dpC.dppeoplec);
            DC.setFontTextColor(DC.dpLangConf, this.label62, (int)dpH.dpC.dpSensor);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonSensorRequired, (int)dpH.dpC.dpSensorY);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonSensorNotRequird, (int)dpH.dpC.dpSensorN);
            DC.setFontTextColor(DC.dpLangConf, this.label33, (int)dpH.dpC.dpIDTexVis);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonStudentIDTextBoxVisYes, (int)dpH.dpC.dpIDTexVisy);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonStudentIDTextBoxVisNo, (int)dpH.dpC.dpidtexvisn);
            DC.setFontTextColor(DC.dpLangConf, this.label49, (int)dpH.dpC.dpChargeCntVis);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonChargedCntVisYes, (int)dpH.dpC.dpChargeCntVisY);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonChargedCnTvISnO, (int)dpH.dpC.dpChargeCntVisN);
            DC.setFontTextColor(DC.dpLangConf, this.label45, (int)dpH.dpC.dpRegionLang);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonRegionLangDefault, (int)dpH.dpC.dpRegionLangDef);
            DC.setFontTextColor(DC.dpLangConf, this.radioButtonRegionLangTamil, (int)dpH.dpC.dpRegionLangTam);

            foreach (Control cont in this.Config8.Controls)
            {
                if (cont.Name.Contains("Elabel"))
                {
                    cont.Text = "*" + cont.Text;
                }
                if (cont is Panel)
                {
                    foreach (Control cont1 in cont.Controls)
                    {
                        if (cont1.Name.Contains("Elabel"))
                        {
                            cont1.Text = "*" + cont.Text;
                        }
                    }
                }
            }

        }

        public void DoItFirst()
        {
            try
            {
                this.WindowState = FormWindowState.Maximized;
                DC.resizeFlag = false;
                foreach (Control control in this.Controls)
                {
                    DC.SelfServiceResize(control);
                }
                //   this.tabControl1.TabPages[0].BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGConfig1." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                //  this.tabControl1.TabPages[1].BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGConfig1." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                //   this.tabControl1.TabPages[2].BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGConfig1." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrCode 042: \r Images required for \r Loading Config1 Not \r Found" + " - " + ex.ToString());
            }
        }

        public void LoadValues()
        {
            // Get the default values in the respective text boxes
            this.textBoxRoleCategory.Text = DC.dAHolder[(int)DC.dAName.RoleCategory];
            this.textBoxComPort.Text = DC.dAHolder[(int)DC.dAName.ComPortNo];
            this.textBoxComPortNoEM.Text = DC.dAHolder[(int)DC.dAName.EMComPortNo];
            this.textBoxFontAdder.Text = DC.dAHolder[(int)DC.dAName.DefaultFontSize];
            this.comboBoxColorSuccess.Text = DC.dAHolder[(int)DC.dAName.ColorSuc];
            this.comboBoxColorFail.Text = DC.dAHolder[(int)DC.dAName.ColorFail];
            this.richTextBox_ReportHeading.Text = DC.dAHolder[(int)DC.dAName.ReportHeaderPDF];
            this.comboBoxAmtSpec.Text = DC.dAHolder[(int)DC.dAName.AmtSpec];
            if (DC.dAHolder[(int)DC.dAName.KOHAFinePatch] == "Y")
                this.radioButtonFinePatchYes.Checked = true;
            else
                this.radioButtonFinePatchNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.SIPChkSum] == "YY")
                this.radioButtonSIPChecksumYes.Checked = true;
            else
                this.radioButtonSIPChecksumNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.DBlog] == "Y")
                this.radioButtondblogyes.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.DBlog] == "W")
                this.radioButtonDBWeb.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.DBlog] == "B")
                this.radioButtonBoth.Checked = true;
            else
                this.radioButtondblogno.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.ImageFormat] == "png")
                this.radioButtonImgForPng.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.ImageFormat] == "jpg")
                this.radioButtonImgForJPG.Checked = true;
            else
                this.radioButtonImgForGif.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.VideoFormat] == "wmv")
                this.radioButtonVideoWmv.Checked = true;
            else
                this.radioButtonVideoWmv.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.ButtonShape] == "Default")
                this.radioButtonButShapeDefault.Checked = true;
            else
                this.radioButtonButShapeRoundret.Checked = true;

            if (DC.dAHolder[(int)DC.dAName.TableAlign] == "Default")
                this.radioButtonTabAlignDefault.Checked = true;
            else
                this.radioButtonTableAlignCenter.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y")
                this.radioButtonScanRequire.Checked = true;
            else
                this.radioButtonScanNotRequire.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.TagOption] == "Book")
                this.radioButtonTagOptionBook.Checked = true;
            else
                this.radioButtonTagOptionBookCard.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.FineBlockIssue] == "Y")
                this.radioButtonFineIssueBlockYes.Checked = true;
            else
                this.radioButtonFineIssueBlockNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.LoginCheck] == "Y")
                this.radioButtonSIPLoginCheckYes.Checked = true;
            else
                this.radioButtonSipLoginCheckNo.Checked = true;
            this.comboBoxServerInitialTime.Text = DC.dAHolder[(int)DC.dAName.ServerInitialTime];
            this.comboBoxserverOnline.Text = DC.dAHolder[(int)DC.dAName.ServerOnlineTime];
            this.comboBoxWaitOnEachPage.Text = DC.dAHolder[(int)DC.dAName.WaitOnEachPage];
            this.comboBoxWaitForServerResponse.Text = DC.dAHolder[(int)DC.dAName.WaitForServerResponse];
            this.comboBoxMaxItems.Text = DC.dAHolder[(int)DC.dAName.MaxItems];
            this.textBoxCurrentLoc.Text = DC.dAHolder[(int)DC.dAName.CurLoc];
            this.textBoxAIssueInterval.Text = DC.dAHolder[(int)DC.dAName.AIssueInterval];
            this.textBoxEMInterval.Text = DC.dAHolder[(int)DC.dAName.EMInterval];
            if (DC.dAHolder[(int)DC.dAName.Print] == "I")
                this.radioButtonIPrint.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.Print] == "O")
                this.radioButtonOPrint.Checked = true;
            else
                this.radioButtonNPrint.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.ReturnPrintReceipt] == "Y")
                this.radioButtonPrintButVisY.Checked = true;
            else
                this.radioButtonPrintButVisNo.Checked = true;

            if (DC.dAHolder[(int)DC.dAName.ReturnIDScreen] == "Y")
                this.radioButtonReturnIDScreenYes.Checked = true;
            else
                this.radioButtonReturnIDScreenNo.Checked = true;

            if (DC.dAHolder[(int)DC.dAName.PinRequire] == "Y")
                this.radioButtonPinRequire.Checked = true;
            else
                this.radioButtonPinNotRequire.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.PayFine] == "Y")
                this.radioButtonPayFineYes.Checked = true;
            else
                this.radioButtonPayFineNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.KeyBack] == "Y")
                this.radioButtonBackT.Checked = true;
            else
                this.radioButtonBackF.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.ReturnFineDp] == "Y")
                this.radioButtonFineDisplayyes.Checked = true;
            else
                this.radioButtonFineDisplayNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.Sound] == "Y")
                this.radioButtonSoundYes.Checked = true;
            else
                this.radioButtonSoundNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.RenewalMode] == "A")
                this.radioButtonautoRenewal.Checked = true;
            else
                this.radioButtonManualRenewal.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.IDDpRet] == "Y")
                this.radioButtonIDDpRetYes.Checked = true;
            else
                this.radioButtonIDDpRetNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.EMMode] == "Y")
                this.radioButtonEMRequire.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.EMMode] == "N")
                this.radioButtonEMNotRequire.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.EMMode] == "NIT")
                this.radioButtonEMNIT.Checked = true;
            else
                this.radioButtonPeopleCounter.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.Sensor] == "Y")
                this.radioButtonSensorRequired.Checked = true;
            else
                this.radioButtonSensorNotRequird.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.TextBoxStudentIDVisible] == "Y")
                this.radioButtonStudentIDTextBoxVisYes.Checked = true;
            else
                this.radioButtonStudentIDTextBoxVisNo.Checked = true;

            if (DC.dAHolder[(int)DC.dAName.ReturnSIPNoBlock] == "Y")
                this.radioButtonReturnNoBlockYes.Checked = true;
            else
                this.radioButtonReturnnoblockno.Checked = true;

            if (DC.dAHolder[(int)DC.dAName.ChargedItemCnt] == "Y")
                this.radioButtonChargedCntVisYes.Checked = true;
            else
                this.radioButtonChargedCnTvISnO.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.RegionLang] == "D")
                this.radioButtonRegionLangDefault.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.RegionLang] == "T")
                this.radioButtonRegionLangTamil.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.RegionLang] == "H")
                this.radioButtonHindi.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.RegionLang] == "DK")
                this.radioButtonLangDirectKoha.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.RegionLang] == "UOK")
                this.radioButtonUOKLang.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.RegionLang] == "B")
                this.radioButtonBengalilang.Checked = true;
            else
                this.radioButtonKannada.Checked = true;
            string[] tempQphoto = DC.dAHolder[(int)DC.dAName.QPhoto].Split(';');
            if (tempQphoto[0] == "Y")
            {
                this.radioButtonqpHOTOYes.Checked = true;
                if (tempQphoto.Length > 1)
                    this.textBoxQPhoto.Text = tempQphoto[1];
            }
            else if (tempQphoto[0] == "B64")
            {
                this.radioButtonPhotoBase64.Checked = true;
            }
            else
            {
                this.radioButtonQPhotoNo.Checked = true;
                this.textBoxQPhoto.Text = "";
            }
            if (DC.dAHolder[(int)DC.dAName.Q1805] == "Y")
                this.radioButtonKoha18v.Checked = true;
            else
                this.radioButtonKohaOther.Checked = true;

            this.comboBoxDueDate2.Text = DC.dAHolder[(int)DC.dAName.DueDate2];
            this.textBoxTerminalIDE.Text = DC.dAHolder[(int)DC.dAName.TerminalID2];
            this.comboBoxCardReadType.Text = DC.dAHolder[(int)DC.dAName.CardReadType];
            this.comboBoxCardDetails.SelectedIndex = this.comboBoxCardDetails.FindString("", (Convert.ToInt16(DC.dAHolder[(int)DC.dAName.CardReaderDetails])) - 1);
            this.textBoxInternalI1.Text = DC.dAHolder[(int)DC.dAName.InternalI1];
            this.textBoxInternalC1.Text = DC.dAHolder[(int)DC.dAName.InternalC1];
            this.textBoxInternalCn.Text = DC.dAHolder[(int)DC.dAName.InternalCn];
            this.textBoxCardNoPrefix.Text = DC.dAHolder[(int)DC.dAName.CardNoPre];
            this.comboBoxTableSelection.SelectedIndex = this.comboBoxTableSelection.FindString("", (Convert.ToInt16(DC.dAHolder[(int)DC.dAName.TableSelection])) - 1);
            this.textBoxSMSLinkE.Text = DC.dAHolder[(int)DC.dAName.DefaultSMSLink];
            this.comboBoxBioMetricQuality.Text = DC.dAHolder[(int)DC.dAName.BioMetricQuality];
            this.comboBoxBioDBType.Text = DC.dAHolder[(int)DC.dAName.BioDBType];
            this.comboBoxStudentNamePos.Text = DC.dAHolder[(int)DC.dAName.StudentNamePos];
            this.textBoxBioTable1E.Text = DC.dAHolder[(int)DC.dAName.BioTable1];
            this.textBoxBioTable2.Text = DC.dAHolder[(int)DC.dAName.BioTable2];
            this.textBoxQueryDeptDesg.Text = DC.dAHolder[(int)DC.dAName.QDeptDesn];
            this.textBoxQIDVar.Text = DC.dAHolder[(int)DC.dAName.QIDVar];
            this.richTextBoxReport.Text = DC.dAHolder[(int)DC.dAName.QReport];
            this.textBoxBio_EIP.Text = DC.dAHolder[(int)DC.dAName.Bio_eIP];
            if (DC.dAHolder[(int)DC.dAName.LoginAuth] == "Y")
                this.radioButtonloginAYes.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.LoginAuth] == "B")
                this.radioButtonBiometricLogin.Checked = true;
            else if (DC.dAHolder[(int)DC.dAName.LoginAuth] == "C")
                this.radioButtonCardLogin.Checked = true;
            else
                this.radioButtonLoginANo.Checked = true;
            this.comboBoxBrowserCatalog.Text = DC.dAHolder[(int)DC.dAName.Browsertype].Replace(".exe", "");
            this.textBoxCatalogLink.Text = DC.dAHolder[(int)DC.dAName.CatalogLink];
            this.textBoxBookDetailsLink.Text = DC.dAHolder[(int)DC.dAName.BookDetailsLink];
            this.textBoxReportsLink.Text = DC.dAHolder[(int)DC.dAName.ReportsLink];

            this.richTextBoxQuery.Text = DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery];

            this.richTextBoxBookDetails.Text = DC.dAHolder[(int)DC.dAName.RichTBBookDetails];

            this.richTextBoxDefaultBookValues.Text = DC.dAHolder[(int)DC.dAName.RichDefaultBookDetails];

            this.labelBookDetailsDefaultList.Text = DC.dAHolder[(int)DC.dAName.LabelDefaultModRen];

            if (DC.dAHolder[(int)DC.dAName.KohaUpdate] == "Y")
                this.radioButtonKohaUpdateYes.Checked = true;
            else
                this.radioButtonKohaUpdateNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.RenewalSipNoBlock] == "Y")
                this.radioButtonRenewalYes.Checked = true;
            else
                this.radioButtonRenewalNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.PrintACL] == "Y")
                this.checkBoxPrintACL.Checked = true;
            else
                this.checkBoxPrintACL.Checked = false;
            if (DC.dAHolder[(int)DC.dAName.SmsACL] == "Y")
                this.checkBoxSmsACL.Checked = true;
            else
                this.checkBoxSmsACL.Checked = false;
            if (DC.dAHolder[(int)DC.dAName.SendSMS] == "Y")
                this.radioButton11.Checked = true;
            else
                this.radioButton10.Checked = true;
                   
            this.textBoxSmsStatusLink.Text = DC.dAHolder[(int)DC.dAName.StatusLink];
            if (DC.dAHolder[(int)DC.dAName.showFineInIssue] == "Y")
                this.radioButtonShowFineInIssueYes.Checked = true;
            else
                this.radioButtonShowFineInIssueNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.BarcodeScanRequired] == "Y")
                this.radioButtonBarcodeYes.Checked = true;
            else
                this.radioButtonBarcodeNo.Checked = true;
            this.textBoxBioQueryNoKoha.Text = DC.dAHolder[(int)DC.dAName.BioQueryNoKoha];
            if (DC.dAHolder[(int)DC.dAName.KOHARenewalPatch] == "Y")
                this.radioButtonKOHARenewalPatchY.Checked = true;
            else
                this.radioButtonKOHARenewalPatchN.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.CategorycodeLibrary] == "Y")
                this.radioButtonCategoryLibraryYes.Checked = true;
            else
                this.radioButtonCategoryLibraryNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y")
                this.radioButtonQRPayFineYes.Checked = true;
            else
                this.radioButtonQRPayFineNo.Checked = true;
            this.textBoxQRCodeURL.Text = DC.dAHolder[(int)DC.dAName.QRCodeUrl];
            this.textBoxQRCodeTerminalId.Text = DC.dAHolder[(int)DC.dAName.QRCodeTerminalId];
           
            if (DC.dAHolder[(int)DC.dAName.ScanReqScManualDueDate] == "Y")
                this.radioButtonscanreqManualDueDateYes.Checked = true;
            else
                this.radioButtonscanreqManualDueDateNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.PrintCustomisation] == "Y")
                this.radioButtonPrintCustYes.Checked = true;
            else
                this.radioButtonPrintCustNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.IssuePrint] == "Y")
                this.radioButtonIssuePrintYes.Checked = true;
            else
                this.radioButtonIssuePrintNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.ReturnPrint] == "Y")
                this.radioButtonReturnPrintYes.Checked = true;
            else
                this.radioButtonReturnPrintNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.RenewalPrint] == "Y")
                this.radioButtonRenewalPrintYes.Checked = true;
            else
                this.radioButtonRenewalPrintNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.AccountPrint] == "Y")
                this.radioButtonAccountPrintYes.Checked = true;
            else
                this.radioButtonAccountPrintNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.FineFeeReceipt] == "Y")
                this.radioButtonFeeReceiptYes.Checked = true;
            else
                this.radioButtonFeeReceiptNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A")
                this.radioButtonFinePayAutomatic.Checked = true;
            else
                this.radioButtonFinePayManual.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.OtherBookFine] == "Y")
                this.radioButtonOtherFineYes.Checked = true;
            else
                this.radioButtonOtherFineNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.BookBlockDuplicateUid] == "Y")
                this.radioButtonBkBlockDuplicateUidYes.Checked = true;
            else
                this.radioButtonBkBlockDuplicateUidNo.Checked = true;
            this.textBoxBlockDuplicateUid.Text = DC.dAHolder[(int)DC.dAName.BookBlockDuplicateUidQuery];
            this.comboBoxInputType2.Text = DC.dAHolder[(int)DC.dAName.InputType2];
            this.textBoxLoginBio_eIP.Text = DC.dAHolder[(int)DC.dAName.LoginBio_eIP];
            
            this.textBoxEgrantalayaCluster.Text = DC.dAHolder[(int)DC.dAName.EgrantalayaCluster];
            if (DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y")
                this.radioButtonFineRemarksYes.Checked = true;
            else
                this.radioButtonFineRemarksNo.Checked = true;
            if (DC.dAHolder[(int)DC.dAName.PolicyRequired] == "Y")
                this.radioButtonPolicyRequiredYes.Checked = true;
            else
                this.radioButtonPolicyRequiredNo.Checked = true;
        }

        public void StoreValues()
        {
            DC.dAHolder[(int)DC.dAName.RoleCategory] = this.textBoxRoleCategory.Text;
            DC.dAHolder[(int)DC.dAName.ComPortNo] = this.textBoxComPort.Text;
            DC.dAHolder[(int)DC.dAName.EMComPortNo] = this.textBoxComPortNoEM.Text;
            DC.dAHolder[(int)DC.dAName.DefaultFontSize] = this.textBoxFontAdder.Text;
            DC.dAHolder[(int)DC.dAName.ColorSuc] = this.comboBoxColorSuccess.Text;
            DC.dAHolder[(int)DC.dAName.ColorFail] = this.comboBoxColorFail.Text;
            DC.dAHolder[(int)DC.dAName.ReportHeaderPDF] = this.richTextBox_ReportHeading.Text;
            DC.dAHolder[(int)DC.dAName.AmtSpec] = this.comboBoxAmtSpec.Text;

            if (this.radioButtonFinePatchYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.KOHAFinePatch] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.KOHAFinePatch] = "N";
            if (this.radioButtonSIPChecksumYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.SIPChkSum] = "YY";
            else
                DC.dAHolder[(int)DC.dAName.SIPChkSum] = "NN";
            if (this.radioButtondblogyes.Checked == true)
                DC.dAHolder[(int)DC.dAName.DBlog] = "Y";
            else if (this.radioButtonDBWeb.Checked == true)
                DC.dAHolder[(int)DC.dAName.DBlog] = "W";
            else if (this.radioButtonBoth.Checked == true)
                DC.dAHolder[(int)DC.dAName.DBlog] = "B";
            else
                DC.dAHolder[(int)DC.dAName.DBlog] = "N";
            if (this.radioButtonImgForPng.Checked == true)
                DC.dAHolder[(int)DC.dAName.ImageFormat] = "png";
            else if (this.radioButtonImgForJPG.Checked == true)
                DC.dAHolder[(int)DC.dAName.ImageFormat] = "jpg";
            else
                DC.dAHolder[(int)DC.dAName.ImageFormat] = "gif";
            DC.dAHolder[(int)DC.dAName.VideoFormat] = "wmv";
            if (this.radioButtonButShapeDefault.Checked == true)
                DC.dAHolder[(int)DC.dAName.ButtonShape] = "Default";
            else
                DC.dAHolder[(int)DC.dAName.ButtonShape] = "RoundRectangle";
            if (this.radioButtonTabAlignDefault.Checked == true)
                DC.dAHolder[(int)DC.dAName.TableAlign] = "Default";
            else
                DC.dAHolder[(int)DC.dAName.TableAlign] = "Center";
            if (this.radioButtonScanRequire.Checked == true)
                DC.dAHolder[(int)DC.dAName.ScanRequire] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.ScanRequire] = "N";
            if (this.radioButtonSIPLoginCheckYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.LoginCheck] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.LoginCheck] = "N";
            DC.dAHolder[(int)DC.dAName.ServerInitialTime] = this.comboBoxServerInitialTime.Text;
            DC.dAHolder[(int)DC.dAName.ServerOnlineTime] = this.comboBoxserverOnline.Text;
            DC.dAHolder[(int)DC.dAName.WaitOnEachPage] = this.comboBoxWaitOnEachPage.Text;
            DC.dAHolder[(int)DC.dAName.WaitForServerResponse] = this.comboBoxWaitForServerResponse.Text;
            DC.dAHolder[(int)DC.dAName.MaxItems] = this.comboBoxMaxItems.Text;
            DC.dAHolder[(int)DC.dAName.CurLoc] = this.textBoxCurrentLoc.Text;
            DC.dAHolder[(int)DC.dAName.AIssueInterval] = this.textBoxAIssueInterval.Text;
            DC.dAHolder[(int)DC.dAName.EMInterval] = this.textBoxEMInterval.Text;
            if (this.radioButtonIPrint.Checked == true)
                DC.dAHolder[(int)DC.dAName.Print] = "I";
            else if (this.radioButtonOPrint.Checked == true)
                DC.dAHolder[(int)DC.dAName.Print] = "O";
            else
                DC.dAHolder[(int)DC.dAName.Print] = "N";
            if (this.radioButtonPrintButVisY.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReturnPrintReceipt] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.ReturnPrintReceipt] = "N";
            if (this.radioButtonPinRequire.Checked == true)
                DC.dAHolder[(int)DC.dAName.PinRequire] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.PinRequire] = "N";
            if (this.radioButtonBackT.Checked == true)
                DC.dAHolder[(int)DC.dAName.KeyBack] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.KeyBack] = "N";
            if (this.radioButtonFineDisplayyes.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReturnFineDp] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.ReturnFineDp] = "N";
            if (this.radioButtonSoundYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.Sound] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.Sound] = "N";

            if (this.radioButtonReturnNoBlockYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReturnSIPNoBlock] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.ReturnSIPNoBlock] = "N";

            if (this.radioButtonautoRenewal.Checked == true)
                DC.dAHolder[(int)DC.dAName.RenewalMode] = "A";
            else
                DC.dAHolder[(int)DC.dAName.RenewalMode] = "M";
            if (this.radioButtonIDDpRetYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.IDDpRet] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.IDDpRet] = "N";
            if (this.radioButtonEMRequire.Checked == true)
                DC.dAHolder[(int)DC.dAName.EMMode] = "Y";
            else if (this.radioButtonEMNotRequire.Checked == true)
                DC.dAHolder[(int)DC.dAName.EMMode] = "N";
            else if (this.radioButtonEMNIT.Checked == true)
                DC.dAHolder[(int)DC.dAName.EMMode] = "NIT";
            else
                DC.dAHolder[(int)DC.dAName.EMMode] = "P";
            if (this.radioButtonStudentIDTextBoxVisYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.TextBoxStudentIDVisible] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.TextBoxStudentIDVisible] = "N";
            if (this.radioButtonPayFineYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.PayFine] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.PayFine] = "N";
            if (this.radioButtonSensorRequired.Checked == true)
                DC.dAHolder[(int)DC.dAName.Sensor] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.Sensor] = "N";
            if (this.radioButtonChargedCntVisYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.ChargedItemCnt] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.ChargedItemCnt] = "N";
            if (this.radioButtonReturnIDScreenYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReturnIDScreen] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.ReturnIDScreen] = "N";

            if (this.radioButtonRegionLangDefault.Checked == true)
                DC.dAHolder[(int)DC.dAName.RegionLang] = "D";
            else if (this.radioButtonRegionLangTamil.Checked == true)
                DC.dAHolder[(int)DC.dAName.RegionLang] = "T";
            else if (this.radioButtonHindi.Checked == true)
                DC.dAHolder[(int)DC.dAName.RegionLang] = "H";
            else if (this.radioButtonLangDirectKoha.Checked == true)
                DC.dAHolder[(int)DC.dAName.RegionLang] = "DK";
            else if (this.radioButtonUOKLang.Checked == true)
                DC.dAHolder[(int)DC.dAName.RegionLang] = "UOK";
            else if (this.radioButtonBengalilang.Checked == true)
                DC.dAHolder[(int)DC.dAName.RegionLang] = "B";
            else
                DC.dAHolder[(int)DC.dAName.RegionLang] = "K";

            if (this.radioButtonqpHOTOYes.Checked == true)
            {
                DC.dAHolder[(int)DC.dAName.QPhoto] = "Y";
                if (this.textBoxQPhoto.Text != "")
                    DC.dAHolder[(int)DC.dAName.QPhoto] = "Y;" + this.textBoxQPhoto.Text;
            }
            else if (this.radioButtonPhotoBase64.Checked == true)
            {
                DC.dAHolder[(int)DC.dAName.QPhoto] = "B64";
            }
            else
                DC.dAHolder[(int)DC.dAName.QPhoto] = "N";
            if (this.radioButtonKoha18v.Checked == true)
                DC.dAHolder[(int)DC.dAName.Q1805] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.Q1805] = "N";
            if (this.radioButtonTagOptionBook.Checked == true)
                DC.dAHolder[(int)DC.dAName.TagOption] = "Book";
            else
                DC.dAHolder[(int)DC.dAName.TagOption] = "BookCard";
            DC.dAHolder[(int)DC.dAName.DueDate2] = this.comboBoxDueDate2.Text;
            DC.dAHolder[(int)DC.dAName.TerminalID2] = this.textBoxTerminalIDE.Text;
            DC.dAHolder[(int)DC.dAName.InternalI1] = this.textBoxInternalI1.Text;
            DC.dAHolder[(int)DC.dAName.InternalC1] = this.textBoxInternalC1.Text;
            DC.dAHolder[(int)DC.dAName.InternalCn] = this.textBoxInternalCn.Text;
            DC.dAHolder[(int)DC.dAName.CardNoPre] = this.textBoxCardNoPrefix.Text;
            DC.dAHolder[(int)DC.dAName.DefaultSMSLink] = this.textBoxSMSLinkE.Text;
            DC.dAHolder[(int)DC.dAName.BioDBType] = this.comboBoxBioDBType.Text;
            DC.dAHolder[(int)DC.dAName.StudentNamePos] = this.comboBoxStudentNamePos.Text;
            DC.dAHolder[(int)DC.dAName.CardReadType] = this.comboBoxCardReadType.Text;
            DC.dAHolder[(int)DC.dAName.BioTable1] = this.textBoxBioTable1E.Text;
            DC.dAHolder[(int)DC.dAName.BioTable2] = this.textBoxBioTable2.Text;
            DC.dAHolder[(int)DC.dAName.QDeptDesn] = this.textBoxQueryDeptDesg.Text;
            DC.dAHolder[(int)DC.dAName.QIDVar] = this.textBoxQIDVar.Text;
            DC.dAHolder[(int)DC.dAName.QReport] = this.richTextBoxReport.Text;
            DC.dAHolder[(int)DC.dAName.Bio_eIP] = this.textBoxBio_EIP.Text;
            if (this.radioButtonloginAYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.LoginAuth] = "Y";
            else if(this.radioButtonBiometricLogin.Checked ==  true)
                DC.dAHolder[(int)DC.dAName.LoginAuth] = "B";
            else if (this.radioButtonCardLogin.Checked == true)
                DC.dAHolder[(int)DC.dAName.LoginAuth] = "C";
            else
                DC.dAHolder[(int)DC.dAName.LoginAuth] = "N";
            if (this.radioButtonFineIssueBlockYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.FineBlockIssue] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.FineBlockIssue] = "N";
            if (this.comboBoxBrowserCatalog.Text == "firefox")
                DC.dAHolder[(int)DC.dAName.Browsertype] = "firefox.exe";
            else if (this.comboBoxBrowserCatalog.Text == "chrome")
            {
                DC.dAHolder[(int)DC.dAName.Browsertype] = "chrome.exe";
            }
            else
            {
                DC.dAHolder[(int)DC.dAName.Browsertype] = "msedge.exe";
            }
            DC.dAHolder[(int)DC.dAName.CatalogLink] = this.textBoxCatalogLink.Text;
            DC.dAHolder[(int)DC.dAName.BookDetailsLink] = this.textBoxBookDetailsLink.Text;
            DC.dAHolder[(int)DC.dAName.ReportsLink] = this.textBoxReportsLink.Text;

           

            DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery] = this.richTextBoxQuery.Text;

            DC.dAHolder[(int)DC.dAName.RichTBBookDetails] = this.richTextBoxBookDetails.Text;

            DC.dAHolder[(int)DC.dAName.RichDefaultBookDetails] = this.richTextBoxDefaultBookValues.Text;

            DC.dAHolder[(int)DC.dAName.LabelDefaultModRen] = this.labelBookDetailsDefaultList.Text;
            if (this.radioButtonKohaUpdateYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.KohaUpdate] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.KohaUpdate] = "N";
            if (this.radioButtonRenewalYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.RenewalSipNoBlock] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.RenewalSipNoBlock] = "N";
            if (this.checkBoxPrintACL.Checked==true)
                DC.dAHolder[(int)DC.dAName.PrintACL] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.PrintACL] = "N";
            if (this.checkBoxSmsACL.Checked == true)
                DC.dAHolder[(int)DC.dAName.SmsACL] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.SmsACL] = "N";
            if (this.radioButton11.Checked == true)
                DC.dAHolder[(int)DC.dAName.SendSMS] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.SendSMS] = "N";
           
            DC.dAHolder[(int)DC.dAName.StatusLink] = this.textBoxSmsStatusLink.Text;
            if (this.radioButtonShowFineInIssueYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.showFineInIssue] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.showFineInIssue] = "N";
            if (this.radioButtonBarcodeYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.BarcodeScanRequired] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.BarcodeScanRequired] = "N";
            DC.dAHolder[(int)DC.dAName.BioQueryNoKoha] = this.textBoxBioQueryNoKoha.Text;
            if (this.radioButtonKOHARenewalPatchY.Checked == true)
                DC.dAHolder[(int)DC.dAName.KOHARenewalPatch] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.KOHARenewalPatch] = "N";
            if (this.radioButtonCategoryLibraryYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.CategorycodeLibrary] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.CategorycodeLibrary] = "N";
                if (this.radioButtonQRPayFineYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.QRPayfine] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.QRPayfine] = "N";
            DC.dAHolder[(int)DC.dAName.QRCodeUrl] = this.textBoxQRCodeURL.Text;
            DC.dAHolder[(int)DC.dAName.QRCodeTerminalId] = this.textBoxQRCodeTerminalId.Text;
            
            if (this.radioButtonscanreqManualDueDateYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.ScanReqScManualDueDate] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.ScanReqScManualDueDate] = "N";

            if (this.radioButtonPrintCustYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.PrintCustomisation] = "Y";               
            else
                DC.dAHolder[(int)DC.dAName.PrintCustomisation] = "N";

            if (this.radioButtonIssuePrintYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.IssuePrint] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.IssuePrint] = "N";

            if (this.radioButtonReturnPrintYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReturnPrint] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.ReturnPrint] = "N";

            if (this.radioButtonRenewalPrintYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.RenewalPrint] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.RenewalPrint] = "N";

            if (this.radioButtonAccountPrintYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.AccountPrint] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.AccountPrint] = "N";

            if (this.radioButtonFinePayManual.Checked == true)
                DC.dAHolder[(int)DC.dAName.FinePayCustomisation] = "M";
            else
                DC.dAHolder[(int)DC.dAName.FinePayCustomisation] = "A";

            if (this.radioButtonFeeReceiptYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.FineFeeReceipt] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.FineFeeReceipt] = "N";
            if (this.radioButtonOtherFineYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.OtherBookFine] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.OtherBookFine] = "N";
            if (this.radioButtonBkBlockDuplicateUidYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.BookBlockDuplicateUid] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.BookBlockDuplicateUid] = "N";
            DC.dAHolder[(int)DC.dAName.BookBlockDuplicateUidQuery] = this.textBoxBlockDuplicateUid.Text;

            DC.dAHolder[(int)DC.dAName.LoginBio_eIP] = this.textBoxLoginBio_eIP.Text;
            DC.dAHolder[(int)DC.dAName.InputType2] = this.comboBoxInputType2.Text;
            DC.dAHolder[(int)DC.dAName.EgrantalayaCluster] = this.textBoxEgrantalayaCluster.Text;
            if (this.radioButtonFineRemarksYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.FineInRemarks] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.FineInRemarks] = "N";

            if (this.radioButtonPolicyRequiredYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.PolicyRequired] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.PolicyRequired] = "N";
            if (this.radioButtonFinereturnshowyes.Checked == true)
                DC.dAHolder[(int)DC.dAName.FineBlockReturn] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.FineBlockReturn] = "N";
            if (this.radioButtonFineRenewBlockYes.Checked == true)
                DC.dAHolder[(int)DC.dAName.FineRenewBlock] = "Y";
            else
                DC.dAHolder[(int)DC.dAName.FineRenewBlock] = "N";
        }

        // On clicking Close button
        private void labelClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // On clicking Save n exit button
        private void labelSaveExit_Click(object sender, EventArgs e)
        {
            // Set changemade as true and close the form
            changeMade = true;
            this.Close();
        }

        public void SaveChangesToConfigFile()
        {
            DES des = new DES();
            string[] tempdAHolder = new string[DC.dAValue.Length];
            // For Iterating the loop
            int cnt1 = 0;
            // To save the settings made into Storage
            for (cnt1 = 0; cnt1 < DC.dAValue.Length; cnt1++)
            {
                tempdAHolder[cnt1] = des.DesEncryption(DC.dAHolder[cnt1], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray()));
                AppSetting.SetAppSetting(DC.dAKeys[cnt1], tempdAHolder[cnt1]);
            }

        }

        // To increase the painting speed of screen on loading
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;  // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }

        // On closing the form
        private void FormConfig1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // If save and exit is pressed
            if (changeMade == true)
            {
                StoreValues();
                SaveChangesToConfigFile();
                DC.tmrFormMain0.Start();
                // Make changemade as false
                changeMade = false;
                MessageBox.Show("Saved Successfully");
            }
        }

        // On clicking Advanced button
        private void button1_Click(object sender, EventArgs e)
        {
            DC.FormConfig = 2;
            // Show password Form
            if (myFormPass != null)
            {
                myFormPass.Close();
            }
            myFormPass = new FormPassword();
            myFormPass.Show();
        }

        // On clicking server settings button
        private void buttonServerEdit_Click(object sender, EventArgs e)
        {
            DC.FormConfig = 3;
            // Show password Form
            if (myFormPass != null)
            {
                myFormPass.Close();
            }
            myFormPass = new FormPassword();
            myFormPass.Show();
        }

        // On clicking the close and Exit to Windows Button
        private void buttonFullClose_Click(object sender, EventArgs e)
        {
            DC.FormConfig = 400;
            // Show password Form
            if (myFormPass != null)
            {
                myFormPass.Close();
            }
            myFormPass = new FormPassword();
            myFormPass.Show();
        }
   
        private void comboBoxTableSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            DC.dAHolder[(int)DC.dAName.TableSelection] = this.comboBoxTableSelection.FindStringExact(this.comboBoxTableSelection.Text).ToString();
        }

        private void comboBoxCardDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            DC.dAHolder[(int)DC.dAName.CardReaderDetails] = this.comboBoxCardDetails.FindStringExact(this.comboBoxCardDetails.Text).ToString();
        }
    }

}
