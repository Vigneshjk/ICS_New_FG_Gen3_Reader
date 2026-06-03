using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public partial class FormPolicy : Form
    {
        // EXISTING VARIABLE (unchanged)
        public string SelectedPolicy = string.Empty;
        private Dictionary<string, string> policyMap = new Dictionary<string, string>();

        private OrientalL1 oriental = new OrientalL1();

        public FormPolicy()
        {
            InitializeComponent();
            DoItFirst();
        }

        // ===================== FORM INIT =====================
        public void DoItFirst()
        {
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.ControlBox = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.TopMost = true;

            comboBoxPolicyTypes.DropDownStyle = ComboBoxStyle.DropDownList;
            panelPolicyConfirmation.Visible = false;

            ImagesLoading();

            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                DC.SelfServiceResize(control);
            }

            // 🔥 IMPORTANT – async load (no UI freeze)
            _ = LoadPoliciesAsync();
        }

        // ===================== IMAGE LOAD =====================
        public void ImagesLoading()
        {
            try
            {
                this.BackgroundImage = Image.FromFile(
                    DC.IMAGEFOLLOC + "BG1." + DC.dAHolder[(int)DC.dAName.ImageFormat]
                );
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11003:" + ex);
            }
        }

        // ===================== ASYNC POLICY LOAD =====================
        private async Task LoadPoliciesAsync()
        {
            try
            {
                // Optional placeholder
                comboBoxPolicyTypes.Items.Clear();
                comboBoxPolicyTypes.Items.Add("Loading...");
                comboBoxPolicyTypes.SelectedIndex = 0;

                List<PolicyItem> policyList =
                    await Task.Run(() => OrientalL1.GetAllPolicies(DC.dpID));

                if (policyList == null || policyList.Count == 0)
                    return;

                comboBoxPolicyTypes.Invoke(new Action(() =>
                {
                    comboBoxPolicyTypes.Items.Clear();
                    policyMap.Clear();

                    foreach (PolicyItem p in policyList)
                    {
                        if (!string.IsNullOrWhiteSpace(p.name))
                        {
                            string policyName = p.name.Trim();
                            comboBoxPolicyTypes.Items.Add(policyName);
                            policyMap[policyName] = p.PolicyId;
                        }
                    }

                    comboBoxPolicyTypes.SelectedIndex = -1;
                }));
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Policy Load Error:" + ex);
            }
        }

        // ===================== BUTTON EVENTS =====================
        private void buttonPolicySelect_Click(object sender, EventArgs e)
        {
            if (comboBoxPolicyTypes.SelectedItem == null)
                return;

            panelPolicyConfirmation.Visible = true;
        }

        private void buttonPolicySelectYes_Click(object sender, EventArgs e)
        {
            if (comboBoxPolicyTypes.SelectedItem == null)
                return;

            string selectedName = comboBoxPolicyTypes.SelectedItem.ToString();

            if (!policyMap.ContainsKey(selectedName))
                return;

            // ✅ Store PolicyId globally
            DC.SelectedPolicy = policyMap[selectedName];

            panelPolicyConfirmation.Visible = false;

            if (DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y")
            {
                DC.notify = "FormMain2";
                this.Close();
            }
            else
            {
                DC.notify = "FormMain3";
                this.Close();
            }
        }

        private void buttonPolicySelectNo_Click(object sender, EventArgs e)
        {
            panelPolicyConfirmation.Visible = false;
        }
    }

    // ===================== API MODELS =====================
    public class PolicyApiResponse
    {
        public Dictionary<string, PolicyItem> data { get; set; }
        public string success { get; set; }
        public string status { get; set; }
        public string message { get; set; }
    }

    public class PolicyItem
    {
        public string PolicyId { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string NumberOfResources { get; set; }
        public string NumberOfDays { get; set; }
        public string PerDayFine { get; set; }
        public string ResourceDamagedCost { get; set; }
        public string NumberOfRenewalOfSameIssueResource { get; set; }
        public string ResourceLostCost { get; set; }
    }
}
