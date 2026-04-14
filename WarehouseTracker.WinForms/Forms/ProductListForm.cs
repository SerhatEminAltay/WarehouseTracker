using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.WinForms.Services;

namespace WarehouseTracker.WinForms.Forms
{
    public class ProductListForm : Form
    {
        private readonly ApiClient _apiClient;
        private DataGridView dgvProducts = new DataGridView();

        public ProductListForm(ApiClient apiClient)
        {
            _apiClient = apiClient;
            this.Text = "Ürün Listesi";
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            _ = LoadProductsAsync();
        }

        private void BuildUI()
        {
            var btnRefresh = new Button
            {
                Text = "Yenile",
                Dock = DockStyle.Top,
                Height = 35
            };
            btnRefresh.Click += async (s, e) => await LoadProductsAsync();

            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Controls.Add(dgvProducts);
            this.Controls.Add(btnRefresh);
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await _apiClient.GetProductsAsync();
                dgvProducts.DataSource = products.Select(p => new
                {
                    ID = p.Id,
                    Kod = p.ProductCode,
                    Ad = p.ProductName,
                    Kutu = p.BoxCode ?? "Atanmamış"
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}