using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public class ButtonVariables
    {
        public Color BackColor = Color.Transparent;
        public Color BorderColor = Color.White;
        public int BorderSize = 5;
        public Font Font = new Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        public Color ForeColor = Color.Black;
        public Padding Margin = new System.Windows.Forms.Padding(2);
        public string Name = "Empty";
        public Size Size = new System.Drawing.Size(198, 41);
        public string Text = "";
        public bool UseVisualStyleBackColor = false;
        public bool Visible = true;
        public bool Enabled = true;
    }

    public class LabelVariables
    {
        public Color BackColor = Color.Transparent;
        public Font Font = new Font("Times New Roman", float.Parse(12.5.ToString()), FontStyle.Bold);
        public Color ForeColor = Color.Black;
        public string Name = "Empty";
        public string Text = "";
        public bool Visible = true;
        public bool Enabled = true;
        public bool AutoSize = false;
    }

    public class CreateControls
    {
        public Control CreatePanel(DataTable dt, string screenname)
        {
            FlowLayoutPanel mainFl = new FlowLayoutPanel();
            mainFl.Name = screenname + "Fl";
            mainFl.FlowDirection = FlowDirection.TopDown;
            mainFl.AutoScroll = true;
            mainFl.Size = new Size(807, 580);
            mainFl.BringToFront();


            foreach (DataRow drow in dt.Rows)
            {
                FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel();
                flowLayoutPanel.Name = screenname + "fl" + drow[1].ToString();
                flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
                flowLayoutPanel.Font = new Font("Times New Roman", float.Parse(11.ToString()), FontStyle.Bold);

                LabelVariables lv = new LabelVariables();
                lv.Name = screenname + "l1" + drow[1].ToString();
                lv.Text = drow[1].ToString();
                flowLayoutPanel.Controls.Add(CreateLabel(lv));

                string name = drow[1].ToString();
                switch (drow[3].ToString())
                {
                    case "T":
                        flowLayoutPanel.Controls.Add(CreateTextBox("textbox" + screenname + drow["bk"].ToString(), drow["text"].ToString()));
                        flowLayoutPanel.Size = new Size(458, 40);
                        break;
                    case "DP":
                        flowLayoutPanel.Controls.Add(CreateDatetimepicker("datetimepicker" + screenname + drow["bk"].ToString(), drow["text"].ToString()));
                        flowLayoutPanel.Size = new Size(458, 40);
                        break;
                    case "CB":
                        flowLayoutPanel.Size = new Size(458, 40);
                        switch (drow["bk"].ToString())
                        {
                            case "dept":
                                flowLayoutPanel.Controls.Add(CreateCombobox("combobox" + screenname + drow["query"].ToString(), drow["query"].ToString(), "department"));
                                break;
                            case "degree":
                                flowLayoutPanel.Controls.Add(CreateCombobox("combobox" + screenname + drow["query"].ToString(), drow["query"].ToString(), "degree"));
                                break;
                            case "hostelname":
                                flowLayoutPanel.Controls.Add(CreateCombobox("combobox" + screenname + drow["query"].ToString(), drow["query"].ToString(), "hostelname"));
                                break;
                            default:
                                break;
                        }

                        //flowLayoutPanel.Controls.Add(CreateCombobox("combobox" + screenname + "department", drow["query"].ToString(), "department"));
                        //flowLayoutPanel.Controls.Add(CreateCombobox("combobox" + screenname + "degree", drow["query"].ToString(), "degree"));
                        //flowLayoutPanel.Controls.Add(CreateCombobox("combobox" + screenname + "hostelname", drow["query"].ToString(), "hostelname"));

                        break;
                    case "RT":
                        flowLayoutPanel.Controls.Add(CreateRichTextBox("richtextbox" + screenname + name));
                        flowLayoutPanel.Size = new Size(458, 65);
                        break;
                    case "LB":
                        flowLayoutPanel.Controls.Add(CreateListBox("listbox" + screenname + name));
                        flowLayoutPanel.Size = new Size(458, 75);
                        break;
                }
                mainFl.Controls.Add(flowLayoutPanel);
            }
            return mainFl;
        }

        private ListBox CreateListBox(string name)
        {
            ListBox control = new ListBox();
            control.AccessibleName = control.Name = name;
            control.Width = 306;
            //   control.Location = new Point(176);
            control.SelectionMode = SelectionMode.MultiExtended;
            return control;
        }

        private RichTextBox CreateRichTextBox(string name)
        {
            RichTextBox control = new RichTextBox();
            control.AccessibleName = control.Name = name;
            control.Width = 306;
            control.Height = 61;
            // control.Location = new Point(176);
            return control;
        }

        private ComboBox CreateCombobox(string name, string query, string column)
        {
            ComboBox combobox = new ComboBox();
            combobox.Name = name;
            combobox.DropDownStyle = ComboBoxStyle.DropDownList;
            // combobox.Width = 150;
            combobox.Width = 306;
            combobox.Height = 29;
            //      combobox.Location = new Point(290);
            // populate the combobox items based on the selected column
          
            

            return combobox;
        }


       

        private DateTimePicker CreateDatetimepicker(string name, string text)
        {
            DateTimePicker control = new DateTimePicker();
            control.AccessibleName = control.Name = name;
            control.Width = 306;
            control.Height = 29;
            control.Format = DateTimePickerFormat.Custom;
            control.CustomFormat = "yyyy-MM-dd";
            control.Text = DateTime.Now.AddYears(1).ToString("yyyy-MM-dd");
            return control;
        }

        private TextBox CreateTextBox(string name, string text)
        {
            TextBox control = new TextBox();
            control.AccessibleName = control.Name = name;
            control.Width = 306;
            control.Height = 29;
            control.Text = text;
            return control;
        }



        public Button CreateButton(ButtonVariables bv)
        {
            Button but = new Button();
            but.BackColor = bv.BackColor;
            but.FlatAppearance.BorderColor = bv.BorderColor;
            but.FlatAppearance.BorderSize = bv.BorderSize;
            but.Font = bv.Font;
            but.ForeColor = bv.ForeColor;
            but.Margin = bv.Margin;
            but.Name = bv.Text;
            but.Size = bv.Size;
            but.Text = bv.Text;
            but.UseVisualStyleBackColor = bv.UseVisualStyleBackColor;
            but.Visible = bv.Visible;
            but.Enabled = bv.Enabled;
            return but;
        }

        public Label CreateLabel(LabelVariables lv)
        {
            Label lab = new Label();
            lab.BackColor = lv.BackColor;
            lab.Font = lv.Font;
            lab.ForeColor = lv.ForeColor;
            lab.Name = lv.Text;
            lab.Text = lv.Text.PadRight(15);
            lab.Visible = lv.Visible;
            lab.Enabled = lv.Enabled;
            lab.AutoSize = lv.AutoSize;
            return lab;
        }


    }
}
