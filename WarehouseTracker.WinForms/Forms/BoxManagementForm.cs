using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.Entities.DTOs;
using WarehouseTracker.WinForms.Services;

namespace WarehouseTracker.WinForms.Forms
{
    public class BoxManagementForm : Form
    {
        private readonly ApiClient _apiClient;
        private DataGridView dgvBoxes = new DataGridView();
        private ComboBox cmbProducts = new ComboBox();
        private ComboBox cmbBoxes = new ComboBox();
        private ComboBox cmbStatus = new ComboBox();
        private ComboBox cmbBoxesForStatus = new ComboBox();

        public BoxManagementForm(ApiClient apiClient)
        {
            _apiClient = apiClient;
            this.Text = "Kutu Yönetimi";
            this.Size = new Size(750, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var lblBoxList = new Label { Text = "Kutular:", Location = new Point(10, 10), Size = new Size(60, 20) };

            dgvBoxes.Location = new Point(10, 30);
            dgvBoxes.Size = new Size(710, 180);
            dgvBoxes.ReadOnly = true;
            dgvBoxes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBoxes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            var lblAssign = new Label { Text = "── Ürün Ata ──", Location = new Point(10, 220), Size = new Size(200, 20), Font = new Font("Arial", 9, FontStyle.Bold) };
            var lblProduct = new Label { Text = "Ürün:", Location = new Point(10, 250), Size = new Size(50, 20) };
            cmbProducts.Location = new Point(65, 248);
            cmbProducts.Size = new Size(200, 25);
            cmbProducts.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblBox = new Label { Text = "Kutu:", Location = new Point(280, 250), Size = new Size(50, 20) };
            cmbBoxes.Location = new Point(330, 248);
            cmbBoxes.Size = new Size(200, 25);
            cmbBoxes.DropDownStyle = ComboBoxStyle.DropDownList;

            var btnAssign = new Button { Text = "Ata", Location = new Point(545, 247), Size = new Size(80, 27) };
            btnAssign.Click += async (s, e) => await AssignProductAsync();

            var lblStatus = new Label { Text = "── Durum Güncelle ──", Location = new Point(10, 295), Size = new Size(200, 20), Font = new Font("Arial", 9, FontStyle.Bold) };
            var lblBoxForStatus = new Label { Text = "Kutu:", Location = new Point(10, 325), Size = new Size(50, 20) };
            cmbBoxesForStatus.Location = new Point(65, 323);
            cmbBoxesForStatus.Size = new Size(200, 25);
            cmbBoxesForStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblNewStatus = new Label { Text = "Durum:", Location = new Point(280, 325), Size = new Size(55, 20) };
            cmbStatus.Location = new Point(340, 323);
            cmbStatus.Size = new Size(180, 25);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Koli Tamam", "Koli Hazır", "Koli Sevk Edilmiş" });

            var btnUpdateStatus = new Button { Text = "Güncelle", Location = new Point(535, 322), Size = new Size(90, 27) };
            btnUpdateStatus.Click += async (s, e) => await UpdateStatusAsync();

            var btnRefresh = new Button { Text = "Yenile", Location = new Point(10, 375), Size = new Size(80, 27) };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();

            this.Controls.AddRange(new Control[]
            {
                lblBoxList, dgvBoxes,
                lblAssign, lblProduct, cmbProducts, lblBox, cmbBoxes, btnAssign,
                lblStatus, lblBoxForStatus, cmbBoxesForStatus, lblNewStatus, cmbStatus, btnUpdateStatus,
                btnRefresh
            });
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var boxes = await _apiClient.GetBoxesAsync();
                var products = await _apiClient.GetProductsAsync();

                dgvBoxes.DataSource = boxes.Select(b => new
                {
                    ID = b.Id,
                    Kod = b.BoxCode,
                    Durum = b.Status,
                    UrunSayisi = b.Products.Count,
                    Tarih = b.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy")
                }).ToList();

                cmbProducts.DataSource = products.Where(p => p.BoxId == null).ToList();
                cmbProducts.DisplayMember = "ProductName";
                cmbProducts.ValueMember = "Id";

                var boxList = boxes.ToList();
                cmbBoxes.DataSource = boxList;
                cmbBoxes.DisplayMember = "BoxCode";
                cmbBoxes.ValueMember = "Id";

                cmbBoxesForStatus.DataSource = boxes.ToList();
                cmbBoxesForStatus.DisplayMember = "BoxCode";
                cmbBoxesForStatus.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AssignProductAsync()
        {
            if (cmbProducts.SelectedValue == null || cmbBoxes.SelectedValue == null)
            {
                MessageBox.Show("Lütfen ürün ve kutu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var productId = (int)cmbProducts.SelectedValue;
            var boxId = (int)cmbBoxes.SelectedValue;

            var (success, message) = await _apiClient.AssignProductToBoxAsync(boxId, productId);

            if (success)
            {
                MessageBox.Show(message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync();
            }
            else
            {
                MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateStatusAsync()
        {
            if (cmbBoxesForStatus.SelectedValue == null || cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen kutu ve durum seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var boxId = (int)cmbBoxesForStatus.SelectedValue;
            var status = cmbStatus.SelectedIndex;

            var (success, message) = await _apiClient.UpdateBoxStatusAsync(boxId, status);

            if (success)
            {
                MessageBox.Show(message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync();
            }
            else
            {
                MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
