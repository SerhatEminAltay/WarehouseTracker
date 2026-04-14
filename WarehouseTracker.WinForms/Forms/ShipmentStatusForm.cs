using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.WinForms.Services;

namespace WarehouseTracker.WinForms.Forms
{
    public class ShipmentStatusForm : Form
    {
        private readonly ApiClient _apiClient;
        private DataGridView dgvBoxes = new DataGridView();
        private Label lblTamam = new Label();
        private Label lblHazir = new Label();
        private Label lblSevk = new Label();
        private ComboBox cmbFilter = new ComboBox();

        public ShipmentStatusForm(ApiClient apiClient)
        {
            _apiClient = apiClient;
            this.Text = "Sevkiyat Durumu";
            this.Size = new Size(750, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var pnlSummary = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(710, 40),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblSummaryTitle = new Label { Text = "ÖZET:", Location = new Point(5, 10), Size = new Size(50, 20), Font = new Font("Arial", 9, FontStyle.Bold) };
            lblTamam = new Label { Location = new Point(60, 10), Size = new Size(180, 20), ForeColor = Color.Green, Font = new Font("Arial", 9, FontStyle.Bold) };
            lblHazir = new Label { Location = new Point(250, 10), Size = new Size(180, 20), ForeColor = Color.DarkOrange, Font = new Font("Arial", 9, FontStyle.Bold) };
            lblSevk = new Label { Location = new Point(440, 10), Size = new Size(200, 20), ForeColor = Color.Blue, Font = new Font("Arial", 9, FontStyle.Bold) };

            pnlSummary.Controls.AddRange(new Control[] { lblSummaryTitle, lblTamam, lblHazir, lblSevk });

            var lblFilter = new Label { Text = "Filtre:", Location = new Point(10, 65), Size = new Size(45, 20) };
            cmbFilter.Location = new Point(60, 63);
            cmbFilter.Size = new Size(180, 25);
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Items.AddRange(new object[] { "Tümü", "Koli Tamam", "Koli Hazır", "Koli Sevk Edilmiş" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += async (s, e) => await LoadDataAsync();

            var btnRefresh = new Button { Text = "Yenile", Location = new Point(260, 62), Size = new Size(80, 27) };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();

            dgvBoxes.Location = new Point(10, 100);
            dgvBoxes.Size = new Size(710, 330);
            dgvBoxes.ReadOnly = true;
            dgvBoxes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBoxes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Controls.AddRange(new Control[] { pnlSummary, lblFilter, cmbFilter, btnRefresh, dgvBoxes });
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var boxes = await _apiClient.GetBoxesAsync();
                var summary = await _apiClient.GetShipmentSummaryAsync();

                lblTamam.Text = $"Koli Tamam: {summary.KoliTamam}";
                lblHazir.Text = $"Koli Hazır: {summary.KoliHazir}";
                lblSevk.Text = $"Koli Sevk Edilmiş: {summary.KoliSevkEdilmis}";

                var filtered = cmbFilter.SelectedIndex switch
                {
                    1 => boxes.Where(b => b.Status == "KoliTamam").ToList(),
                    2 => boxes.Where(b => b.Status == "KoliHazir").ToList(),
                    3 => boxes.Where(b => b.Status == "KoliSevkEdilmis").ToList(),
                    _ => boxes.ToList()
                };

                dgvBoxes.DataSource = filtered.Select(b => new
                {
                    ID = b.Id,
                    Kod = b.BoxCode,
                    Durum = b.Status switch
                    {
                        "KoliTamam" => "Koli Tamam",
                        "KoliHazir" => "Koli Hazır",
                        "KoliSevkEdilmis" => "Koli Sevk Edilmiş",
                        _ => b.Status
                    },
                    UrunSayisi = b.Products.Count,
                    Tarih = b.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy")
                }).ToList();

                foreach (DataGridViewRow row in dgvBoxes.Rows)
                {
                    var durum = row.Cells["Durum"].Value?.ToString();
                    row.DefaultCellStyle.BackColor = durum switch
                    {
                        "Koli Tamam" => Color.LightGreen,
                        "Koli Hazır" => Color.LightYellow,
                        "Koli Sevk Edilmiş" => Color.LightBlue,
                        _ => Color.White
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
