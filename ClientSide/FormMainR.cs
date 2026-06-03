using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Linq;

namespace _2CQR
{
    public partial class FormMainR : Form
    {
        MySqlL1 sql = new MySqlL1();
        DemoSql demoSql = new DemoSql();

        string[] QName;
        string[] QDetail;
           // Field Constructor
        public FormMainR()
        {
            // Initialize Component
            InitializeComponent();
            DoItFirst();
        }

        // Do this functionality first        
        public void DoItFirst()
        {
            this.WindowState = FormWindowState.Maximized;
            try
            {
                string[] temp = DC.dAHolder[(int)DC.dAName.QReport].Split(';');
                QName = new string[temp.Length / 2];
                QDetail = new string[temp.Length / 2];
                int cnt = 0;
                for (int i = 0; i < temp.Length - 1; i = i + 2)
                {
                    this.comboBoxAttributeKoha.Items.Add(temp[i]);
                    QName[cnt] = temp[i];
                    QDetail[cnt] = temp[i + 1];
                    cnt++;
                }
            }
            catch
            {

            }
            // Load Images
            ImagesLoading();

            bool containsICS = false;
            foreach (var item in this.comboBoxAttributeKoha.Items)
            {
                if (item.ToString().Contains("ICS"))
                {
                    containsICS = true;
                    break;
                }
            }

            string sts;
            if (!containsICS && comboBoxAttributeKoha.Items.Count >1)
            {
                sql.initConnection();
            }
            else
            {
                demoSql.initConnection();
            }

            //if (!this.comboBoxAttributeKoha.Text.Contains("ICS"))
            //{
            //    sql.initConnection();
            //}
            //else
            //{
            //    demoSql.initConnection();               
            //}
            // Resize Controls
            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                DC.SelfServiceResize(control);
            }
        }
        // On changing the index of Koha
        private void comboBoxAttributeKoha_SelectedIndexChanged(object sender, EventArgs e)   
        {
          
        }

        private void sqldatagenerator()
        {
            for (int i = 0; i < QName.Length; i++)
            {
                if (this.comboBoxAttributeKoha.Text == QName[i])
                {
                    // Set the datasource and count and display number of entries
                    //PreRequisiteKohaAccess();
                    string temp = QDetail[i].Replace("#field1#", this.dateTimePickerFrom.Text);
                    temp = temp.Replace("#field2#", this.dateTimePickerTo.Text);
                    temp = temp.Replace("#field3#", this.textBox1.Text);
                    temp = temp.Replace("#field4#", this.textBox2.Text);
                    bool sts = false;
                    if (!this.comboBoxAttributeKoha.Text.Contains("ICS"))
                    {
                        PreRequisiteKohaAccess();
                        sts = sql.MySqlFunction(temp, "SelectFunc");
                    }
                    else
                        sts = (demoSql.sqlFunction(temp, "SelectFunc"));
                   if(sts)
                        UpdateDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
                    else
                        FlushDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
                }
            }
        }

        // Update DataGridView
        public void UpdateDataGrid(DataGridView dataGridView, Label labelCnt)
        {
            // Set the font and style.
            DataGridViewCellStyle style = dataGridView.ColumnHeadersDefaultCellStyle;
            style.Font = new Font(dataGridView.Font.FontFamily, 12F, FontStyle.Bold);
            DataGridViewCellStyle style1 = dataGridView.DefaultCellStyle;
            style1.Font = new Font(dataGridView.Font.FontFamily, 10F, FontStyle.Regular);
            dataGridView.DataSource = DC.ds.Tables[0];
            labelCnt.Text = dataGridView.RowCount.ToString();
        }

        // Flush DataGrid
        public void FlushDataGrid(DataGridView dataGridView, Label labelCnt)
        {
            // Make data source null and count label null
            dataGridView.DataSource = null;
            labelCnt.Text = "0";
        }

