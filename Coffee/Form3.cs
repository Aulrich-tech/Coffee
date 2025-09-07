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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        public static List<string> Orders { get; set; }
        public static double TotalBill { get; set; }
        private void Form3_Load(object sender, EventArgs e)
        {
            txt_summary.Clear();
            txt_summary.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
            txt_summary.AppendText("================ Customer Details ===============\n");

            txt_summary.SelectionFont = new Font("Segoe UI", 10, FontStyle.Regular);
            txt_summary.AppendText($"Customer Name: {Form1.customerName}\n");
            txt_summary.AppendText($"Customer Type: {Form1.customerType}\n");
            txt_summary.AppendText($"Date Ordered: {Form1.orderDate}\n");
            txt_summary.AppendText($"Time Ordered: {Form1.orderTime}\n\n");

            txt_summary.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
            txt_summary.AppendText("=================== Orders ===================\n");

            lvOrders.Items.Clear();
            lvOrders.Columns.Clear();

            lvOrders.Columns.Add("Item", 150);
            lvOrders.Columns.Add("Category", 100);
            lvOrders.Columns.Add("Size", 80);
            lvOrders.Columns.Add("Qty", 60);
            lvOrders.Columns.Add("Amount", 100);

            foreach (var order in Orders)
            {
                string[] parts = order.Split('-');
                for (int i = 0; i < parts.Length; i++)
                {
                    parts[i] = parts[i].Trim();
                }

                ListViewItem item = new ListViewItem(parts[0]); 
                item.SubItems.Add(parts[1]);                   
                item.SubItems.Add(parts[2]);                   
                item.SubItems.Add(parts[3]);                   
                item.SubItems.Add(parts[4]);                   
                lvOrders.Items.Add(item);
            }

            lblTotal.Text = $"TOTAL BILL: ₱{TotalBill}";
            int totalOrders = Orders.Count;
            lblOrderCount.Text = $"TOTAL ITEMS: {totalOrders}";
        }

        private void closing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btn_clear1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_neworder_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }
    }
}
