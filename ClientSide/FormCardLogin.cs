using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public partial class FormCardLogin : Form
    {
        private readonly DemoSql _sql = new DemoSql();
        private readonly CardReaderLogin _card = new CardReaderLogin();

        private Timer _loginTimer;
        private Timer _timeoutTimer;

        private bool _isInitialized;
        private string _lastReadCard = "-";

        FormPassword myFormPass;

        public FormCardLogin(string readerId)
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            labelAuthenticateInfo.Text = "Please place your card to authenticate";
            pictureBoxCardImage.Visible = true;

            LoadCardImage();

            // Do heavy work AFTER form is shown
            this.Shown += FormCardLogin_Shown;
        }

        // ---------------- FORM SHOWN ----------------

        private async void FormCardLogin_Shown(object sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                _isInitialized = _card.initInputMethod(this);
            });

            if (_isInitialized)
            {
                StartLoginTimer();
                StartTimeoutTimer();
            }
            else
            {
                labelAuthenticateInfo.Text =
                    string.IsNullOrEmpty(DC.errMsg)
                    ? "Card reader not initialized properly"
                    : DC.errMsg;
            }
        }

        // ---------------- TIMERS ----------------

        private void StartLoginTimer()
        {
            _loginTimer = new Timer { Interval = 500 }; // optimized
            _loginTimer.Tick += (s, e) => CheckUserAuth();
            _loginTimer.Start();
        }

        private void StartTimeoutTimer()
        {
            _timeoutTimer = new Timer { Interval = 100000 }; // 100 sec
            _timeoutTimer.Tick += (s, e) =>
            {
                _timeoutTimer.Stop();
                CleanupAndClose();
            };
            _timeoutTimer.Start();
        }

        // ---------------- AUTH LOGIC ----------------

        private void CheckUserAuth()
        {
            _card.readId();

            // No card present
            if (string.IsNullOrEmpty(DC.dpID) || DC.dpID == "-")
            {
                if (_lastReadCard != "-")
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Card not tagged - Unprogrammed");
                }

                _lastReadCard = "-";
                return;
            }

            // Same card still present
            if (DC.dpID == _lastReadCard)
                return;

            // New card detected
            _lastReadCard = DC.dpID;
            ValidateCard(DC.dpID);
        }

        private void ValidateCard(string cardNo)
        {
            _loginTimer.Stop();

            if (!_sql.initConnection())
            {
                MessageBox.Show("Server Down");
                ResetCardState();
                _loginTimer.Start();
                return;
            }

            bool userFound =
                _sql.sqlFunction(
                    "SELECT " +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.password," +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.userrole," +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber FROM " +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers WHERE " +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..ICSusers.cardnumber = '" + cardNo + "'",
                    "SelectPassword"
                ) && DC.Sqlsts;

            if (userFound)
            {
                DC.GlobalLogInTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                _sql.sqlFunction(
                    "INSERT INTO " +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail (" +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.cardnumber," +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.login," +
                    DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.logout) VALUES('" +
                    cardNo + "','" + DC.GlobalLogInTime + "', '01/01/1900 00:00:00')",
                    "Insert"
                );

                DC.open = true;
                CleanupAndClose();
            }
            else
            {
                MessageBox.Show("User not found");
                ResetCardState();
                _loginTimer.Start();
            }

            _sql.closeConnection();
        }

        private void ResetCardState()
        {
            DC.dpID = "-";
            _lastReadCard = "-";
        }

        // ---------------- CLEANUP ----------------

        private void CleanupAndClose()
        {
            _loginTimer?.Stop();
            _timeoutTimer?.Stop();
            _timeoutTimer?.Dispose();

            _card.unInitInputMethod();
            DisposePictureBox(pictureBoxCardImage);

            this.Close();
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

        // ---------------- UI ----------------

        private void LoadCardImage()
        {
            try
            {
                string imagePath = Path.Combine(DC.IMAGEFOLLOC, "CardLogin."+ DC.dAHolder[(int)DC.dAName.ImageFormat]);

                if (!File.Exists(imagePath))
                {
                    labelAuthenticateInfo.Text = "Card image not found";
                    return;
                }

                using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    pictureBoxCardImage.Image = Image.FromStream(fs);
                }

                pictureBoxCardImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading image:\n" + ex.Message,
                    "Image Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            myFormPass?.Close();
            myFormPass = new FormPassword();
            myFormPass.Show();
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            CleanupAndClose();
        }
    }
}
