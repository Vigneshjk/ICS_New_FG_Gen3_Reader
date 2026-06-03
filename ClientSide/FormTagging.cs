using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Printing;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Data;
using Microsoft.VisualBasic.FileIO;
using System.Text;
using ClosedXML.Excel;

namespace _2CQR
{
    public partial class FormTagging : Form
    {
        #region Declaration 
 
        // Timer and dependencies used in the form
        public System.Windows.Forms.Timer tmrTable = new System.Windows.Forms.Timer();
        private bool tmrSet = false;
        private ReaderL1 readerl1 = new ReaderL1();
        private static string prevBookCardTemp = ";";
        private static string sts = "";
        private static string value = "";
        string AppPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        private SaveFileDialog saveFileDialog1;

        #endregion

        // Field Constructor
        public FormTagging()
        {
            // Initialize Component
            InitializeComponent();
            DoItFirst();
        }

        // Do this functionality first        
        public void DoItFirst()
        {
            this.WindowState = FormWindowState.Maximized;
            if (DC.dAHolder[(int)DC.dAName.TagOption] == "BookCard")
            {
                this.buttonTagCard.Visible = true;
                this.buttonTagBook.Visible = true;
                this.buttonTagBook.BackColor = Color.Green;
                this.buttonTagCard.BackColor = Color.Transparent;
            }
            DC.TagOptionFunctionality = "Book";
            DC.afi = 7;
            DC.reas = 0xA2;
            DC.eas = 0xA3;
            DC.BookBut = true;
            InitTimer();
            ImagesLoading();
            this.comboBoxPiecesToWrite.Text = "1";
            this.labelLibraryModel.Text = DC.dAHolder[(int)DC.dAName.DataModelN];
            // Resize Controls
            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                DC.SelfServiceResize(control);
            }
            tmrTable.Start();
        }

        public void InitTimer()
        {
            // Initialize timer for doing issue and ret
            tmrTable.Interval = 200;
            tmrTable.Tick += new EventHandler(tmrTable_Tick);
            tmrSet = false;
            tmrTable.Start();
        }

