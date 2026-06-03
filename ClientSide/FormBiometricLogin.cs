using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public partial class FormBiometricLogin : Form
    {
        private readonly DemoSql _sql = new DemoSql();
        private readonly BioMetric_Login _biometric = new BioMetric_Login();
        private Timer _loginTimer;
        private Timer _timeoutTimer;
        private bool _isInitialized;
        FormPassword myFormPass;

        public FormBiometricLogin(string readerId)
        {
            InitializeComponent();
            DC.ReaderID = readerId;
            SetupBiometricLogin();
        }

        private void ShowErrorMessage(string imagePath)
        {
            if (File.Exists(imagePath))
            {
                pictureBox2.Visible = true;
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox2.Image = Image.FromFile(imagePath);
            }
            else
            {
                pictureBox2.Image = null;
            }
        }

        private void SetupBiometricLogin()
        {
            string bioIp = DC.dAHolder[(int)DC.dAName.LoginBio_eIP];
            if (string.IsNullOrEmpty(bioIp))
            {
                ShowErrorMessage(Path.Combine(DC.IMAGEFOLLOC, "IPConfig.gif"));
                this.Hide();
                return;
            }

            if (!_biometric.bio_e.Connect_Net(bioIp, 4370))
            {
                ShowErrorMessage(Path.Combine(DC.IMAGEFOLLOC, "Devicefailed.gif"));
                this.Hide();
                return;
            }

            label1.Visible = pictureBox1.Visible = true;
            label1.Text = "Please place your thumb to authenticate";
            LoadFingerprintImage();

            _isInitialized = _biometric.initInputMethod(this);
            if (_isInitialized)
            {
                StartLoginTimer();
                StartTimeoutTimer();
            }
        }

        private void LoadFingerprintImage()
        {
            string gifPath = Path.Combine(DC.IMAGEFOLLOC, "Fingerprint.gif");
            if (File.Exists(gifPath))
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Image = Image.FromFile(gifPath);
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void StartLoginTimer()
        {
            _loginTimer = new Timer { Interval = 200 };//0.2s
            _loginTimer.Tick += (s, e) => CheckUserAuth();
            _loginTimer.Start();
        }

        //Close app after timeout
        private void StartTimeoutTimer()
        {
            _timeoutTimer = new Timer { Interval = 100000 }; // 100s
            _timeoutTimer.Tick += (s, e) =>
            {
                _timeoutTimer.Stop();
                if (Application.OpenForms.Count == 0)
                {
                    Application.ExitThread();
                }
                else
                {
                    CleanupAndClose();
                }
            };
            _timeoutTimer.Start();
        }

        //private void CheckUserAuth()
        //{
        //    if (DC.Bio_eID != "-")
        //    {
        //        if (_sql.initConnection())
        //        {
        //            if (_sql.sqlFunction("SELECT " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.userrole,"
        //                + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber FROM " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers " +
        //                "WHERE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber = '" + DC.Bio_eID + "'", "SelectPassword") && DC.Sqlsts)
        //            {
        //                DC.GlobalLogInTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //                _sql.sqlFunction("INSERT INTO " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail (" + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.cardnumber,"
        //                    + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.login," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.logout) " +
        //                    "VALUES('" + DC.Bio_eID + "','" + DC.GlobalLogInTime + "', '01/01/1900 00:00:00')", "Insert");
        //                DC.open = true;
        //                DC.Bio_eID = "-";
        //                DC.inputMethodFirstTime = false;
        //                _sql.closeConnection();
        //                CleanupAndClose();
        //                return;

        //            }
        //            _sql.closeConnection();

        //        }
        //        else
        //        {
        //            MessageBox.Show("Server Down");

        //        }
        //    }

        //}

        private void CheckUserAuth()
        {
            if (DC.Bio_eID != "-")
            {
                if (_sql.initConnection())
                {
                    if (_sql.sqlFunction("SELECT " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.userrole,"
                        + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber FROM " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers " +
                        "WHERE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber = '" + DC.Bio_eID + "'", "SelectPassword") && DC.Sqlsts)
                    {
                        DC.GlobalLogInTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        _sql.sqlFunction("INSERT INTO " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail (" + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.cardnumber,"
                            + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.login," + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.logout) " +
                            "VALUES('" + DC.Bio_eID + "','" + DC.GlobalLogInTime + "', '01/01/1900 00:00:00')", "Insert");

                        DC.open = true;
                        DC.Bio_eID = "-";
                        DC.inputMethodFirstTime = false;
                        _sql.closeConnection();
                        _loginTimer?.Stop(); 
                        CleanupAndClose();
                        return;
                    }
                    else
                    {
                        _sql.closeConnection();
                        _loginTimer?.Stop(); 
                        MessageBox.Show("User not found.");
                        DC.Bio_eID = "-";
                        _loginTimer?.Start();
                    }
                }
                else
                {
                    _loginTimer?.Stop(); 
                    MessageBox.Show("Server Down");
                    DC.Bio_eID = "-";
                    _loginTimer?.Start();
                }
            }
        }


        private void CleanupAndClose()
        {
            _loginTimer?.Stop();
            _timeoutTimer?.Stop();
            _timeoutTimer?.Dispose();
            _biometric.unInitInputMethod();
            DisposePictureBox(pictureBox1);
            DisposePictureBox(pictureBox2);
            this.Close();
        }

        private void FormLoginBiometric_FormClosing(object sender, FormClosingEventArgs e)
        {
            _loginTimer?.Stop();
            _timeoutTimer?.Stop();
            _timeoutTimer?.Dispose();
            _biometric.unInitInputMethod();
            DisposePictureBox(pictureBox1);
            DisposePictureBox(pictureBox2);
        }

        private static void DisposePictureBox(PictureBox pictureBox)
        {
            if (pictureBox?.Image != null)
            {
                pictureBox.Image.Dispose();
                pictureBox.Image = null;
            }
            pictureBox?.Dispose();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            CleanupAndClose();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (myFormPass != null)
                myFormPass.Close();
            myFormPass = new FormPassword();
            myFormPass.Show();
            
        }
    }
}


