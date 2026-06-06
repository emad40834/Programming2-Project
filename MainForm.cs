using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class MainForm : Form
    {
        private int selectedMedId = -1;
        private List<InvoiceItem> cart = new List<InvoiceItem>();

        public MainForm()
        {
            InitializeComponent();
            btnAddToCart.Click += btnAddToCart_Click;
            btnRemoveFromCart.Click += btnRemoveFromCart_Click;
            btnCheckout.Click += btnCheckout_Click;
            dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;
            btnFilter.Click += btnFilter_Click;
            btnReset.Click += btnReset_Click;
            btnGenerateReport.Click += btnGenerateReport_Click;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadMedicines();
            LoadExpired();
            LoadAvailableMedicines();
            LoadInvoices();
            InitFilter();
            ApplyFilter();
            RefreshCompaniesGrid();
        }

        private void LoadMedicines()
        {
            dgvMedicines.Rows.Clear();
            dgvMedicines.Columns.Clear();
            dgvMedicines.Columns.Add("Id", "ID");
            dgvMedicines.Columns.Add("Trade", "Trade Name");
            dgvMedicines.Columns.Add("Scientific", "Scientific Name");
            dgvMedicines.Columns.Add("Company", "Company");
            dgvMedicines.Columns.Add("Serial", "Serial");
            dgvMedicines.Columns.Add("Price", "Price");
            dgvMedicines.Columns.Add("Qty", "Quantity");
            dgvMedicines.Columns.Add("Expiry", "Expiry Date");
            dgvMedicines.Columns.Add("Status", "Status");
            dgvMedicines.Columns["Id"].Visible = false;
            foreach (var m in AppData.Medicines)
            {
                int r = dgvMedicines.Rows.Add(m.Id, m.TradeName, m.ScientificName,
                    m.CompanyName, m.SerialNumber, m.Price, m.Quantity,
                    m.ExpiryDate.ToString("yyyy/MM/dd"), m.IsExpired ? "Expired" : "Valid");
                if (m.IsExpired)
                    dgvMedicines.Rows[r].DefaultCellStyle.ForeColor = Color.Red;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTrade.Text) || string.IsNullOrEmpty(txtScientific.Text))
            { MessageBox.Show("Please fill Trade Name and Scientific Name!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!double.TryParse(txtPrice.Text, out double price))
            { MessageBox.Show("Invalid price!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!int.TryParse(txtQuantity.Text, out int qty))
            { MessageBox.Show("Invalid quantity!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int.TryParse(txtSerial.Text, out int serial);
            var med = new Medicine(AppData.NextMedId(), txtTrade.Text.Trim(), txtScientific.Text.Trim(),
                serial, txtCompany.Text.Trim(), price, qty, dtpExpiry.Value.Date);
            AppData.Medicines.Add(med);
            LoadMedicines();
            ClearForm();
            MessageBox.Show("Medicine added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMedId < 0) { MessageBox.Show("Please select a medicine first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var med = AppData.Medicines.FirstOrDefault(x => x.Id == selectedMedId);
            if (med == null) return;
            if (!double.TryParse(txtPrice.Text, out double price)) return;
            if (!int.TryParse(txtQuantity.Text, out int qty)) return;
            int.TryParse(txtSerial.Text, out int serial);
            med.TradeName = txtTrade.Text.Trim();
            med.ScientificName = txtScientific.Text.Trim();
            med.CompanyName = txtCompany.Text.Trim();
            med.SerialNumber = serial;
            med.Price = price;
            med.Quantity = qty;
            med.ExpiryDate = dtpExpiry.Value.Date;
            LoadMedicines();
            ClearForm();
            MessageBox.Show("Medicine updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMedId < 0) { MessageBox.Show("Please select a medicine first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var med = AppData.Medicines.FirstOrDefault(x => x.Id == selectedMedId);
            if (med == null) return;
            var result = MessageBox.Show($"Delete {med.TradeName}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                AppData.Medicines.Remove(med);
                LoadMedicines();
                ClearForm();
                MessageBox.Show("Medicine deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        private void ClearForm()
        {
            txtTrade.Clear(); txtScientific.Clear(); txtCompany.Clear();
            txtSerial.Clear(); txtPrice.Clear(); txtQuantity.Clear();
            dtpExpiry.Value = DateTime.Today.AddMonths(6);
            selectedMedId = -1;
        }

        private void dgvMedicines_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0) return;
            var row = dgvMedicines.SelectedRows[0];
            selectedMedId = (int)row.Cells["Id"].Value;
            var med = AppData.Medicines.FirstOrDefault(x => x.Id == selectedMedId);
            if (med == null) return;
            txtTrade.Text = med.TradeName;
            txtScientific.Text = med.ScientificName;
            txtCompany.Text = med.CompanyName;
            txtSerial.Text = med.SerialNumber.ToString();
            txtPrice.Text = med.Price.ToString();
            txtQuantity.Text = med.Quantity.ToString();
            dtpExpiry.Value = med.ExpiryDate < DateTime.Today ? DateTime.Today : med.ExpiryDate;
        }

        private void LoadExpired()
        {
            dgvExpired.Rows.Clear();
            dgvExpired.Columns.Clear();
            dgvExpired.Columns.Add("Id", "ID");
            dgvExpired.Columns.Add("Trade", "Trade Name");
            dgvExpired.Columns.Add("Scientific", "Scientific Name");
            dgvExpired.Columns.Add("Company", "Company");
            dgvExpired.Columns.Add("Price", "Price");
            dgvExpired.Columns.Add("Qty", "Quantity");
            dgvExpired.Columns.Add("Expiry", "Expiry Date");
            dgvExpired.Columns.Add("Days", "Days Expired");
            dgvExpired.Columns["Id"].Visible = false;
            var expired = AppData.Medicines.Where(m => m.IsExpired).ToList();
            foreach (var m in expired)
            {
                int days = (DateTime.Today - m.ExpiryDate.Date).Days;
                dgvExpired.Rows.Add(m.Id, m.TradeName, m.ScientificName,
                    m.CompanyName, m.Price, m.Quantity,
                    m.ExpiryDate.ToString("yyyy/MM/dd"), days);
            }
        }

        private void btnDestroy_Click(object sender, EventArgs e)
        {
            if (dgvExpired.SelectedRows.Count == 0) { MessageBox.Show("Please select a medicine!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int id = (int)dgvExpired.SelectedRows[0].Cells["Id"].Value;
            var med = AppData.Medicines.FirstOrDefault(x => x.Id == id);
            if (med == null) return;
            var result = MessageBox.Show($"Destroy {med.TradeName}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                AppData.Medicines.Remove(med);
                LoadExpired();
                LoadMedicines();
                MessageBox.Show("Medicine destroyed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDestroyAll_Click(object sender, EventArgs e)
        {
            var expired = AppData.Medicines.Where(m => m.IsExpired).ToList();
            if (expired.Count == 0) { MessageBox.Show("No expired medicines!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var result = MessageBox.Show($"Destroy all {expired.Count} expired medicines?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                foreach (var m in expired) AppData.Medicines.Remove(m);
                LoadExpired();
                LoadMedicines();
                MessageBox.Show("All expired medicines destroyed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadAvailableMedicines()
        {
            dgvAvailable.Rows.Clear();
            dgvAvailable.Columns.Clear();
            dgvAvailable.Columns.Add("Id", "ID");
            dgvAvailable.Columns.Add("Trade", "Trade Name");
            dgvAvailable.Columns.Add("Company", "Company");
            dgvAvailable.Columns.Add("Price", "Price");
            dgvAvailable.Columns.Add("Qty", "Available");
            dgvAvailable.Columns["Id"].Visible = false;
            foreach (var m in AppData.Medicines.Where(x => !x.IsExpired && x.Quantity > 0))
                dgvAvailable.Rows.Add(m.Id, m.TradeName, m.CompanyName, m.Price, m.Quantity);
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add("MedId", "MedId");
            dgvCart.Columns.Add("Trade", "Medicine");
            dgvCart.Columns.Add("Qty", "Quantity");
            dgvCart.Columns.Add("Price", "Unit Price");
            dgvCart.Columns.Add("Total", "Total");
            dgvCart.Columns["MedId"].Visible = false;
            double total = 0;
            foreach (var item in cart)
            {
                dgvCart.Rows.Add(item.Medicine.Id, item.Medicine.TradeName,
                    item.Quantity, item.UnitPrice, item.Total);
                total += item.Total;
            }
            lblTotal.Text = $"Total: {total}";
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvAvailable.SelectedRows.Count == 0)
            { MessageBox.Show("Please select a medicine!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int id = (int)dgvAvailable.SelectedRows[0].Cells["Id"].Value;
            var med = AppData.Medicines.FirstOrDefault(x => x.Id == id);
            if (med == null) return;
            int qty = (int)nudQuantity.Value;
            if (qty > med.Quantity)
            { MessageBox.Show($"Only {med.Quantity} available!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var existing = cart.FirstOrDefault(i => i.Medicine.Id == id);
            if (existing != null)
            {
                if (existing.Quantity + qty > med.Quantity)
                { MessageBox.Show("Not enough stock!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                existing.Quantity += qty;
            }
            else
                cart.Add(new InvoiceItem { Medicine = med, Quantity = qty, UnitPrice = med.Price });
            RefreshCart();
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            { MessageBox.Show("Please select an item!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int medId = (int)dgvCart.SelectedRows[0].Cells["MedId"].Value;
            cart.RemoveAll(i => i.Medicine.Id == medId);
            RefreshCart();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            { MessageBox.Show("Cart is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var inv = new Invoice { Id = AppData.NextInvId(), Date = DateTime.Now };
            double cost = 0;
            foreach (var item in cart)
            {
                inv.Items.Add(new InvoiceItem { Medicine = item.Medicine, Quantity = item.Quantity, UnitPrice = item.UnitPrice });
                item.Medicine.Quantity -= item.Quantity;
                cost += item.Total * 0.6;
            }
            inv.CostTotal = cost;
            AppData.Invoices.Add(inv);
            string summary = $"Invoice #{inv.Id}\nDate: {inv.Date:yyyy/MM/dd HH:mm}\n\n";
            foreach (var item in inv.Items)
                summary += $"{item.Medicine.TradeName} x{item.Quantity} = {item.Total}\n";
            summary += $"\nTotal: {inv.GrandTotal}";
            MessageBox.Show(summary, "Sale Complete!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            cart.Clear();
            RefreshCart();
            LoadAvailableMedicines();
            LoadMedicines();
            LoadInvoices();
        }

        private void LoadInvoices()
        {
            dgvInvoices.Rows.Clear();
            dgvInvoices.Columns.Clear();
            dgvInvoices.Columns.Add("Id", "Invoice #");
            dgvInvoices.Columns.Add("Date", "Date");
            dgvInvoices.Columns.Add("Items", "Items");
            dgvInvoices.Columns.Add("Total", "Total");
            dgvInvoices.Columns["Id"].Visible = false;
            foreach (var inv in AppData.Invoices.OrderByDescending(x => x.Date))
                dgvInvoices.Rows.Add(inv.Id, inv.Date.ToString("yyyy/MM/dd HH:mm"),
                    inv.Items.Count, inv.GrandTotal);
        }

        private void dgvInvoices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0) return;
            int id = (int)dgvInvoices.SelectedRows[0].Cells["Id"].Value;
            var inv = AppData.Invoices.FirstOrDefault(x => x.Id == id);
            if (inv == null) return;
            dgvInvoiceItems.Rows.Clear();
            dgvInvoiceItems.Columns.Clear();
            dgvInvoiceItems.Columns.Add("Trade", "Medicine");
            dgvInvoiceItems.Columns.Add("Qty", "Quantity");
            dgvInvoiceItems.Columns.Add("Price", "Unit Price");
            dgvInvoiceItems.Columns.Add("Total", "Total");
            foreach (var item in inv.Items)
                dgvInvoiceItems.Rows.Add(item.Medicine.TradeName,
                    item.Quantity, item.UnitPrice, item.Total);
        }

        private void InitFilter()
        {
            cmbSort.SelectedIndex = 0;
            rbAsc.Checked = true;
        }

        private void ApplyFilter()
        {
            dgvFilter.Rows.Clear();
            dgvFilter.Columns.Clear();
            dgvFilter.Columns.Add("Trade", "Trade Name");
            dgvFilter.Columns.Add("Scientific", "Scientific Name");
            dgvFilter.Columns.Add("Company", "Company");
            dgvFilter.Columns.Add("Price", "Price");
            dgvFilter.Columns.Add("Qty", "Quantity");
            dgvFilter.Columns.Add("Expiry", "Expiry Date");
            dgvFilter.Columns.Add("Status", "Status");
            var list = AppData.Medicines.AsEnumerable();
            if (!string.IsNullOrEmpty(txtSearch.Text))
                list = list.Where(m => m.CompanyName.Contains(txtSearch.Text.Trim()));
            bool asc = rbAsc.Checked;
            if (cmbSort.SelectedIndex == 0)
                list = asc ? list.OrderBy(m => m.CompanyName) : list.OrderByDescending(m => m.CompanyName);
            else if (cmbSort.SelectedIndex == 1)
                list = asc ? list.OrderBy(m => m.Price) : list.OrderByDescending(m => m.Price);
            else if (cmbSort.SelectedIndex == 2)
                list = asc ? list.OrderBy(m => m.ExpiryDate) : list.OrderByDescending(m => m.ExpiryDate);
            foreach (var m in list)
            {
                int r = dgvFilter.Rows.Add(m.TradeName, m.ScientificName, m.CompanyName,
                    m.Price, m.Quantity, m.ExpiryDate.ToString("yyyy/MM/dd"),
                    m.IsExpired ? "Expired" : "Valid");
                if (m.IsExpired)
                    dgvFilter.Rows[r].DefaultCellStyle.ForeColor = Color.Red;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e) { ApplyFilter(); }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSort.SelectedIndex = 0;
            rbAsc.Checked = true;
            ApplyFilter();
        }

        // ============ COMPANIES ============
        private void RefreshCompaniesGrid()
        {
            dgvCompanies.DataSource = null;
            dgvCompanies.DataSource = AppData.Companies
                .Select(c => new { c.Id, c.Name, c.Phone, c.Address })
                .ToList();
        }

        private void ClearCompanyInputs()
        {
            txtCompName.Text = "";
            txtCompPhone.Text = "";
            txtCompAddress.Text = "";
        }

        private void btnAddCompany_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCompName.Text))
            { MessageBox.Show("اسم الشركة مطلوب.", "تنبيه"); return; }
            var comp = new Company(AppData.NextCompId(), txtCompName.Text.Trim(),
                txtCompPhone.Text.Trim(), txtCompAddress.Text.Trim());
            AppData.Companies.Add(comp);
            RefreshCompaniesGrid();
            ClearCompanyInputs();
            MessageBox.Show("تمت إضافة الشركة بنجاح.", "نجاح");
        }

        private void dgvCompanies_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCompanies.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCompanies.CurrentRow.Cells["Id"].Value);
            var comp = AppData.Companies.FirstOrDefault(c => c.Id == id);
            if (comp == null) return;
            txtCompName.Text = comp.Name;
            txtCompPhone.Text = comp.Phone;
            txtCompAddress.Text = comp.Address;
        }

        private void btnUpdateCompany_Click(object sender, EventArgs e)
        {
            if (dgvCompanies.CurrentRow == null) { MessageBox.Show("اختر شركة أولاً.", "تنبيه"); return; }
            int id = Convert.ToInt32(dgvCompanies.CurrentRow.Cells["Id"].Value);
            var comp = AppData.Companies.FirstOrDefault(c => c.Id == id);
            if (comp == null) return;
            comp.Name = txtCompName.Text.Trim();
            comp.Phone = txtCompPhone.Text.Trim();
            comp.Address = txtCompAddress.Text.Trim();
            RefreshCompaniesGrid();
            MessageBox.Show("تم تعديل بيانات الشركة.", "نجاح");
        }

        private void btnDeleteCompany_Click(object sender, EventArgs e)
        {
            if (dgvCompanies.CurrentRow == null) { MessageBox.Show("اختر شركة أولاً.", "تنبيه"); return; }
            int id = Convert.ToInt32(dgvCompanies.CurrentRow.Cells["Id"].Value);
            var comp = AppData.Companies.FirstOrDefault(c => c.Id == id);
            if (comp == null) return;
            var confirm = MessageBox.Show("هل تريد حذف الشركة؟", "تأكيد", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                AppData.Companies.Remove(comp);
                RefreshCompaniesGrid();
                ClearCompanyInputs();
                MessageBox.Show("تم حذف الشركة.", "نجاح");
            }
        }

        // ============ REPORTS ============
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex == -1 || cmbReportType.SelectedIndex == 0)
                Generate_MedicineSalesReport();
            else
                Generate_CompanySalesReport();
        }

        private void Generate_MedicineSalesReport()
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

            dgvReport.Rows.Clear();
            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("Med", "اسم الدواء");
            dgvReport.Columns.Add("Qty", "الكمية المباعة");
            dgvReport.Columns.Add("Revenue", "الإيرادات");

            var data = AppData.Invoices
                .Where(inv => inv.Date >= from && inv.Date <= to)
                .SelectMany(inv => inv.Items)
                .GroupBy(i => i.Medicine.TradeName)
                .Select(g => new
                {
                    Name = g.Key,
                    Qty = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Total)
                });

            if (rbAsc1.Checked)
                data = data.OrderBy(x => x.Qty);
            else if (rbDesc1.Checked)
                data = data.OrderByDescending(x => x.Qty);

            foreach (var item in data)
                dgvReport.Rows.Add(item.Name, item.Qty, item.Revenue);

            double profit = AppData.Invoices
                .Where(inv => inv.Date >= from && inv.Date <= to)
                .Sum(inv => inv.Profit);
            lblProfit.Text = $"صافي الأرباح: {profit}";
            lblSummary.Text = $"الفترة: {from:yyyy/MM/dd} - {to:yyyy/MM/dd}";
        }

        private void Generate_CompanySalesReport()
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

            dgvReport.Rows.Clear();
            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("Comp", "اسم الشركة");
            dgvReport.Columns.Add("Qty", "عدد الأدوية المباعة");
            dgvReport.Columns.Add("Revenue", "الإيرادات");

            var data = AppData.Invoices
                .Where(inv => inv.Date >= from && inv.Date <= to)
                .SelectMany(inv => inv.Items)
                .GroupBy(i => i.Medicine.CompanyName)
                .Select(g => new
                {
                    Company = g.Key,
                    Qty = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Total)
                });

            if (rbAsc1.Checked)
                data = data.OrderBy(x => x.Qty);
            else if (rbDesc1.Checked)
                data = data.OrderByDescending(x => x.Qty);

            foreach (var item in data)
                dgvReport.Rows.Add(item.Company, item.Qty, item.Revenue);

            double profit = AppData.Invoices
                .Where(inv => inv.Date >= from && inv.Date <= to)
                .Sum(inv => inv.Profit);
            lblProfit.Text = $"صافي الأرباح: {profit}";
            lblSummary.Text = $"الفترة: {from:yyyy/MM/dd} - {to:yyyy/MM/dd}";
        }
    }
}