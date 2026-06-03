using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Data.SqlClient;
using System.IO;

namespace _2CQR
{
    public partial class FormMainPR : Form
    {
        SqlDataAdapter adapt = new SqlDataAdapter();
        DataSet ds = new DataSet();
        DemoSql sql = new DemoSql();

        string SSQL = "";
        string AppPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        public FormMainPR()
        {
            InitializeComponent();
            try
            {
                this.WindowState = FormWindowState.Maximized;
                this.dateTimePickerFrom.Text = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";
                this.dateTimePickerTo.Text = DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:00";
                // Resize Controls
                foreach (Control control in this.Controls)
                {
                    DC.resizeFlag = false;
                    DC.SelfServiceResize(control);
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ESSRPD001:-" + " Load Reports Error" + ex.ToString());
            }
        }

        private void FormReportPayment_Load(object sender, EventArgs e)
        {
            try
            {
                textBoxcardno.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBoxcardno.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

                //      Load_Data_To_Suggest(textBoxcardno, "payment", "cardnumber");

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ESMSRE002:-" + " Load Reports Failed" + ex.ToString());
            }
        }

        private void buttonGo_Click(object sender, EventArgs e)
        {
            SqlDataGenerator();
        }

        private void SqlDataGenerator()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                string temp1 = this.dateTimePickerFrom.Text;
                string temp2 = this.dateTimePickerTo.Text;
                DataTable dataTable = new DataTable();
                SSQL = "";
                SSQL = "Select cardnumber,name,fine,paymentid,payment_sts,last_modified_at,last_modified_by from payment  Where last_modified_at >=   '" + temp1 + "'  And last_modified_at <=  '" + temp2 + "' ";
                if (this.textBoxcardno.Text != null && this.textBoxcardno.Text != "")
                {
                    string[] textArray1 = new string[] { SSQL, "and cardnumber = '", textBoxcardno.Text, "'" };
                    SSQL = string.Concat(textArray1);
                }
                if (comboBoxstatus.SelectedIndex > 0)
                {
                    string[] textArray1 = new string[] { SSQL, "and payment_sts = '", comboBoxstatus.Text, "'" };
                    SSQL = string.Concat(textArray1);
                }

                dataTable = sql.GetDetails(SSQL);
                if (dataTable != null)
                {
                    ds = new DataSet();
                    if (!dataTable.Columns.Contains("SNo"))
                    {
                        // Add the new "SN" column as the first column in the DataTable
                        dataTable.Columns.Add("SNo", typeof(int)).SetOrdinal(0);

                        // Set the initial value for the serial number
                        int serialNo = 1;

                        // Loop through each row in the DataTable and set the serial number
                        foreach (DataRow row in dataTable.Rows)
                        {
                            row["SNo"] = serialNo++;
                        }
                    }
                    ds.Tables.Add(dataTable);
                    UpdateDataGrid(dataGridViewDataBase, labelCount);
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ESMSRE004:-" + " SqlDataGenerator Failed." + ex.ToString());
            }
        }

        private void UpdateDataGrid(DataGridView dataGridViewDataBase, Label labelCount)
        {
            // Set the font and style.
            DataGridViewCellStyle style = dataGridViewDataBase.ColumnHeadersDefaultCellStyle;
            style.Font = new Font(dataGridViewDataBase.Font.FontFamily, 12F, FontStyle.Bold);
            DataGridViewCellStyle style1 = dataGridViewDataBase.DefaultCellStyle;
            style1.Font = new Font(dataGridViewDataBase.Font.FontFamily, 10F, FontStyle.Regular);

            dataGridViewDataBase.DataSource = ds.Tables[0];
            labelCount.Text = dataGridViewDataBase.RowCount.ToString();
        }



