using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class DashboardForm : Form
    {
        private readonly HotelOperationsController _ops = new HotelOperationsController();
        public event Action? NavigateToReservationsRequested;

        public DashboardForm()
        {
            InitializeComponent();
            WinTheme.StyleGrid(dgvRecent);
            btnRefresh.Click += (s, e) =>
            {
                LoadDashboard();
                MessageBox.Show("Dashboard metrics refreshed.", "Refreshed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            lnkViewAll.LinkClicked += (s, e) => NavigateToReservationsRequested?.Invoke();
            this.Load += (s, e) => LoadDashboard();
        }

        private Panel CreateKpiCard(string title, string value, string sub, Color valueColor)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(4),
                Padding = new Padding(12, 10, 12, 10)
            };
            card.Controls.Add(new Label
            {
                Text = sub,
                Dock = DockStyle.Bottom,
                Height = 22,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.DimGray
            });
            card.Controls.Add(new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = valueColor,
                TextAlign = ContentAlignment.MiddleLeft
            });
            card.Controls.Add(new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.Gray
            });
            return card;
        }

        private void LoadDashboard()
        {
            try
            {
                DashboardSummary sum = _ops.GetDashboardSummary();
                kpiHost.Controls.Clear();
                kpiHost.Controls.Add(CreateKpiCard("TOTAL ROOMS", sum.TotalRooms.ToString(), $"{sum.AvailableRooms} Available Today", WinTheme.WinNavy), 0, 0);
                kpiHost.Controls.Add(CreateKpiCard("OCCUPIED ROOMS", $"{sum.OccupiedRooms} ({sum.OccupancyPercentage}%)", $"{sum.OtherStatusRooms} Cleaning / Maintenance", Color.Firebrick), 1, 0);
                kpiHost.Controls.Add(CreateKpiCard("RESERVED ROOMS", sum.ReservedRooms.ToString(), $"Across {sum.ReservedBookings} Active Booking(s)", Color.DarkOrange), 2, 0);
                kpiHost.Controls.Add(CreateKpiCard("REVENUE COLLECTED", WinTheme.FormatCurrency(sum.RevenueToday), $"{sum.ActiveGuests} Active Guest(s)", WinTheme.SeaGreen), 3, 0);

                lblArrivalsVal.Text = sum.TodaysCheckIns.ToString();
                lblDeparturesVal.Text = sum.TodaysCheckOuts.ToString();

                var recent = _ops.GetReservations("All", null).Take(6).Select(r => new
                {
                    ResID = $"#{r.ReservationID}",
                    GuestName = r.GuestName,
                    Rooms = $"Room {r.RoomNumbersDisplay}",
                    CheckIn = r.CheckInDate.ToString("MMM dd, yyyy"),
                    CheckOut = r.CheckOutDate.ToString("MMM dd, yyyy"),
                    NetTotal = WinTheme.FormatCurrency(r.GrandTotal),
                    r.Status
                }).ToList();

                dgvRecent.DataSource = recent;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard: " + ex.Message, "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
