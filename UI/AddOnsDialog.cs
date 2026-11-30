using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class AddOnsDialog : Form
    {
        private readonly HotelOperationsController _ops = new HotelOperationsController();
        private readonly Reservation _res;
        private List<ReservationAddOn> _items = new List<ReservationAddOn>();

        private static readonly (string Name, decimal Price)[] Presets =
        {
            ("Extra Cleaning", 300m),
            ("Extra Bed Sheet", 200m),
            ("Extra Pillow", 150m),
            ("Food / Meal Set", 350m)
        };

        public AddOnsDialog(Reservation res)
        {
            _res = res;
            InitializeComponent();
            BindData();
            WireEvents();
            LoadItems();
        }

        private void BindData()
        {
            bool isOverstay = DateTime.Today > _res.CheckOutDate.Date;
            int overstayDays = isOverstay ? Math.Max(1, (DateTime.Today - _res.CheckOutDate.Date).Days) : 0;

            this.Text = $"Room Add-Ons & Services — Room {_res.RoomNumbersDisplay}";
            lblHeaderTitle.Text = this.Text;
            lblHeaderSub.Text = $"Guest: {_res.GuestName} • Charges auto-sync to Check-Out Billing";

            if (isOverstay)
            {
                pnlOverstay.BackColor = ColorTranslator.FromHtml("#FEF3C7");
                lblOverstay.Text = $"Late Check-Out / Overstay Fee (Detected {overstayDays} day(s) past check-out)";
                lblOverstay.ForeColor = Color.DarkRed;
                nudOverstayFee.Value = overstayDays * 500m;
            }

            flpPresets.Controls.Clear();
            foreach (var (name, price) in Presets)
            {
                var card = new Panel
                {
                    Size = new Size(320, 64),
                    BackColor = ColorTranslator.FromHtml("#F8FAFC"),
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 12, 8)
                };
                card.Controls.Add(new Label { Text = name, Location = new Point(10, 8), AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = WinTheme.WinNavy });
                card.Controls.Add(new Label { Text = WinTheme.FormatCurrency(price), Location = new Point(10, 34), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = ColorTranslator.FromHtml("#4338CA") });
                var btnAdd = new Button { Text = "+ Add", Location = new Point(224, 14), Size = new Size(84, 34), BackColor = WinTheme.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
                btnAdd.FlatAppearance.BorderSize = 0;
                btnAdd.Click += (s, e) => AddItem(name, "Preset", (int)nudQty.Value, price);
                card.Controls.Add(btnAdd);
                flpPresets.Controls.Add(card);
            }
        }

        private void WireEvents()
        {
            btnAddOverstay.Click += (s, e) => AddItem("Late Check-Out / Overstay Fee", "Overstay", 1, nudOverstayFee.Value);
            btnAddDamage.Click += (s, e) =>
            {
                string desc = string.IsNullOrWhiteSpace(txtDamageDesc.Text) ? "Room / Property Damage" : txtDamageDesc.Text.Trim();
                AddItem(desc, "Damage", 1, nudDamageFee.Value);
            };
            btnRemove.Click += (s, e) =>
            {
                int idx = lstCurrent.SelectedIndex;
                if (idx >= 0 && idx < _items.Count)
                {
                    _ops.RemoveStayAddOn(_items[idx].AddOnID, _res.ReservationID);
                    LoadItems();
                }
            };
            btnConfirm.Click += (s, e) =>
            {
                _ops.ConfirmAddOnsReviewed(_res.ReservationID);
                this.DialogResult = DialogResult.OK;
                this.Close();
            };
        }

        private void AddItem(string name, string category, int qty, decimal price)
        {
            if (_ops.AddStayAddOn(_res.ReservationID, name, category, qty, price, out string msg))
                LoadItems();
            else
                MessageBox.Show(msg, "Add-On Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void LoadItems()
        {
            _items = _ops.GetAddOns(_res.ReservationID);
            lstCurrent.Items.Clear();
            if (_items.Count == 0)
            {
                lstCurrent.Items.Add("(No add-ons charged — click 'Confirm Add-Ons & Return' if none requested)");
            }
            else
            {
                foreach (var a in _items)
                    lstCurrent.Items.Add($"[{a.Category}] {a.ItemName} × {a.Quantity} ({WinTheme.FormatCurrency(a.UnitPrice)} ea) = {WinTheme.FormatCurrency(a.TotalAmount)}");
            }
        }
    }
}
