using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MALLO_IT201WM_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                    pictureBox1.Image = Image.FromFile(ofd.FileName);

                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private bool ValidateNumeric(TextBox txt, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(txt.Text) && !double.TryParse(txt.Text, out _))
            {
                MessageBox.Show($"{fieldName} must be a number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt.Clear();
                txt.Focus();
                return false;
            }
            return true;
        }

        private void button2_Click(object sender, EventArgs e)
        {

            var required = new List<Tuple<TextBox, string>>()
            {
                Tuple.Create(employeeNumber, "Employee Number"),
                Tuple.Create(firstName, "First Name"),
                Tuple.Create(surname, "Surname"),
                Tuple.Create(basicPay_ratePerHour, "Basic Pay Rate/Hour"),
                Tuple.Create(basicPay_noOfHoursCutOff, "Basic Pay No. of Hours/Cut Off")
            };

            var missing = required.Where(r => string.IsNullOrWhiteSpace(r.Item1.Text))
                                  .Select(r => r.Item2).ToList();
            if (missing.Any())
            {
                MessageBox.Show("Please fill in the required fields:\n" + string.Join("\n", missing),
                                "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                required.First(r => string.IsNullOrWhiteSpace(r.Item1.Text)).Item1.Focus();
                return;
            }


            //Handling
            if (!ValidateNumeric(basicPay_ratePerHour, "Basic Pay Rate per Hour") ||
                !ValidateNumeric(basicPay_noOfHoursCutOff, "Basic Pay No. of Hours/Cut Off") ||
                !ValidateNumeric(honorarium_ratePerHour, "Honorarium Rate per Hour") ||
                !ValidateNumeric(honorarium_noOfHoursPerCutOff, "Honorarium No. of Hours/Cut Off")||
                !ValidateNumeric(otherIncome_ratePerHour, "Other Income Rate per Hour") ||
                !ValidateNumeric(otherIncome_noOfHoursPerCutOff, "Other Income No. of Hours/Cut Off"))
                return;

            MessageBox.Show("All inputs are valid. Proceeding with calculation...", "Validation Passed",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
