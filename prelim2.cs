using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox31_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                double ratePerHour = double.Parse(txtBasicRatePerHour.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid numeric value for Basic Rate per Hour.", "Input Error");
                txtBasicRatePerHour.Focus();
            }
            try
            {
                double otherRate = Convert.ToDouble(txtOtherIncomeRate.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input in Other Income Rate. Please enter numbers only.", "Error");
                txtOtherIncomeRate.Clear();
            }
            if (txtFirstName.Text == "" || txtSurname.Text == "" || txtBasicRate.Text == "")
            {
                MessageBox.Show("All required fields must be filled out before calculating.", "Missing Data");
                return; // Prevents the code below it from running
            }
        }
    }
}