        // On clicking Button Export for Koha
        private void buttonExportKoha_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dataGridViewKohaDataBase.Rows.Count > 0)
                {
                    saveFileDialog1 = new SaveFileDialog();
                    saveFileDialog1.InitialDirectory = @"C:\2CQR\ICS";
                    saveFileDialog1.FileName = "Report.pdf";
                    saveFileDialog1.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*";
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        FormatPDF formatPDF = new FormatPDF();
                        Cursor.Current = Cursors.WaitCursor;
                        string[] ArrHeader = DC.dAHolder[(int)DC.dAName.ReportHeaderPDF].Split(';');
                        ArrHeader = ArrHeader.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                        formatPDF.PDF_DataTable2(this.dataGridViewKohaDataBase.DataSource as DataTable, ArrHeader, saveFileDialog1.FileName,"");
                        Cursor.Current = Cursors.Default;
                        this.buttonExportKoha.BackColor = Color.Green;
                        this.Refresh();
                        MessageBox.Show("Report Generated at " + saveFileDialog1.FileName);
                        this.buttonExportKoha.BackColor = Color.Transparent;
                        this.Refresh();
                      //  ViewPDF viewPDF = new ViewPDF(saveFileDialog1.FileName);
                      //  viewPDF.Show();
                    }
                }
            }
            catch(Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
            }
        }

        // Prerequisite before accessing Koha
        public void PreRequisiteKohaAccess()
        {
            // Create a  new dataset. Assign it ti datasource of gridview
            // Make the member null
            DC.ds = new DataSet();
            this.dataGridViewKohaDataBase.DataSource = DC.ds;
            this.dataGridViewKohaDataBase.DataMember = null;
        }


        // To give the issue return count for Koha
        public void KOHAIssueReturnCount(string query)
        {
            PreRequisiteKohaAccess();
            FlushDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
            DC.cntDb = "0";
            if (sql.MySqlFunction(query, "SelectCountFunc"))
                this.labelCountKoha.Text = DC.cntDb;
            else
                this.labelCountKoha.Text = "0";
        }

        // Load Images
        public void ImagesLoading()
        {
            //Load Images
            try
            {
                // Load the image
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG1." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // If image not found in required location
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11003:" + ex.ToString());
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

        private void FormMainR_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonGo_Click(object sender, EventArgs e)
        {
            sqldatagenerator();
        }

        private void buttonExportExcel_Click(object sender, EventArgs e)
        {
            if (this.dataGridViewKohaDataBase.Rows.Count > 0)
            {
                saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    FormatEXCEL formatexcel = new FormatEXCEL();
                    Cursor.Current = Cursors.WaitCursor;
                    string[] ArrHeader = DC.dAHolder[(int)DC.dAName.ReportHeaderPDF].Split(';');
                    ArrHeader = ArrHeader.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                    formatexcel.Excel_DataTable3(this.dataGridViewKohaDataBase.DataSource as DataTable, ArrHeader, saveFileDialog1.FileName);
                    Cursor.Current = Cursors.Default;
                    this.buttonExportKoha.BackColor = Color.Green;
                    this.Refresh();
                    MessageBox.Show("Report Generated at " + saveFileDialog1.FileName);
                    this.buttonExportKoha.BackColor = Color.Transparent;
                    this.Refresh();
                }
            }
        }
    }
}

// To Update label For Koha Reports
/* public void UpdateLabel(bool value, string temp1, string temp2, string temp3)
 {
     this.labelKOHAID.Text = temp1;
     this.labelKOHAName.Text = temp2;
     this.labelKOHADept.Text = temp3;
     this.labelKOHAID.Visible = value;
     this.labelKOHAName.Visible = value;
     this.labelKOHADept.Visible = value;
 }*/

/*    public void BookDetailsKohaQuery(string query, string remove)
    {
        // PreRequisite
        PreRequisiteKohaAccess();
        // Execute Query
        if (sql.MySqlFunction(query, "SelectFunc"))
        {
            // Display the table, with column as per below
            DC.ds.Tables[0].Columns["BookNo"].SetOrdinal(0);
            DC.ds.Tables[0].Columns["Title"].SetOrdinal(1);
            DC.ds.Tables[0].Columns["Author"].SetOrdinal(2);
            DC.ds.Tables[0].Columns["ID"].SetOrdinal(3);
            DC.ds.Tables[0].Columns["Name"].SetOrdinal(4);
            DC.ds.Tables[0].Columns["Dept"].SetOrdinal(5);
            DC.ds.Tables[0].Columns["IssueDate"].SetOrdinal(6);
            DC.ds.Tables[0].Columns["RetDate"].SetOrdinal(7);
            DC.ds.Tables[0].Columns["DueDate"].SetOrdinal(8);
            try
            {
                // Update the requried labeel
                UpdateLabel(true, DC.ds.Tables[0].Rows[0]["BookNo"].ToString(), DC.ds.Tables[0].Rows[0]["Title"].ToString(), DC.ds.Tables[0].Rows[0]["Author"].ToString());
            }
            catch
            {
                UpdateLabel(false, "", "", "");
            }
            // Remove unwanted column in table
            DC.ds.Tables[0].Columns.Remove(remove);
            // Update data grid 
            UpdateDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
        }
        // else flush datagrid
        else
            FlushDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
    }*/
