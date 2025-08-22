using System;
using System.Windows.Forms;

namespace PharmacyInventory
{
    public partial class MainForm : Form
    {
        private Button btnViewMedicines;
        private Button btnAddMedicine;
        private Button btnSearchMedicine;
        private Button btnUpdateStock;
        private Button btnRecordSale;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Pharmacy Inventory System";
            this.Width = 400;
            this.Height = 350;

            // View Medicines
            btnViewMedicines = new Button
            {
                Text = "View Medicines",
                Width = 200,
                Height = 40,
                Top = 30,
                Left = 90
            };
            btnViewMedicines.Click += BtnViewMedicines_Click;

            // Add Medicine
            btnAddMedicine = new Button
            {
                Text = "Add Medicine",
                Width = 200,
                Height = 40,
                Top = 80,
                Left = 90
            };
            btnAddMedicine.Click += BtnAddMedicine_Click;

            // Search Medicine
            btnSearchMedicine = new Button
            {
                Text = "Search Medicine",
                Width = 200,
                Height = 40,
                Top = 130,
                Left = 90
            };
            btnSearchMedicine.Click += BtnSearchMedicine_Click;

            // Update Stock
            btnUpdateStock = new Button
            {
                Text = "Update Stock",
                Width = 200,
                Height = 40,
                Top = 180,
                Left = 90
            };
            btnUpdateStock.Click += BtnUpdateStock_Click;

            // Record Sale
            btnRecordSale = new Button
            {
                Text = "Record Sale",
                Width = 200,
                Height = 40,
                Top = 230,
                Left = 90
            };
            btnRecordSale.Click += BtnRecordSale_Click;

            // Add buttons to form
            this.Controls.Add(btnViewMedicines);
            this.Controls.Add(btnAddMedicine);
            this.Controls.Add(btnSearchMedicine);
            this.Controls.Add(btnUpdateStock);
            this.Controls.Add(btnRecordSale);
        }

        private void BtnViewMedicines_Click(object? sender, EventArgs e)
        {
            var form = new MedicineListForm();
            form.ShowDialog();
        }

        private void BtnAddMedicine_Click(object? sender, EventArgs e)
        {
            var form = new AddMedicineForm();
            form.ShowDialog();
        }

        private void BtnSearchMedicine_Click(object? sender, EventArgs e)
        {
            var form = new SearchMedicineForm();
            form.ShowDialog();
        }

        private void BtnUpdateStock_Click(object? sender, EventArgs e)
        {
            var form = new UpdateStockForm();
            form.ShowDialog();
        }

        private void BtnRecordSale_Click(object? sender, EventArgs e)
        {
            var form = new RecordSaleForm();
            form.ShowDialog();
        }
    }
}
