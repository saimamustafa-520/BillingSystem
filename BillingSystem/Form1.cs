using System;
using System.Data.SqlTypes;
using System.Windows.Forms;

namespace BillingSystem
{
    public partial class Form1 : Form
    {
        // 🔹 Delegate
        public delegate bool ValidateItem(string name, int qty, double price);

        // 🔹 Func & Action
        public Func<double, double> ApplyDiscount;
        public Action<string> LogAction;

        // 🔹 Events
        public event Action<string, int, double, double> OnItemAdded;
        public event Action<double, double, double> OnBillCalculated;
        public event Action OnBillCleared;

        private ValidateItem validator;

        public Form1()
        {
            InitializeComponent();

            // ✅ Validation Delegate
            validator = (name, qty, price) =>
            {
                return !string.IsNullOrWhiteSpace(name) && qty > 0 && price > 0;
            };

            // ✅ Discount Delegate (10%)
            ApplyDiscount = subtotal => subtotal * 0.9;

            // ✅ Log Action (writes to ListBox)
            LogAction = msg => listBoxLog.Items.Add(msg);

            // ✅ Logger (Subscriber)
            BillingLogger logger = new BillingLogger(LogAction);

            // ✅ Subscribe events
            OnItemAdded += logger.OnItemAddedHandler;
            OnBillCalculated += logger.OnBillCalculatedHandler;
            OnBillCleared += logger.OnBillClearedHandler;

            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            double subtotal = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[3].Value != null)
                    subtotal += Convert.ToDouble(row.Cells[3].Value);
            }

            double finalTotal = ApplyDiscount(subtotal);
            double discount = subtotal - finalTotal;

            lblSubtotal.Text = subtotal.ToString();
            lblDiscount.Text = discount.ToString();
            lblFinal.Text = finalTotal.ToString();
            lblDateTime.Text = DateTime.Now.ToString();

            OnBillCalculated?.Invoke(subtotal, discount, finalTotal);
        
        }

        private void listBoxLog_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
           
            string name = txtName.Text;

            if (!int.TryParse(txtQty.Text, out int qty) ||
                !double.TryParse(txtPrice.Text, out double price))
            {
                MessageBox.Show("Invalid input");
                return;
            }

            if (!validator(name, qty, price))
            {
                MessageBox.Show("Validation failed");
                return;
            }

            double total = qty * price;

            dataGridView1.Rows.Add(name, qty, price, total);

            OnItemAdded?.Invoke(name, qty, price, total);

            txtName.Clear();
            txtQty.Clear();
            txtPrice.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            
            if (dataGridView1.SelectedRows.Count > 0)
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            else
                MessageBox.Show("Select a row first");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            
            txtName.Clear();
            txtQty.Clear();
            txtPrice.Clear();

            dataGridView1.Rows.Clear();

            lblSubtotal.Text = "";
            lblDiscount.Text = "";
            lblFinal.Text = "";
            lblDateTime.Text = "";

            OnBillCleared?.Invoke();
        
    }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}