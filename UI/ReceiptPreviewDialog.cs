using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class ReceiptPreviewDialog : Form
    {
        private readonly string _receiptText;

        public ReceiptPreviewDialog(
            Reservation res,
            string guestContact,
            string receiptTitle,
            string paymentMethod,
            string referenceNumber,
            decimal amountPaidNow,
            decimal amountTendered,
            decimal changeGiven,
            List<ReservationAddOn> addOns)
        {
            InitializeComponent();

            _receiptText = BuildReceiptText(
                res, guestContact, receiptTitle, paymentMethod,
                referenceNumber, amountPaidNow, amountTendered, changeGiven, addOns);
            txtReceipt.Text = _receiptText;

            btnPrint.Click += (s, e) =>
            {
                using var doc = new PrintDocument();
                doc.PrintPage += (ps, pe) =>
                {
                    pe.Graphics?.DrawString(_receiptText, new Font("Consolas", 10f), Brushes.Black, new PointF(40, 40));
                };
                using var preview = new PrintPreviewDialog { Document = doc, Width = 700, Height = 600 };
                preview.ShowDialog(this);
            };
            btnDone.Click += (s, e) => this.Close();
        }

        private static string BuildReceiptText(
            Reservation res,
            string guestContact,
            string receiptTitle,
            string paymentMethod,
            string referenceNumber,
            decimal amountPaidNow,
            decimal amountTendered,
            decimal changeGiven,
            List<ReservationAddOn> addOns)
        {
            var sb = new StringBuilder();
            string orNo = $"OR-{DateTime.Now:yyyy}-{res.ReservationID}-{Random.Shared.Next(100, 999)}";
            sb.AppendLine("==================================================");
            sb.AppendLine("      HOTEL RESERVATION & BILLING SYSTEM");
            sb.AppendLine("   Ermita.st, Balayan, Batangas, Philippines");
            sb.AppendLine("         VAT Reg. TIN 000-123-456-000");
            sb.AppendLine("==================================================");
            sb.AppendLine($"  {receiptTitle}");
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine($"Receipt No.    : {orNo}");
            sb.AppendLine($"Date Issued    : {DateTime.Now:MMM dd, yyyy hh:mm tt}");
            sb.AppendLine($"Reservation ID : #{res.ReservationID}");
            sb.AppendLine($"Cashier        : {UserSession.CurrentFullName} ({UserSession.CurrentRole})");
            sb.AppendLine($"Guest          : {res.GuestName} ({guestContact})");
            sb.AppendLine($"Room(s)        : {res.RoomNumbersDisplay}");
            sb.AppendLine($"Stay Dates     : {res.CheckInDate:MMM dd, yyyy} -> {res.CheckOutDate:MMM dd, yyyy}");
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine($"Room Charges Subtotal : {WinTheme.FormatCurrency(res.RoomSubtotal),18}");
            sb.AppendLine($"Discount ({res.DiscountRate}%)        : -{WinTheme.FormatCurrency(res.Discount),17}");

            foreach (var a in addOns)
            {
                string label = $"Add-On: {a.ItemName} (x{a.Quantity})";
                if (label.Length > 28) label = label.Substring(0, 28);
                sb.AppendLine($"{label,-28} : {WinTheme.FormatCurrency(a.TotalAmount),15}");
            }

            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine($"VATable Sales         : {WinTheme.FormatCurrency(res.VatableAmount),18}");
            sb.AppendLine($"12% VAT Amount        : {WinTheme.FormatCurrency(res.VatAmount),18}");
            sb.AppendLine($"NET GRAND TOTAL       : {WinTheme.FormatCurrency(res.GrandTotal),18}");
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine($"Paid Now ({paymentMethod,-10}): {WinTheme.FormatCurrency(amountPaidNow),18}");
            if (!string.IsNullOrWhiteSpace(referenceNumber))
                sb.AppendLine($"16-Digit Ref No.      : {referenceNumber,18}");
            if (paymentMethod == "Cash" && amountTendered > 0)
            {
                sb.AppendLine($"Cash Tendered         : {WinTheme.FormatCurrency(amountTendered),18}");
                sb.AppendLine($"Change Given          : {WinTheme.FormatCurrency(changeGiven),18}");
            }
            sb.AppendLine($"Total Cumulative Paid : {WinTheme.FormatCurrency(res.AmountPaid),18}");
            sb.AppendLine($"REMAINING BALANCE DUE : {WinTheme.FormatCurrency(res.BalanceDue),18}");
            sb.AppendLine("==================================================");
            sb.AppendLine("   Thank you for staying with us in Balayan!");
            sb.AppendLine("==================================================");
            return sb.ToString();
        }
    }
}
