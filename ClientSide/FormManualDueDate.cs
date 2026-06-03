using Newtonsoft.Json.Linq;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace _2CQR
{
    public partial class FormManualDueDate : Form
    {
        private string dpID;
        private string barcode;
        public string SelectedDueDate { get; private set; }

        public FormManualDueDate(string dpID, string barcode, string title, string currentDueDate)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.dpID = dpID;
            this.barcode = barcode;
        }

        private void FormPopUp_Load(object sender, EventArgs e)
        {
            try
            {
                dateTimePickerManualDatetime.Value = DateTime.Now;
                textBoxDaysCount.Text = "0"; // Default value
                // Initialize event handlers
                dateTimePickerManualDatetime.ValueChanged += DateTimePicker_ValueChanged;
                textBoxDaysCount.TextChanged += textBoxDaysCount_TextChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime selectedDate = dateTimePickerManualDatetime.Value.Date;
                TimeSpan difference = selectedDate - DateTime.Today;
                textBoxDaysCount.Text = difference.Days >= 0 ? difference.Days.ToString() : "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing date change: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnChange_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime newDueDate;
                if (int.TryParse(textBoxDaysCount.Text, out int days) && days >= 0)
                {
                    newDueDate = DateTime.Today.AddDays(days).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                }
                else
                {
                    newDueDate = dateTimePickerManualDatetime.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                }

                string formattedDueDate = newDueDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                if (this.Owner.Text == "FormMain2")
                {
                    // Create or update the JSON structure in DC.manualduedates
                    JObject manualDueDates = JObject.Parse(string.IsNullOrEmpty(DC.manualduedates) ? "{}" : DC.manualduedates);
                    // Store the number of days using the retrieved ItemId as the key
                   
                    if (int.TryParse(textBoxDaysCount.Text, out int days1) && days >= 0)
                    {
                        manualDueDates[this.barcode] = days1;
                        newDueDate = DateTime.Today.AddDays(days1).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                    }
                    else
                    {
                        newDueDate = dateTimePickerManualDatetime.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                    }
                    
                    // Convert the updated JSON object back to a string and store it in DC.manualduedates
                    DC.manualduedates = manualDueDates.ToString();
                    MessageBox.Show("Due date updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SelectedDueDate = dateTimePickerManualDatetime.Value.ToString("dd/MM/yy");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating due date: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool isClearing = false; // Flag to indicate if the clear button is being clicked

        private void textBoxDaysCount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (isClearing)
                    return; // Skip the validation logic if clearing the text box

                if (int.TryParse(textBoxDaysCount.Text, out int days))
                {
                    // Prevent negative values and set to today's date if negative
                    if (days < 0)
                    {
                        textBoxDaysCount.Text = "0";
                        days = 0;
                    }
                    dateTimePickerManualDatetime.Value = DateTime.Today.AddDays(days);
                }
                else
                {
                    // Handle invalid input
                    MessageBox.Show("Please enter a valid number of days.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing days input: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                isClearing = true; // Set the flag before clearing the text box
                textBoxDaysCount.Text = "0";
                dateTimePickerManualDatetime.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing input fields: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isClearing = false; // Reset the flag after clearing the text box
            }
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error closing form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool UpdateManualDueDate(string dpID, string barcode, string dueDate)
        {
            try
            {
                return DC.sipVariantTypeSel.UpdateManualDueDate(dpID, barcode, dueDate);
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Error updating due date: {ex.Message}");
                return false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
