using System;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class RoomEditorDialog : Form
    {
        private readonly HotelOperationsController _ops = new HotelOperationsController();
        private readonly Room? _existing;

        public RoomEditorDialog(Room? existing)
        {
            _existing = existing;
            InitializeComponent();
            BindData();
            WireEvents();
        }

        private void BindData()
        {
            bool isEdit = _existing != null;
            this.Text = isEdit ? $"Edit Room {_existing!.RoomNumber}" : "Add New Room (Auto Room Number)";
            lblHeaderTitle.Text = this.Text;

            cmbFloor.Enabled = !isEdit;
            cmbFloor.SelectedIndex = isEdit ? Math.Clamp(_existing!.Floor - 1, 0, 4) : 0;
            txtRoomNumber.Text = isEdit ? _existing!.RoomNumber : _ops.GetNextRoomNumberForFloor(1);
            cmbRoomType.SelectedItem = isEdit ? _existing!.RoomType : "Standard";
            nudRate.Value = isEdit ? Math.Max(100, _existing!.NightlyRate) : 1500m;

            int bedIdx = isEdit ? Math.Clamp(_existing!.BedCount - 1, 0, 2) : 0;
            cmbBeds.SelectedIndex = bedIdx;
            txtCapDisplay.Text = $"{(bedIdx + 1) * 2} Persons";

            txtAmenities.Text = isEdit ? _existing!.Amenities : "Wi-Fi, Air Conditioning, Television";
            txtDescription.Text = isEdit ? _existing!.Description : string.Empty;
            btnSave.Text = isEdit ? "Save Changes" : "Save New Room";
        }

        private void WireEvents()
        {
            bool isEdit = _existing != null;
            cmbFloor.SelectedIndexChanged += (s, e) =>
            {
                if (!isEdit)
                    txtRoomNumber.Text = _ops.GetNextRoomNumberForFloor(cmbFloor.SelectedIndex + 1);
            };
            cmbBeds.SelectedIndexChanged += (s, e) =>
            {
                txtCapDisplay.Text = $"{(cmbBeds.SelectedIndex + 1) * 2} Persons";
            };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnSave.Click += (s, e) =>
            {
                int beds = cmbBeds.SelectedIndex + 1;
                var rm = new Room
                {
                    RoomID = _existing?.RoomID ?? 0,
                    RoomNumber = txtRoomNumber.Text.Trim(),
                    Floor = cmbFloor.SelectedIndex + 1,
                    RoomType = cmbRoomType.SelectedItem?.ToString() ?? "Standard",
                    NightlyRate = nudRate.Value,
                    BedType = beds == 1 ? "1 Bed" : $"{beds} Beds",
                    MaxCapacity = beds * 2,
                    Amenities = txtAmenities.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                if (_ops.SaveRoom(rm, isEdit, out string msg))
                {
                    MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(msg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
        }
    }
}
