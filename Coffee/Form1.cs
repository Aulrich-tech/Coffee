using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coffee
{
    public partial class Form1 : Form
    {
        public static string customerName;
        public static string customerType;
        public static string orderDate;
        public static string orderTime;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (txt_csname.Text == "Enter a customer name" || string.IsNullOrWhiteSpace(txt_csname.Text))
            {
                MessageBox.Show("Please enter a valid customer name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cb_cstype.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a customer type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            customerName = txt_csname.Text;
            customerType = cb_cstype.Text;
            orderDate = DateTime.Now.ToString("yyyy-MM-dd");
            orderTime = DateTime.Now.ToString("hh:mm tt");
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }

        private void btn_clear1_Click(object sender, EventArgs e)
        {
            txt_csname.Text = "Enter a customer name";
            txt_csname.ForeColor = Color.Gray;

            if (cb_cstype.Items.Count > 0)
            {
                cb_cstype.SelectedIndex = -1;
                cb_cstype.ForeColor = Color.Gray;
            }
        }

        private void txt_cs_Enter(object sender, EventArgs e)
        {
            if (txt_csname.Text == "Enter a customer name")
            {
                txt_csname.Text = "";
                txt_csname.ForeColor = Color.Black;
            }
        }

        private void txt_cs_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_csname.Text))
            {
                txt_csname.Text = "Enter a customer name";
                txt_csname.ForeColor = Color.Gray;
            }

        }



        private void formclosing(object sender, FormClosingEventArgs e)
        {
            if (Application.OpenForms.Count == 1)
            {
                Application.Exit();
            }
        }
    }
}
