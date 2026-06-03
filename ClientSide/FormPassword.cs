using System;
using System.Windows.Forms;
using System.Drawing;

namespace _2CQR
{
    public partial class FormPassword : Form
    {
        // Field Constructor
        public FormPassword()
        {
            // Initialize component
            InitializeComponent();
            DoItFirst();
        }

        // Do it first functionality
        public void DoItFirst()
        {
            this.textBoxPassword.Text = "";
            // Try Loading the image
            try
            {
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGPassword." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // If Image not found
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC,"EFoPa1001:"+ ex.ToString());
            }
        }


        // On pressing Key 
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                keyDownFunc();
            }
        }

        public void keyDownFunc()
        {
            // If Form Config 1 password
            if (this.textBoxPassword.Text == "270811")
            {
                // If FormConfig1 button is clicked
                if (DC.FormConfig == 1)
                {
                    // Open
                    var myForm = new FormConfig1();
                    myForm.Show();
                }
            }
            // Else if Form Config 2 password
            else if (this.textBoxPassword.Text == "24683579456")
            {
                // If FormConfig2 button is clicked
                if (DC.FormConfig == 2)
                {
                    // Open
                    var myForm = new FormConfig2();
                    myForm.Show();
                }
            }
            // else if Form Config 3 password
            else if (this.textBoxPassword.Text == "002002")
            {
                // If FormConfig3 button is clicked
                if (DC.FormConfig == 3)
                {
                    // Open
                    var myForm = new FormConfig3();
                    myForm.Show();
                }
            }
            else if (this.textBoxPassword.Text == "400")
            {

                Form fc1 = Application.OpenForms["FormMainA1"];
                if (fc1 != null)
                    fc1.Close();
                // If close and Exit Button pressed
                if (DC.FormConfig == 400)
                {
                    //Exit the application
                    Form fc = Application.OpenForms["FormMain0"];
                    if (fc != null)
                        fc.Close();
                }
            }
            else if (this.textBoxPassword.Text == "921")
            {
                // If close and Exit Button pressed
                if (DC.FormConfig == 400)
                {
                    var myForm = new FormBioEnroll();
                    myForm.Show();
                }
            }
            else if (this.textBoxPassword.Text == "12345")
            {
                // If close and Exit Button pressed
                if (DC.FormConfig == 400)
                {
               //     var myForm = new FormReport();
               //     myForm.Show();
                }
            }
            else if (this.textBoxPassword.Text == "1000")
            {
                AppSetting.SetAppSetting("KeyLoginAuth", "cbzVLUYu+xo=");
                MessageBox.Show("Restart Application to Login Username and Password");
                Application.ExitThread();
               
            }
            // else
            else
            {
                // Do nothing
            }
            // Make the textbox null
            this.textBoxPassword.Text = null;
            DC.FormConfig = 0;
            // Close the Form
            this.Close();
        }

        #region NumberClicking

        private void label1N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "1";
            this.textBoxPassword.Enabled = false;
        }

        private void label2N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "2";
            this.textBoxPassword.Enabled = false;
        }

        private void label3N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "3";
            this.textBoxPassword.Enabled = false;
        }

        private void label4N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "4";
            this.textBoxPassword.Enabled = false;
        }

        private void label5N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "5";
            this.textBoxPassword.Enabled = false;
        }

        private void label6N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "6";
            this.textBoxPassword.Enabled = false;
        }

        private void label7N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "7";
            this.textBoxPassword.Enabled = false;
        }

        private void label8N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "8";
            this.textBoxPassword.Enabled = false;
        }

        private void label9N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "9";
            this.textBoxPassword.Enabled = false;
        }

        private void label0N_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            this.textBoxPassword.Text += "0";
            this.textBoxPassword.Enabled = false;
        }

        #endregion

        private void labelEnterN_Click(object sender, EventArgs e)
        {
            keyDownFunc();
        }

        private void labelBackN_Click(object sender, EventArgs e)
        {
            this.textBoxPassword.Enabled = true;
            if (this.textBoxPassword.TextLength > 0)
            {
                this.textBoxPassword.Text = this.textBoxPassword.Text.Remove(this.textBoxPassword.TextLength - 1);
            }
            this.textBoxPassword.Enabled = false;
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

    }
}