        private void tmrTable_Tick(object sender, EventArgs e)
        {
            if (tmrSet == false)
            {
                tmrSet = true;
                readerl1.getTaggingReadPermission();
                int diff;
                // If more tags detected
                if (DC.noOfTags > DC.noOfPieces)
                {
                    diff = DC.noOfTags - DC.noOfPieces;
                    this.richTextBoxAccNo.Text = " Remove " + diff;
                    if (diff == 1)
                    {
                        this.richTextBoxAccNo.Text += " Item";
                    }
                    else
                    {
                        this.richTextBoxAccNo.Text += " Items";
                    }
                    DC.accNoDpsts = false;
                    this.pictureBoxSound.BackColor = Color.Red;
                    this.labelTagStatus.ForeColor = Color.Red;
                    this.labelTagStatus.Text = this.richTextBoxAccNo.Text;
                    this.richTextBoxAccNo.ReadOnly = true;

                }
                // If no of tags is 0
                else if (DC.noOfTags == 0)
                {
                    this.richTextBoxAccNo.Text = " Add " + DC.noOfPieces;
                    if (DC.noOfPieces == 1)
                    {
                        this.richTextBoxAccNo.Text += " Item";
                    }
                    else
                    {
                        this.richTextBoxAccNo.Text += " Items";
                    }
                    this.labelTagStatus.ForeColor = Color.Black;
                    this.labelTagStatus.Text = "No Tag";
                    DC.accNoDpsts = false;
                    this.pictureBoxSound.BackColor = Color.Bisque;
                    this.richTextBoxAccNo.ReadOnly = true;
                }
                // else if the no of tags detected is less than the specified pieces
                else if (DC.noOfTags < Convert.ToInt32(this.comboBoxPiecesToWrite.Text))
                {
                    diff = DC.noOfPieces - DC.noOfTags;
                    this.richTextBoxAccNo.Text = " Add " + diff;
                    if (diff == 1)
                    {
                        this.richTextBoxAccNo.Text += " More Item";
                    }
                    else
                    {
                        this.richTextBoxAccNo.Text += " More Items";
                    }
                    DC.accNoDpsts = false;
                    this.pictureBoxSound.BackColor = Color.Red;
                    this.richTextBoxAccNo.ReadOnly = true;
                    this.labelTagStatus.ForeColor = Color.Red;
                    this.labelTagStatus.Text = this.richTextBoxAccNo.Text;
                }
                // else if it matches
                else
                {
                    if (DC.accNoDpsts == false)
                    {
                        this.richTextBoxAccNo.Text = "";
                        this.richTextBoxAccNo.Focus();
                        this.richTextBoxAccNo.ReadOnly = false;
                    }
                    DC.accNoDpsts = true;
                    this.labelTagStatus.ForeColor = Color.Black;
                    this.pictureBoxSound.BackColor = Color.Orange;
                }
                if (DC.accNoDpsts == true)
                {
                    DC.ItemId = "";
                    if (readerl1.getTaggingItemNo())
                    {
                        // Display the tag status
                        if (DC.dAHolder[(int)DC.dAName.TagOption] == "BookCard")
                        {
                            if (DC.ItemId != prevBookCardTemp)
                            {
                                if (DC.ItemId.Contains("XxXx"))
                                {
                                    DC.BookBut = false;
                                    this.buttonTagCard.BackColor = Color.Green;
                                    this.buttonTagBook.BackColor = Color.Transparent;
                                    DC.afi = 194;
                                    DC.reas = 0xA3;
                                }
                                else
                                {
                                    DC.BookBut = true;
                                    this.buttonTagCard.BackColor = Color.Transparent;
                                    this.buttonTagBook.BackColor = Color.Green;
                                    DC.afi = 7;
                                    DC.reas = 0xA2;
                                }
                                prevBookCardTemp = DC.ItemId;
                            }
                            DC.ItemId = DC.ItemId.Replace("XxXx", "");
                        }

                        this.labelTagStatus.Text = DC.ItemId;
                        if (DC.ItemId == "UnProgrammed")
                            this.labelTagStatus.ForeColor = Color.Red;
                        else
                            this.labelTagStatus.ForeColor = Color.Black;
                    }
                    else
                    {
                        // Display as more tags detected
                        this.labelTagStatus.Text = "More than 1 Tag Detected";
                        this.labelTagStatus.ForeColor = Color.Red;
                    }
                }
                tmrSet = false;
            }
        }
        // Load Images
        public void ImagesLoading()
        {
            //Load Images
            try
            {
                // Load the image
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG1." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonBack.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButBack." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // If image not found in required location
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11003:" + ex.ToString());
            }
        }
      
        // On clicking the Back Button
        private void buttonBack_Click(object sender, EventArgs e)
        {
            // Clsoe the form
            this.Close();
        }

