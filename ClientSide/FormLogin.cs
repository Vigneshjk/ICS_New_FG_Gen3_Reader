using System;
using System.Windows.Forms;
using System.Configuration;
using System.IO;
using System.Net.Sockets;
using System.Data.SqlClient;
using System.Drawing;
using System.Data;

namespace _2CQR
{
    public partial class FormLogin : Form
    {
        // To do the SQL Functionality
        DemoSql sql = new DemoSql();

        // To Initialize component
        public FormLogin()
        {
            InitializeComponent();
            try
            {
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC +"BGLogin.png");
            }
            catch
            {

            }
        }

        // On clicking close button
        private void labelClose_Click(object sender, EventArgs e)
        {
            DC.open = false;
            // Close the form
            this.Close();
        }

        // On clicking Login Button
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            LoginCheck();
        }

        private void LoginCheck()
        {
            DC.open = false;
            Cursor.Current = Cursors.WaitCursor;
            // Get the username and store in DataContainer
            DC.usernameDB = this.textBoxUserName.Text;
            // If 2cqr login allow
            if ((this.textBoxUserName.Text == "2cqrapl") && (this.textBoxPassword.Text == "TwoSeeQueAre@23"))
            // if(this.textBoxUserName.Text == "1")
            {
                DC.Systemname = this.textBoxUserName.Text;
                DC.open = true;
                DC.categoryDB = 0xFFFF;
            }
            else if ((this.textBoxUserName.Text == "dev") && (this.textBoxPassword.Text == "dev@123"))
            // if(this.textBoxUserName.Text == "1")
            {
                DC.Systemname = this.textBoxUserName.Text;
                DC.open = true;
                DC.categoryDB = 0xFFFF;
            }
            else if ((this.textBoxUserName.Text == "admin") && (this.textBoxPassword.Text == "admin@123@"))
            // if(this.textBoxUserName.Text == "1")
            {
                DC.Systemname = this.textBoxUserName.Text;
                DC.open = true;
                DC.categoryDB = ulong.Parse(DC.dAHolder[(int)DC.dAName.RoleCategory]);
            }
            // else
            else
            {
                if (sql.initConnection())
                {
                    // Get the username and password and check the login details with SQL Database
                    if (sql.sqlFunction("SELECT " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.userrole," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber FROM " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers WHERE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.username = '" + this.textBoxUserName.Text + "'", "SelectPassword") == true)
                    {
                        HashClass hash = new HashClass();
                        // Check if password hash matches
                        if (hash.md5check(this.textBoxPassword.Text) == true)
                        {
                            // Open the App , enter the login time
                            DC.GlobalLogInTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            sql.sqlFunction("INSERT INTO " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail (" + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.cardnumber," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.login," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.logout) VALUES('" + DC.cardnumberDB + "','" + DC.GlobalLogInTime + "', '01/01/1900 00:00:00')", "Insert");
                            DC.open = true;
                            DC.Systemname = this.textBoxUserName.Text;
                        }
                        else
                        {
                            MessageBox.Show("Invalid Login Credentials");
                        }
                    }

                    sql.closeConnection();
                }

                else
                    MessageBox.Show("Server Down");
            }
            if (DC.open == true)
                // close the form
                this.Close();
            else
            {
                this.textBoxUserName.Clear();
                this.textBoxPassword.Clear();
            }
            Cursor.Current = Cursors.Default;
        }

        private void textBoxPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                LoginCheck();
            }
        }

        private void textBoxUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                LoginCheck();
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
