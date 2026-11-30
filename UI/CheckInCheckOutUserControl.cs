using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class CheckInCheckOutUserControl : UserControl
    {
        private readonly int? _preselectCheckInResId;

        public CheckInCheckOutUserControl() : this(null) { }

        public CheckInCheckOutUserControl(int? preselectCheckInResId)
        {
            _preselectCheckInResId = preselectCheckInResId;
            InitializeComponent();
        }

        private void CheckInCheckOutUserControl_Load(object? sender, EventArgs e) => ShowCheckIn();
        private void btnCheckIn_Click(object? sender, EventArgs e) => ShowCheckIn();
        private void btnCheckOut_Click(object? sender, EventArgs e) => ShowCheckOut();

        private void ShowCheckIn()
        {
            SetTabStyle(true);
            LoadControl(new CheckInUserControl(_preselectCheckInResId, () => ShowCheckOut()));
        }

        private void ShowCheckOut()
        {
            SetTabStyle(false);
            LoadControl(new CheckOutUserControl());
        }

        private void SetTabStyle(bool checkInActive)
        {
            btnCheckIn.BackColor = checkInActive ? WinTheme.SteelBlue : ColorTranslator.FromHtml("#F1F5F9");
            btnCheckIn.ForeColor = checkInActive ? Color.White : WinTheme.WinNavy;

            btnCheckOut.BackColor = !checkInActive ? WinTheme.SteelBlue : ColorTranslator.FromHtml("#F1F5F9");
            btnCheckOut.ForeColor = !checkInActive ? Color.White : WinTheme.WinNavy;
        }

        private void LoadControl(UserControl uc)
        {
            foreach (Control c in pnlHandlingUC.Controls) c.Dispose();
            pnlHandlingUC.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlHandlingUC.Controls.Add(uc);
        }
    }
}
