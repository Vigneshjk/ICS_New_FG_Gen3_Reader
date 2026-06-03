using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Drawing.Drawing2D;
using System.Printing;
using System.Data;
using System.Text;
using System.IO;

namespace _2CQR
{
    public partial class FormMainSes : Form
    {
        DemoSql sql = new DemoSql();
        private static int noOfBut = 10; // Total -1
        private string selectedUsername;
        private string tempPassword;
        private string currentPassword;
        UInt64 tempCategory = 0;

        // Field Constructor
        public FormMainSes()
        {
            // Initialize Component
            InitializeComponent();
            DoItFirst();
        }

        // Do this functionality first        
        public void DoItFirst()
        {
            this.WindowState = FormWindowState.Maximized;
            // Load Images
            ImagesLoading();
            Load_Session();
            // Resize Controls
            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                DC.SelfServiceResize(control);
            }
        }

        private void Load_Session()
        {
            try
            {
                if (sql.sqlFunction("Select UserName from ICSusers", "SelectFunc"))
                {
                    if (DC.ds != null && DC.ds.Tables[0] != null)
                    {
                        dataGridView_Session.DataSource = DC.ds.Tables[0];
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Err:" + ex.ToString());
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

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            // Make category as Circulation Staff

            // Check if all the Boxes are filled
            // Check if all the Boxes are filled
            if (string.IsNullOrEmpty(this.textBoxPassword.Text) ||
    string.IsNullOrEmpty(this.textBoxConfirmPassword.Text) ||
    string.IsNullOrEmpty(this.textBoxStaffID.Text) ||
    string.IsNullOrEmpty(this.textBoxUsername.Text))
            {
                MessageBox.Show("All credentials are not filled. Please fill all the boxes");
            }
            // else if password is incorrect
            else if (this.textBoxPassword.Text != this.textBoxConfirmPassword.Text)
            {
                this.textBoxPassword.Clear();
                this.textBoxConfirmPassword.Clear();
                MessageBox.Show("Password Incorrect");
            }
            // else
            else
            {
                tempCategory = 0;
                for (int cnt = 0; cnt < noOfBut; cnt++)
                {
                    if (this.listBoxCategory.GetSelected(cnt))
                        tempCategory |= (UInt64)Math.Pow(2, cnt);
                }
                // Hash the password and store in database
                MD5 md5Hash = MD5.Create();
                HashClass hash = new HashClass();
                
                if (sql.initConnection())
                {
                    if (this.buttonAdd.Text == "Add")
                    {
                        tempPassword = hash.GetMd5Hash(md5Hash, this.textBoxPassword.Text);
                        // Check if the card number is not present
                        if (sql.sqlFunction("SELECT * FROM " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers WHERE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber = '" + this.textBoxStaffID.Text + "' or " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.username = '" + this.textBoxUsername.Text + "'", "Select"))
                        {
                            if (DC.Sqlsts == false)
                            {
                                string tempTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                // Insert into Table
                                if (sql.sqlFunction("INSERT INTO " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers (" + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.username," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.userrole) VALUES('" + this.textBoxStaffID.Text + "','" + this.textBoxUsername.Text + "','" + tempPassword + "','" + tempCategory.ToString() + "')", "Insert") == true)
                                {
                                    if (DC.Sqlsts == true)
                                    {
                                        MessageBox.Show("Added Successfully");
                                        this.textBoxStaffID.Text = this.textBoxUsername.Text = this.textBoxPassword.Text = this.textBoxConfirmPassword.Text = "";
                                        this.listBoxCategory.SelectedIndex = -1;
                                        tempCategory = 0;
                                    }
                                    else
                                        MessageBox.Show("Adding Failed");
                                }
                                else
                                {
                                    MessageBox.Show("Adding Failed");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Adding Failed");
                            }

                        }
                        else
                        {
                            MessageBox.Show("Adding Failed/ PatronId or Username already exists");

                        }
                    }
                    if (this.buttonAdd.Text == "Edit")
                    {
                        if (this.textBoxPassword.Text != currentPassword)
                        {
                            tempPassword = hash.GetMd5Hash(md5Hash, this.textBoxPassword.Text);
                        }
                        else
                        {
                            tempPassword = currentPassword;
                        }

                        if (sql.sqlFunction("SELECT * FROM " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers WHERE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber = '" + this.textBoxStaffID.Text + "' AND " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.username = '" + this.textBoxUsername.Text + "'", "Select"))
                        {
                            if (DC.Sqlsts == true)
                            {

                                if (sql.sqlFunction("UPDATE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers SET " +
           DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.username ='" + this.textBoxUsername.Text + "', " +
           DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password ='" + tempPassword + "', " +
           DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.userrole ='" + tempCategory.ToString() + "' " +
           "WHERE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber = '" + this.textBoxStaffID.Text + "' " +
           "AND (" + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password IS NOT NULL " +
           "AND " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password != '')", "Update") == true)
                                {
                                    if (DC.Sqlsts == true)
                                    {
                                        MessageBox.Show("Edited Successfully");
                                        this.textBoxStaffID.Text = this.textBoxUsername.Text = this.textBoxPassword.Text = this.textBoxConfirmPassword.Text = "";
                                        this.listBoxCategory.SelectedIndex = -1;
                                        tempCategory = 0;
                                    }
                                    else
                                    {
                                        MessageBox.Show("Editing Failed");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Editing Failed");
                                }
                                 
                            }
                            else
                            {
                                MessageBox.Show("Editing Failed/ PatronId or Username already exists");
                            }
                        }
                    }
                    this.buttonAdd.Text = "Add";
                    sql.closeConnection();
                }
                else
                {
                    MessageBox.Show("SQL Connection Failed");
                }
                    
                }

                Load_Session();
                Cursor.Current = Cursors.Default;
            }
        

        private void buttonClear_Click(object sender, EventArgs e)
        {
            this.buttonAdd.Text = "Add";
            this.textBoxStaffID.Text = this.textBoxUsername.Text = this.textBoxPassword.Text = this.textBoxConfirmPassword.Text = "";
            this.listBoxCategory.SelectedIndex = -1;
            tempCategory = 0;
        }

        private void dataGridView_Session_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;
            MD5 md5Hash = MD5.Create();
            HashClass hash = new HashClass();

            if (e.ColumnIndex == 1)
            {
                if (MessageBox.Show(this, "Are you sure want to update this User?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    selectedUsername = dataGridView_Session.Rows[e.RowIndex].Cells[0].Value.ToString();
                    string query = "SELECT * FROM ICSusers WHERE username = '" + selectedUsername + "'";
                    string query1 = "SELECT " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.userrole," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber FROM " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers WHERE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.username = '" + selectedUsername + "'";

                    DC.categoryDB = ulong.Parse(DC.dAHolder[(int)DC.dAName.RoleCategory]);
                    if (sql.sqlFunction(query, "SelectFunc"))
                    {
                        if (DC.ds.Tables.Count > 0 && DC.ds.Tables[0].Rows.Count > 0)
                        {
                            string username = DC.ds.Tables[0].Rows[0]["username"].ToString();
                            this.textBoxUsername.Text = username;


                        }
                    }
                    if (sql.sqlFunction(query1, "SelectPassword"))
                    {
                        if (DC.ds.Tables.Count > 0 && DC.ds.Tables[0].Rows.Count > 0)
                        {
                            string cardnumber = DC.ds.Tables[0].Rows[0]["cardnumber"].ToString();
                            this.textBoxStaffID.Text = cardnumber;

                            currentPassword = DC.ds.Tables[0].Rows[0]["password"].ToString();
                           

                            this.textBoxPassword.Text = currentPassword;
                            this.textBoxConfirmPassword.Text = currentPassword;

                            string userrole = DC.ds.Tables[0].Rows[0]["userrole"].ToString();
                            if (ulong.TryParse(userrole, out tempCategory))
                            {
                                this.listBoxCategory.ClearSelected();
                                for (int cnt = 0; cnt < noOfBut; cnt++)
                                {
                                    if ((tempCategory & (ulong)Math.Pow(2, cnt)) != 0)
                                    {
                                        this.listBoxCategory.SetSelected(cnt, true);
                                    }
                                }
                            }

                        }
                        this.buttonAdd.Text = "Edit";
                    }
                }
            }
            else if (e.ColumnIndex == 2)
            {
                if (MessageBox.Show(this, "Are you sure want to delete this User?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (sql.sqlFunction("Delete from ICSusers where username='" + dataGridView_Session.Rows[e.RowIndex].Cells[0].Value + "'", "Delete"))
                    {
                        Load_Session();
                    }
                }
            }
          }

       
    }
    }