        // On closing the FormMain1
        private void FormMain1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop all the timers if it is running
            tmrSet = true;
            tmrTable.Stop();
        }
        // On writing text in last item itenary, Scroll it automatically to down
        private void richTextBoxLastItemItinerary_TextChanged(object sender, EventArgs e)
        {
            this.richTextBoxLastItemItinerary.SelectionStart = this.richTextBoxLastItemItinerary.Text.Length; //Set the current caret position at the end
            this.richTextBoxLastItemItinerary.ScrollToCaret(); //Now scroll it automatically
        }

        // On changing the number in combobox
        private void comboBoxPiecesToWrite_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update the value in the Storage Container
            DC.noOfPieces = Convert.ToInt32(this.comboBoxPiecesToWrite.Text);
            // Bring the focus back to the text box
            this.richTextBoxAccNo.Focus();
        }

        // On clicking Clear Button
        private void buttonClear_Click(object sender, EventArgs e)
        {
            // Clear the text in Acc no Text box if accnodpsts is true
            if (DC.accNoDpsts == true)
            {
                this.richTextBoxAccNo.Text = "";
                this.richTextBoxAccNo.Focus();
            }

        }

        // On clicking Tagging textbox acc number
        private void richTextBoxAccNo_KeyDown(object sender, KeyEventArgs e)
        {
            // If the number of tags and number of pieces match
           if (DC.accNoDpsts == true)
            {
                // If length less greater than 15, change the font smaller
                if (this.richTextBoxAccNo.Text.Length > 15)
                    this.richTextBoxAccNo.Font = new Font(this.richTextBoxAccNo.Font.FontFamily, 35.00F, this.richTextBoxAccNo.Font.Style);
                // else, change the font bigger
                else
                    this.richTextBoxAccNo.Font = new Font(this.richTextBoxAccNo.Font.FontFamily, 50.25F, this.richTextBoxAccNo.Font.Style);
                // Check if the key pressed is Enter and 
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.richTextBoxAccNo.Text.Length > 14)
                    {
                        this.richTextBoxAccNo.Text = "";
                        MessageBox.Show("E044: Please Enter upto 14 digits");
                        this.richTextBoxAccNo.Focus();
                    }
                    else
                    {
                        // If the text box is not readonly
                        if (this.richTextBoxAccNo.ReadOnly == false)
                        {
                            int i = 0;
                            // Create a char and a byte array of size 21
                            int temp = DC.datamodelTypeSel.getDataModelCnt();
                            string tempAcc = this.richTextBoxAccNo.Text;
                            if (DC.dAHolder[(int)DC.dAName.TagOption] == "BookCard")
                            {
                                if (DC.BookBut == false)
                                    tempAcc = "XxXx" + this.richTextBoxAccNo.Text;
                            }

                            //here first have to check whether it is db
                            int cntNoOfTags = 0;
                            TagwriteRoutine(new string[] { DC.serialNumber[cntNoOfTags] }, tempAcc, cntNoOfTags);                                                                               
                            TagVerificationOn();
                                SoundOn();
                                // Make sts false and re-allocate previous serial number to do tag read func
                                DC.accNoDpsts = false;
                                DC.prevSerialNumber = new string[11];
                            
                        }
                    }
                }
            }
        }
               
        private void TagwriteRoutine(string[] uid, string itemId, int cntNoOfTags)
        {
            //readerl1.getTaggingReadPermission(); //need to check

            string sts = localServerCheck(new string[] { uid[cntNoOfTags] }, itemId);

            if (sts == "Yes")
            {
                string tempSts = "";
                if (DC.TagOptionFunctionality == "Book")
                    tempSts = itemWrite(DC.serialNumber);
                else
                    tempSts = itemWrite(DC.serialNumber);
                if (tempSts == "PASS")
                {

                    DC.ItemId = this.richTextBoxAccNo.Text;
                    DC.connTypeSel.ItemInformation();
                    saveInServer(DateTime.Now.ToString(), DC.serialNumber[cntNoOfTags], DC.ItemId, DC.usernameDB);
                    string excelPath = DC.tempPath + "TagLogs\\TagLog" + DateTime.Now.ToString("yyyy_MM") + ".xlsx";
                    WriteExcelLog(excelPath, DC.serialNumber[cntNoOfTags], DC.ItemId, DC.TitleId, DC.usernameDB);

                    // DC.ErrorLogFile(DC.TAGLOGLOC, DateTime.Now.ToString() + "," + DC.serialNumber[cntNoOfTags] + "," + DC.ItemId + "," +  DC.TitleId + "," + DC.usernameDB);
                //    richTextBox1.Text = "என்றும் காந்தி";
                    this.richTextBoxLastItemItinerary.Text += (++DC.tagCnt) + ") " + DateTime.Now.ToString() + " " + (DC.serialNumber[cntNoOfTags]) + " " +  DC.ItemId + " " + DC.TitleId + " - " + DC.usernameDB + "\n";
                    // tempSts = readerl1.getTaggingReadPermission().ToString();
                    //if (tempSts != "")
                    //{
                    //    //DC.ItemId = tempSts;
                    //    DC.ItemId = this.richTextBoxAccNo.Text;
                    //}
                    //DC.connTypeSel.ItemInformation();
                    //saveInServer(DateTime.Now.ToString(), DC.serialNumber[cntNoOfTags], DC.ItemId, DC.usernameDB);
                    //  DC.ErrorLogFile(DC.TAGLOGLOC, DateTime.Now.ToString() + "," + DC.serialNumber[cntNoOfTags] + "," + DC.ItemId + "," +  DC.TitleId + "," + DC.usernameDB);

                    //this.richTextBoxLastItemItinerary.Text += (++DC.tagCnt) + ") " + DateTime.Now.ToString() + " " + (DC.serialNumber[cntNoOfTags]) + " " +  DC.ItemId + " " + DC.TitleId + " - " + DC.usernameDB + "\n";
                }
                else
                {
                }
            }
            else if (sts == "Present")
            {
                MessageBox.Show("The tag is already tagged with the entered ItemNumber");
            }
            else
            {
                string msg = "";
                switch (sts)
                {
                    case "uid":
                        msg = "This tag is already registerd with ItemNumber: " + DC.ItemId;
                        break;
                    case "itemid":
                            msg = "Another tag with UID (" + DC.serialNumber[cntNoOfTags] + ") is registerd with this Item Number.";
                        break;
                    case "uiditemid":
                         msg = "This tag is already registerd with ItemNo: " + DC.ItemId + "Another tag ( " + DC.serialNumber[cntNoOfTags] + ") is registerd with this ItemNo.";
                        break;
                    case "uidother":
                        string subs = DC.TagOptionFunctionality == "Book" ? "Card" : "Book";
                           msg = "This tag is already registerd with " + subs + "Item number: " + DC.ItemId;
                        break;
                    case "itemidother":
                        msg = "Another tag is registered with the entered item number";
                         value = DC.ItemId;
                        break;
                    default:
                        msg = "RFIDServerCheck Failed";
                        break;
                }
                if ((DC.categoryDB & 0x20) == 0x20)
                {
                    DialogResult dialog = MessageBox.Show(msg + ". Do you wish to overwrite?", "OverWrite", MessageBoxButtons.YesNo);
                    if (dialog == DialogResult.Yes)
                    {

                        Cursor.Current = Cursors.WaitCursor;
                        //                        string query = "DELETE FROM [Tagging].[dbo]." +
                        //(DC.TagOptionFunctionality == "Book" ? "taggingbooklog" :
                        //"taggingcardlog") +
                        //" WHERE uid = '" + DC.serialNumber[cntNoOfTags] + "' AND itemid = '" + DC.ItemId + "'";
                        string query = "DELETE FROM [Tagging].[dbo]." +
                            (DC.TagOptionFunctionality == "Book" ? "taggingbooklog" : "taggingcardlog") +
                            " WHERE uid = '" + DC.serialNumber[cntNoOfTags] + "' OR itemid = '" + DC.ItemId + "'";

                        //string deleteStatus = deletetagData(query);
                        DemoSql sql = new DemoSql();
                        DC.overwriteFlag = sql.sqlFunction(query, "Delete");


                        //if (deleteStatus == "True")
                        //{
                        //    DC.ItemId = itemWrite(DC.serialNumber);
                        //    TagwriteRoutine(new string[] { DC.serialNumber[cntNoOfTags] }, DC.ItemId, cntNoOfTags);
                        //}
                        if (DC.overwriteFlag)
                        {
                           // addStatus("Trying to overwrite...", Color.Green);
                            TagwriteRoutine(new string[] { DC.serialNumber[cntNoOfTags] }, DC.ItemId, cntNoOfTags);
                        }
                        else
                        {
                          //  addStatus("Failed - Data not overwritten.Please retry", Color.Red);
                        }
                    }
                    else
                    {
                     
                    }
                }
            }
        }

        private string deletetagData(string query)
        {
            string status = "False";
            DemoSql sql = new DemoSql();
            if (sql.initConnection())
            {
                status= sql.deleteTagData(query);
            }
            return status;
        }

        private string localServerCheck(string[] uid, string itemid)
        {

            DemoSql sql = new DemoSql();
            string sts = "false";
            if (sql.initConnection())
            {
                // sts = sql.CheckItemAvailability(uid, itemid);
                sts = sql.CheckItemAvailability(uid[0], itemid);

            }
            return sts;
        }

        private string itemWrite(string[] serialNumber)
        {
            string status = "PASS";
            int i = 0;
            int temp = DC.datamodelTypeSel.getDataModelCnt();
            string tempAcc = this.richTextBoxAccNo.Text;
            DC.tagWriteData = new char[temp];
            DC.tagWriteDataByte = new byte[temp];
            DC.tagWriteData = tempAcc.ToCharArray();
            DC.tagWriteDataString = tempAcc;
            // Iterate the llop, to get the data to be written
            for (i = 0; i < (DC.tagWriteData.Length); i++)
            {
                DC.tagWriteDataByte[i] = (byte)DC.tagWriteData[i];
            }
            // Only 20 digits 
            for (i = (DC.tagWriteData.Length); i < temp; i++)
            {
                DC.tagWriteDataByte[i] = 0;
            }
            //  DC.afi = 7;tagsta
            // Tag write
            if (DC.readerTypeSel.tagWrite())
            {               
                 status = "PASS";
            }
            else
            {
                 status = "FAIL";
            }
            return status;
        }


        // For Logging and Picture box display
        public void LoggingPictureBox()
        {
            // For iterating the loop
            int cntNoOfTags = 0;
            string tempValue = null;
            if (this.richTextBoxAccNo.TextLength > (DC.DataModelCnt))
                tempValue = this.richTextBoxAccNo.Text.Remove(DC.DataModelCnt);
            else
                // Store the tag value 
                tempValue = this.richTextBoxAccNo.Text;
            // Clear the textbox
            this.richTextBoxAccNo.Text = "";

            // Iterate the loop for number of tags present
            for (cntNoOfTags = 0; ((cntNoOfTags < DC.noOfTags) && (DC.tempVerification == "PASS")); cntNoOfTags++)
            {
               DC.ErrorLogFile(DC.TAGLOGLOC, DateTime.Now.ToString() + "," + DC.serialNumber[cntNoOfTags] + "," + tempValue + "," + DC.usernameDB);            
            }
        }

        private void saveInServer(string datetime, string uid, string itemid, string usernameDB)
        {
            DemoSql sql = new DemoSql();
            if (sql.initConnection())
            {
                sql.insertTagdata(datetime, uid, itemid, usernameDB);
            }
        }

        // Call the function depending on the delegate
        public void TagVerificationOn()
        {
            if (DC.tempVerification == "PASS")
            {
                this.labelTagVerification.ForeColor = Color.Green;
                this.labelTagVerification.Text = "PASS";
                this.pictureBoxSound.BackColor = Color.Green;
            }
            else if (DC.tempVerification == "FAIL")
            {
                this.labelTagVerification.ForeColor = Color.Red;
                this.labelTagVerification.Text = "FAIL";
                this.pictureBoxSound.BackColor = Color.Red;
            }
            else
            {
                this.labelTagVerification.ForeColor = Color.Black;
                this.labelTagVerification.Text = "On";
                this.pictureBoxSound.BackColor = Color.Orange;
            }
        }

        // Call the function when sound is on
        public void SoundOn()
        {
            if (DC.tempVerification == "PASS")
            {
                System.Media.SystemSounds.Beep.Play();
            }
            else
            {
                System.Media.SystemSounds.Exclamation.Play();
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


        private void buttonTagReport_Click(object sender, EventArgs e)
        {
            try
            {
                 System.Diagnostics.Process.Start(DC.TAGLOGLOC);
              

            }
            catch (Exception ex)
            {

            }
        }


       

    public void WriteExcelLog(string filePath, string serialNumber, string itemId, string titleId, string username)
    {
        // Check if file exists
        bool fileExists = File.Exists(filePath);

        XLWorkbook workbook;
        IXLWorksheet worksheet;

        if (fileExists)
        {
            workbook = new XLWorkbook(filePath);
            worksheet = workbook.Worksheet(1);
        }
        else
        {
            workbook = new XLWorkbook();
            worksheet = workbook.Worksheets.Add("TagLog");

            // Add header only if creating new file
            worksheet.Cell(1, 1).Value = "DateTime";
            worksheet.Cell(1, 2).Value = "SerialNumber";
            worksheet.Cell(1, 3).Value = "ItemId";
            worksheet.Cell(1, 4).Value = "TitleId";
            worksheet.Cell(1, 5).Value = "Username";
        }

        // Find next empty row
        int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
        int nextRow = lastRow + 1;

        worksheet.Cell(nextRow, 1).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        worksheet.Cell(nextRow, 2).Value = serialNumber;


           // Format ItemId as text to preserve leading zeros
            var itemIdCell = worksheet.Cell(nextRow, 3);
            itemIdCell.DataType = XLDataType.Text;
            itemIdCell.Value = "'"+itemId;
            


            worksheet.Cell(nextRow, 4).Value = DC.TitleId;
            worksheet.Cell(nextRow, 5).Value = DC.usernameDB;

            // Ensure directory exists
            string directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Save using temp path workaround
            string tempFile = Path.Combine(Path.GetTempPath(), Path.GetFileName(filePath));
            workbook.SaveAs(tempFile);
            File.Copy(tempFile, filePath, true);
            File.Delete(tempFile);


            // worksheet.Cell(nextRow, 4).Value = titleId;
            // worksheet.Cell(nextRow, 5).Value = username;

            // workbook.SaveAs(filePath);
        }



    //private void buttonTagReport_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (!File.Exists(DC.TAGLOGLOC))
    //        {
    //            MessageBox.Show("Log file not found.");
    //            return;
    //        }

    //        DataTable tagloc = ReadCSVtoDataTable(DC.TAGLOGLOC);
    //        if (tagloc.Rows.Count == 0)
    //        {
    //            MessageBox.Show("No Items tagged in this month");
    //            return;
    //        }

    //        //SaveFileDialog saveFileDialog1 = new SaveFileDialog
    //        //{
    //        //    InitialDirectory = AppPath + @"\Report_Tag_Documents\_EXCEL",
    //        //    Filter = "EXCEL files (*.xlsx)|*.xlsx|All files (*.*)|*.*",
    //        //    FileName = "Report_XL" + DateTime.Now.ToString("yyyy_MM_ddHHmmss") + ".xlsx"
    //        //};

    //        try
    //        {
    //            Cursor.Current = Cursors.WaitCursor;

    //            // Optional: Set export path to Desktop for now to ensure write permission
    //            string exportFolder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    //            string fileName = "Report_XL_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
    //            string fPath = Path.Combine(exportFolder, fileName);

    //            string picpath = "Images\\logoexcel.png";  // Make sure this path exists
    //            if (!File.Exists(picpath))
    //            {
    //                MessageBox.Show("Logo image not found at: " + picpath, "Missing File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    //                return;
    //            }

    //            // Check if the export file already exists and try to delete it
    //            if (File.Exists(fPath))
    //            {
    //                try
    //                {
    //                    File.Delete(fPath);
    //                }
    //                catch (IOException)
    //                {
    //                    MessageBox.Show("The file is already open or locked. Please close it and try again.", "File Locked", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //                    return;
    //                }
    //            }
    //            string[] ArrHeader = DC.dAHolder[(int)DC.dAName.ReportHeaderPDF].Split(';');

    //            ArrHeader = ArrHeader.Where(x => !string.IsNullOrEmpty(x)).ToArray();

    //            Array.Resize(ref ArrHeader, ArrHeader.Length + 1); // optional if you add extra column
    //            picpath = @"Images\logoexcel.png";

    //            FormatEXCEL excel = new FormatEXCEL();
    //            // Export to Excel using the external DLL
    //            excel.ExportToMSExcelwithlogo(tagloc, ArrHeader, fPath, picpath);

    //            // Check if the file was really created
    //            if (File.Exists(fPath))
    //            {
    //                MessageBox.Show("✅ Report Generated at:\n" + fPath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    //                System.Diagnostics.Process.Start("explorer.exe", exportFolder); // Open folder automatically
    //            }
    //            else
    //            {
    //                MessageBox.Show("⚠️ Export method ran, but the file was NOT found at:\n" + fPath, "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            MessageBox.Show("❌ An error occurred:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //        }
    //        finally
    //        {
    //            Cursor.Current = Cursors.Default;
    //        }
    //    }
    //    catch (Exception ex)
    //    {

    //    }

    //        //if (!Directory.Exists(saveFileDialog1.InitialDirectory))
    //        //    Directory.CreateDirectory(saveFileDialog1.InitialDirectory);


    //        //if (saveFileDialog1.ShowDialog() == DialogResult.OK)
    //        //{
    //        //    string fPath = saveFileDialog1.FileName;

    //        //    string[] ArrHeader = DC.dAHolder[(int)DC.dAName.ReportHeaderPDF].Split(';');
    //        //    ArrHeader = ArrHeader.Where(x => !string.IsNullOrEmpty(x)).ToArray();

    //        //    Array.Resize(ref ArrHeader, ArrHeader.Length + 1); // optional if you add extra column
    //        //    string picpath = @"Images\logoexcel.png";

    //        //    FormatEXCEL excel = new FormatEXCEL();
    //        //    Cursor.Current = Cursors.WaitCursor;

    //        //    if (File.Exists(picpath))
    //        //    {
    //        //        excel.ExportToMSExcelwithlogo(tagloc, ArrHeader, fPath, picpath);
    //        //        MessageBox.Show("Report Generated at " + fPath, "Information");
    //        //    }
    //        //    else
    //        //    {
    //        //        MessageBox.Show("Logo not added. Please add in Images\\logoexcel.png. Excel not Generated");
    //        //    }

    //        //    Cursor.Current = Cursors.Default;
    //        //    this.Refresh();
    //        }


    //private DataTable ReadCSVtoDataTable(string filePath)
    //{
    //    DataTable dt = new DataTable();

    //    using (TextFieldParser parser = new TextFieldParser(filePath, Encoding.UTF8))
    //    {
    //        parser.SetDelimiters(new string[] { "," });
    //        parser.HasFieldsEnclosedInQuotes = true;

    //        // Read header
    //        string[] headers = parser.ReadFields();
    //        foreach (string header in headers)
    //        {
    //            dt.Columns.Add(header.Trim());
    //        }

    //        // Read rows
    //        while (!parser.EndOfData)
    //        {
    //            string[] fields = parser.ReadFields();

    //            // Trim extra fields
    //            if (fields.Length > dt.Columns.Count)
    //                fields = fields.Take(dt.Columns.Count).ToArray();

    //            dt.Rows.Add(fields);
    //        }
    //    }

    //    return dt;
    //}



    private void buttonTagBook_Click(object sender, EventArgs e)
        {
            DC.BookBut = true;
            this.buttonTagCard.BackColor = Color.Transparent;
            this.buttonTagBook.BackColor = Color.Green;
            this.richTextBoxAccNo.Focus();
            DC.afi = 7;
            DC.reas = 0xA2;
            DC.TagOptionFunctionality = "Book";
        }

        private void buttonTagCard_Click(object sender, EventArgs e)
        {
            DC.BookBut = false;
            this.buttonTagCard.BackColor = Color.Green;
            this.buttonTagBook.BackColor = Color.Transparent;
            DC.afi = 194;
            DC.reas = 0xA3;
            this.richTextBoxAccNo.Focus();
            DC.TagOptionFunctionality = "Card";
        }
    }
}