//  sqldataGenerator();
//UpdateLabel(false, "", "", "");

/*if (this.comboBoxAttributeKoha.Text == "Today Return")
{
    string temp = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";
    string temp1 = DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59";
    if (sql.MySqlFunction("SELECT b.title AS Title, b.author AS Author, i.barcode AS BookNo, c.date_due AS DueDate,p.cardnumber AS ID,p.firstname AS Name,p.sort1 AS Dept FROM borrowers p RIGHT JOIN issues c ON (p.borrowernumber = c.borrowernumber)  RIGHT JOIN items i ON (c.itemnumber = i.itemnumber) RIGHT JOIN biblio b ON (i.biblionumber = b.biblionumber) WHERE c.date_due BETWEEN'" + temp + "' AND '" + temp1 + "' ORDER BY c.date_due DESC", "SelectFunc"))
    {
       // DC.ds.Tables[0].Columns["ID"].SetOrdinal(0);
       // DC.ds.Tables[0].Columns["Name"].SetOrdinal(1);
      //  DC.ds.Tables[0].Columns["Dept"].SetOrdinal(2);
      //  DC.ds.Tables[0].Columns["BookNo"].SetOrdinal(3);
     //   DC.ds.Tables[0].Columns["Title"].SetOrdinal(4);
     //   DC.ds.Tables[0].Columns["Author"].SetOrdinal(5);
     //   DC.ds.Tables[0].Columns["DueDate"].SetOrdinal(6);
        UpdateDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
    }
    else
        FlushDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
}
else if (this.comboBoxAttributeKoha.Text == "Actual Return")
{
    PreRequisiteKohaAccess();
    if (sql.MySqlFunction("SELECT b.title AS Title, b.author AS Author, i.barcode AS BookNo, c.date_due AS DueDate,p.cardnumber AS ID,p.firstname AS Name,p.sort1 AS Dept FROM borrowers p RIGHT JOIN issues c ON (p.borrowernumber = c.borrowernumber)  RIGHT JOIN items i ON (c.itemnumber = i.itemnumber) RIGHT JOIN biblio b ON (i.biblionumber = b.biblionumber) WHERE c.date_due <='" + DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59" + "' ORDER BY c.date_due DESC", "SelectFunc"))
    {
        DC.ds.Tables[0].Columns["ID"].SetOrdinal(0);
        DC.ds.Tables[0].Columns["Name"].SetOrdinal(1);
        DC.ds.Tables[0].Columns["Dept"].SetOrdinal(2);
        DC.ds.Tables[0].Columns["BookNo"].SetOrdinal(3);
        DC.ds.Tables[0].Columns["Title"].SetOrdinal(4);
        DC.ds.Tables[0].Columns["Author"].SetOrdinal(5);
        DC.ds.Tables[0].Columns["DueDate"].SetOrdinal(6);
        UpdateDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
    }
    else
        FlushDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
}
else if (this.comboBoxAttributeKoha.Text == "Student Details")
{
    this.textBoxAttributeKoha.Visible = true;
    FlushDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
}
else if (this.comboBoxAttributeKoha.Text == "Book Details")
{
    this.comboBoxAttributeKoha2.Visible = true;
    FlushDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
}
else if (this.comboBoxAttributeKoha.Text == "Issue Count")
{
    KOHAIssueReturnCount("SELECT COUNT(*) from issues WHERE issuedate BETWEEN'" + DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00" + "' AND '" + DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59" + "'ORDER BY issuedate ASC");
}
else if (this.comboBoxAttributeKoha.Text == "Return Count")
{
    KOHAIssueReturnCount("SELECT COUNT(*) from issues WHERE returndate BETWEEN'" + DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00" + "' AND '" + DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59" + "'ORDER BY returndate ASC");
}*/

// On changing the second combobox index of Koha

