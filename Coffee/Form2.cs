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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private List<string> orders = new List<string>();
        double totalBill = 0;

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cb_category.Text))
            {
                MessageBox.Show("Please select Category");
                return;
            }
            if (string.IsNullOrEmpty(cb_item.Text))
            {
                MessageBox.Show("Please select Item");
                return;
            }
            if ((cb_category.Text != "Pastries" && string.IsNullOrEmpty(cb_size.Text)))
            {
                MessageBox.Show("Please select Size");
                return;
            }

            int qty;
            if (!int.TryParse(txt_quantity.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            double price = GetPrice(cb_category.Text, cb_item.Text, cb_size.Text);
            double lineTotal = qty * price;
            totalBill += lineTotal;

            string sizeText = (cb_category.Text == "Pastries") ? "N/A" : cb_size.Text;
            string qtyText = (qty > 1) ? $"{qty}pcs" : $"{qty}pc";

            string orderLine = $"{cb_item.Text} - {cb_category.Text} - {sizeText} - {qtyText} - ₱{lineTotal}";
            orders.Add(orderLine);

            txt_orders.AppendText(orderLine + Environment.NewLine);

            lblTotal.Text = $"Total: ₱{totalBill}";

            txt_quantity.Text = "1";
        }

        private void btn_plus_Click(object sender, EventArgs e)
        {
            int qty;

            if (!int.TryParse(txt_quantity.Text, out qty))
            {
                qty = 0;
            }

            qty++; 
            txt_quantity.Text = qty.ToString();
        }

        private void btn_minus_Click(object sender, EventArgs e)
        {
            int qty;

            if (!int.TryParse(txt_quantity.Text, out qty))
            {
                qty = 0;
            }

            if (qty > 0)
            {
                qty--;
            }

            txt_quantity.Text = qty.ToString();
        }

        private void cb_category_SelectedIndexChanged(object sender, EventArgs e)
        {
            cb_item.Items.Clear();
            cb_size.Items.Clear();

            string category = cb_category.Text;

            switch (category)
            {
                case "Frappe":
                    cb_item.Items.AddRange(new string[] { "Mocha", "Cappuccino", "Coffee Jelly", "Java Chip" });
                    cb_size.Items.AddRange(new string[] { "Tall", "Grande", "Venti" });
                    cb_item.Enabled = true;
                    cb_size.Enabled = false;
                    break;

                case "Hot Beverage":
                    cb_item.Items.AddRange(new string[] { "Mocha", "Cappuccino", "Coffee Jelly", "Java Chip" });
                    cb_size.Items.AddRange(new string[] { "Tall", "Grande", "Venti" });
                    cb_item.Enabled = true;
                    cb_size.Enabled = false;
                    break;

                case "Pastries":
                    cb_item.Items.AddRange(new string[] { "Choco Donut", "Sticky Cinnamon", "Pizza Slice", "Ham & Cheese Sandwich", "Chip Cookies", "Sliced Cake" });
                    cb_item.Enabled = true;
                    cb_size.Enabled = false;
                    break;

                default:
                    cb_item.Enabled = false;
                    cb_size.Enabled = false;
                    break;
            }
        }

        private void cb_item_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = cb_category.Text;

            if (category == "Frappe" || category == "Hot Beverage")
            {
                cb_size.Enabled = true;
            }
            else
            {
                cb_size.Enabled = false;
            }
        }

        private void cb_size_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void close(object sender, FormClosedEventArgs e)
        {
        }

        private void formcloseng(object sender, FormClosingEventArgs e)
        {
            if (Application.OpenForms.Count == 1)
            {
                Application.Exit();
            }
        }

        private void btn_clearall_Click(object sender, EventArgs e)
        {
            {
                txt_orders.Clear();
                totalBill = 0;
                lblTotal.Text = "Total: ₱0";

                txt_quantity.Text = "1";
                cb_category.SelectedIndex = -1;
                cb_item.Items.Clear();
                cb_size.Items.Clear();
            }
        }
        private double GetPrice(string category, string item, string size)
        {
            if (category == "Frappe")
            {
                switch (item)
                {
                    case "Mocha":
                        if (size == "Tall") return 130;
                        if (size == "Grande") return 145;
                        if (size == "Venti") return 155;
                        break;

                    case "Cappuccino":
                        if (size == "Tall") return 140;
                        if (size == "Grande") return 155;
                        if (size == "Venti") return 165;
                        break;

                    case "Coffee Jelly":
                        if (size == "Tall") return 140;
                        if (size == "Grande") return 155;
                        if (size == "Venti") return 165;
                        break;

                    case "Java Chip":
                        if (size == "Tall") return 145;
                        if (size == "Grande") return 160;
                        if (size == "Venti") return 170;
                        break;
                }
            }

            if (category == "Hot Beverage")
            {
                switch (item)
                {
                    case "Mocha":
                        if (size == "Tall") return 120;
                        if (size == "Grande") return 130;
                        if (size == "Venti") return 140;
                        break;

                    case "Cappuccino":
                        if (size == "Tall") return 120;
                        if (size == "Grande") return 140;
                        if (size == "Venti") return 150;
                        break;

                    case "Coffee Jelly":
                        if (size == "Tall") return 135;
                        if (size == "Grande") return 145;
                        if (size == "Venti") return 155;
                        break;

                    case "Java Chip":
                        if (size == "Tall") return 140;
                        if (size == "Grande") return 150;
                        if (size == "Venti") return 160;
                        break;
                }
            }

            if (category == "Pastries")
            {
                switch (item)
                {
                    case "Choco Donut": return 80;
                    case "Sticky Cinnamon": return 100;
                    case "Pizza Slice": return 80;
                    case "Ham & Cheese Sandwich": return 90;
                    case "Chip Cookies": return 85;
                    case "Sliced Cake": return 120;
                }
            }

            return 0; 
        }

        private void btn_proceed_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_orders.Text))
            {
                MessageBox.Show("Please make an order first.");
                return;
            }
            Form3.Orders = orders;
            Form3.TotalBill = totalBill;

            Form3 f3 = new Form3();
            f3.Show();
            this.Hide();
        }

        private void btn_view_Click(object sender, EventArgs e)
        {
            MenuForm mf = new MenuForm();
            mf.ShowDialog();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            txt_quantity.Text = "1";
            lblTotal.Text = "Total: ₱0";
        }
    }
}