        private void buttonExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dataGridViewDataBase.Rows.Count > 0)
                {
                    saveFileDialog1 = new SaveFileDialog();
                    saveFileDialog1.InitialDirectory = AppPath + @"\Report_Documents\_EXCEL";
                    if (!System.IO.Directory.Exists(saveFileDialog1.InitialDirectory))
                    {
                        System.IO.Directory.CreateDirectory(saveFileDialog1.InitialDirectory);
                    }
                    saveFileDialog1.Filter = "EXCEL files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                    saveFileDialog1.FileName = "Report_XL" + DateTime.Now.ToString("yyyy_MM_ddHHmmss") + ".xlsx";
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string fPath = saveFileDialog1.FileName;
                        FormatEXCEL excel = new FormatEXCEL();
                        Cursor.Current = Cursors.WaitCursor;
                        string[] ArrHeader = DC.dAHolder[(int)DC.dAName.ReportHeaderPDF].Split(';');
                        ArrHeader = ArrHeader.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                        string dateRangeHeader = "Date From " + dateTimePickerFrom.Value.ToString("dd-MM-yyyy") + " To " + dateTimePickerTo.Value.ToString("dd-MM-yyyy");
                        string fontSize = "10";

                        // Combine the new header element with the font size
                        string newHeaderElement = dateRangeHeader + "^" + fontSize;

                        // Append the new header element to the existing headers
                        Array.Resize(ref ArrHeader, ArrHeader.Length + 1);
                        ArrHeader[ArrHeader.Length - 1] = newHeaderElement;
                        string picpath = @"Images\logoexcel.png";
                        if (File.Exists(picpath))
                        {
                            excel.ExportToMSExcelwithlogo(this.dataGridViewDataBase.DataSource as DataTable, ArrHeader, fPath, picpath);
                            Cursor.Current = Cursors.Default;
                            this.buttonExcel.BackColor = Color.Green;
                            this.Refresh();
                            MessageBox.Show("Report Generated at " + fPath, "information");
                            this.buttonExcel.BackColor = Color.Transparent;
                            this.Refresh();
                        }
                        else
                            MessageBox.Show("Logo not added.Please add in Images\\logoexcel.png. Excel not Generated");
                    }

                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ESMSRE007:-" + " Excel Excel Failed." + ex.ToString());
            }
        }

        private void buttonPdf_Click(object sender, EventArgs e)
        {
            try
            {

                if (this.dataGridViewDataBase.Rows.Count > 0)
                {
                    saveFileDialog1 = new SaveFileDialog();
                    saveFileDialog1.InitialDirectory = AppPath + @"\Report_Documents\_PDF";
                    if (!System.IO.Directory.Exists(saveFileDialog1.InitialDirectory))
                    {
                        System.IO.Directory.CreateDirectory(saveFileDialog1.InitialDirectory);
                    }
                    saveFileDialog1.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*";
                    saveFileDialog1.FileName = "Report_PDF" + DateTime.Now.ToString("yyyy_MM_ddHHmmss") + ".pdf";
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string fPath = saveFileDialog1.FileName;
                        FormatPDF pdf = new FormatPDF();
                        Cursor.Current = Cursors.WaitCursor;
                        string[] ArrHeader = DC.dAHolder[(int)DC.dAName.ReportHeaderPDF].Split(';');
                        ArrHeader = ArrHeader.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                        string dateRangeHeader = "Date From " + dateTimePickerFrom.Value.ToString("dd-MM-yyyy") + " To " + dateTimePickerTo.Value.ToString("dd-MM-yyyy");
                        string fontSize = "10";

                        // Combine the new header element with the font size
                        string newHeaderElement = dateRangeHeader + "^" + fontSize;

                        // Append the new header element to the existing headers
                        Array.Resize(ref ArrHeader, ArrHeader.Length + 1);
                        ArrHeader[ArrHeader.Length - 1] = newHeaderElement;
                        string picpath = @"Images\logopdf.png";
                        if (File.Exists(picpath))
                        {
                            pdf.PDF_withlogo(this.dataGridViewDataBase.DataSource as DataTable, ArrHeader, fPath, picpath);

                            Cursor.Current = Cursors.Default;
                            this.buttonPdf.BackColor = Color.Green;
                            this.Refresh();
                            MessageBox.Show("Report  Generated at : " + fPath);
                            this.buttonPdf.BackColor = Color.Transparent;
                            this.Refresh();
                        }
                        else
                            MessageBox.Show("Logo not added.Please add in Images\\logopdf.png. PDF not Generated");
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ESMSRE008:-" + " Export PDF Failed." + ex.ToString());
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            this.labelCount.Text = string.Empty;
            this.textBoxcardno.Text = string.Empty;
            this.dateTimePickerFrom.Text = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";
            this.dateTimePickerTo.Text = DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:00";
            this.comboBoxstatus.Text = string.Empty;
            FlushDataGrid(dataGridViewDataBase, labelCount);
        }

        private void FlushDataGrid(DataGridView dataGridViewDataBase, Label labelCount)
        {
            // Make data source null and count label null
            dataGridViewDataBase.DataSource = null;
            labelCount.Text = "0";
        }
    }
}
