using System;
using System.Collections.Generic;
using System.Text;

using WarehouseTracker.WinForms.Services;

namespace WarehouseTracker.WinForms.Forms
{
    public class MainForm : Form
    {
        private readonly ApiClient _apiClient;

        public MainForm()
        {
            _apiClient = new ApiClient();
            this.Text = "Depo Takip Sistemi";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildMenu();
        }

        private void BuildMenu()
        {
            var menuStrip = new MenuStrip();

            var menuUrunler = new ToolStripMenuItem("Ürünler");
            menuUrunler.Click += (s, e) => new ProductListForm(_apiClient).Show();

            var menuKutular = new ToolStripMenuItem("Kutu Yönetimi");
            menuKutular.Click += (s, e) => new BoxManagementForm(_apiClient).Show();

            var menuSevkiyat = new ToolStripMenuItem("Sevkiyat Durumu");
            menuSevkiyat.Click += (s, e) => new ShipmentStatusForm(_apiClient).Show();

            menuStrip.Items.Add(menuUrunler);
            menuStrip.Items.Add(menuKutular);
            menuStrip.Items.Add(menuSevkiyat);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }
    }
}