// On Key Down of textbox attribute of Koha
/*  private void textBoxAttriuteKoha_KeyDown(object sender, KeyEventArgs e)
  {
      if (e.KeyCode == Keys.Enter)
      {
          if (this.comboBoxAttributeKoha2.Text == "BookNo")
          {
              BookDetailsKohaQuery("SELECT b.title AS Title, b.author AS Author, i.barcode AS BookNo, c.issuedate AS IssueDate, c.returndate AS RetDate,c.date_due AS DueDate,p.cardnumber AS ID,p.firstname AS Name, p.sort1 AS Dept FROM borrowers p RIGHT JOIN issues c ON(p.borrowernumber = c.borrowernumber) RIGHT JOIN items i ON (c.itemnumber = i.itemnumber) RIGHT JOIN biblio b ON (i.biblionumber = b.biblionumber) WHERE i.barcode LIKE '" + this.textBoxAttributeKoha.Text + "' ORDER BY c.issuedate ASC", "BookNo");
          }
          else if (this.comboBoxAttributeKoha2.Text == "Title")
          {
              BookDetailsKohaQuery("SELECT b.title AS Title, b.author AS Author, i.barcode AS BookNo, c.issuedate AS IssueDate, c.returndate AS RetDate,c.date_due AS DueDate,p.cardnumber AS ID,p.firstname AS Name, p.sort1 AS Dept FROM borrowers p RIGHT JOIN issues c ON(p.borrowernumber = c.borrowernumber) RIGHT JOIN items i ON (c.itemnumber = i.itemnumber) RIGHT JOIN biblio b ON (i.biblionumber = b.biblionumber) WHERE b.title LIKE '%" + this.textBoxAttributeKoha.Text + "%' ORDER BY c.issuedate ASC", "Title");

          }
          else if (this.comboBoxAttributeKoha2.Text == "Author")
          {
              BookDetailsKohaQuery("SELECT b.title AS Title, b.author AS Author, i.barcode AS BookNo, c.issuedate AS IssueDate, c.returndate AS RetDate,c.date_due AS DueDate,p.cardnumber AS ID,p.firstname AS Name, p.sort1 AS Dept FROM borrowers p RIGHT JOIN issues c ON(p.borrowernumber = c.borrowernumber) RIGHT JOIN items i ON (c.itemnumber = i.itemnumber) RIGHT JOIN biblio b ON (i.biblionumber = b.biblionumber) WHERE b.author LIKE '%" + this.textBoxAttributeKoha.Text + "%' ORDER BY c.issuedate ASC", "Author");
          }
          else
          {
              PreRequisiteKohaAccess();
              if (sql.MySqlFunction("SELECT b.title AS Title, b.author AS Author, i.barcode AS BookNo, c.issuedate AS IssueDate, c.returndate AS RetDate,c.date_due AS DueDate,p.cardnumber AS ID1,p.firstname AS Name1, p.sort1 AS Dept1 FROM borrowers p RIGHT JOIN issues c ON(p.borrowernumber = c.borrowernumber) RIGHT JOIN items i ON (c.itemnumber = i.itemnumber) RIGHT JOIN biblio b ON (i.biblionumber = b.biblionumber) WHERE p.cardnumber ='" + this.textBoxAttributeKoha.Text + "' ORDER BY c.issuedate ASC", "SelectFunc"))
              {
                  DC.ds.Tables[0].Columns["BookNo"].SetOrdinal(0);
                  DC.ds.Tables[0].Columns["Title"].SetOrdinal(1);
                  DC.ds.Tables[0].Columns["Author"].SetOrdinal(2);
                  DC.ds.Tables[0].Columns["IssueDate"].SetOrdinal(3);
                  DC.ds.Tables[0].Columns["RetDate"].SetOrdinal(4);
                  DC.ds.Tables[0].Columns["DueDate"].SetOrdinal(5);
                  DC.ds.Tables[0].Columns["ID1"].SetOrdinal(6);
                  DC.ds.Tables[0].Columns["Name1"].SetOrdinal(7);
                  DC.ds.Tables[0].Columns["Dept1"].SetOrdinal(8);
                  try
                  {
                      UpdateLabel(true, DC.ds.Tables[0].Rows[0]["ID1"].ToString(), DC.ds.Tables[0].Rows[0]["Name1"].ToString(), DC.ds.Tables[0].Rows[0]["Dept1"].ToString());
                  }
                  catch
                  {
                      UpdateLabel(false, "", "", "");
                  }
                  DC.ds.Tables[0].Columns.Remove("ID1");
                  DC.ds.Tables[0].Columns.Remove("Name1");
                  DC.ds.Tables[0].Columns.Remove("Dept1");
                  UpdateDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
              }
              else
                  FlushDataGrid(this.dataGridViewKohaDataBase, this.labelCountKoha);
          }
          this.comboBoxAttributeKoha2.Text = "Select";
          this.comboBoxAttributeKoha2.Visible = false;
          this.textBoxAttributeKoha.Clear();
          this.textBoxAttributeKoha.Visible = false;
      }
  }*/
