using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public static class WinTheme
    {
        public static readonly Color CaptionBlue = ColorTranslator.FromHtml("#B0C4DE");
        public static readonly Color CaptionBorder = ColorTranslator.FromHtml("#93AECF");
        public static readonly Color SteelBlue = ColorTranslator.FromHtml("#4682B4");
        public static readonly Color SteelBlueDark = ColorTranslator.FromHtml("#36648B");
        public static readonly Color SeaGreen = ColorTranslator.FromHtml("#2E8B57");
        public static readonly Color SeaGreenDark = ColorTranslator.FromHtml("#246B43");
        public static readonly Color GoldAccent = ColorTranslator.FromHtml("#C5A059");
        public static readonly Color SilverBg = ColorTranslator.FromHtml("#C0C0C0");
        public static readonly Color WinSurface = ColorTranslator.FromHtml("#F4F6F9");
        public static readonly Color WinNavy = ColorTranslator.FromHtml("#1E2A38");

        public static string FormatCurrency(decimal amount) => $"₱{amount:N2}";

        public static string LettersOnly(string input) =>
            new string((input ?? string.Empty).Where(c => !char.IsDigit(c)).ToArray());

        public static string DigitsOnly(string input, int maxLen) =>
            new string((input ?? string.Empty).Where(char.IsDigit).Take(maxLen).ToArray());

        public static void StyleGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = true;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = SteelBlue;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 44;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 11.5f);
            grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#D0E4F7");
            grid.DefaultCellStyle.SelectionForeColor = WinNavy;
            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
            grid.RowTemplate.Height = 40;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static (Color Back, Color Fore) GetStatusColors(string status) => status switch
        {
            "Available" => (ColorTranslator.FromHtml("#D1FAE5"), ColorTranslator.FromHtml("#065F46")),
            "Reserved" or "Booked" => (ColorTranslator.FromHtml("#FEF3C7"), ColorTranslator.FromHtml("#92400E")),
            "Checked-In" or "Occupied" => (ColorTranslator.FromHtml("#FEE2E2"), ColorTranslator.FromHtml("#991B1B")),
            "Needs Housekeeping" => (ColorTranslator.FromHtml("#FFEDD5"), ColorTranslator.FromHtml("#9A3412")),
            "Under Maintenance" => (ColorTranslator.FromHtml("#E2E8F0"), ColorTranslator.FromHtml("#1E293B")),
            "Checked-Out" => (ColorTranslator.FromHtml("#DBEAFE"), ColorTranslator.FromHtml("#1E40AF")),
            "Cancelled" => (ColorTranslator.FromHtml("#E5E7EB"), ColorTranslator.FromHtml("#4B5563")),
            _ => (ColorTranslator.FromHtml("#F3F4F6"), ColorTranslator.FromHtml("#1F2937"))
        };

        private static readonly Dictionary<int, Bitmap?> _bedImageCache = new Dictionary<int, Bitmap?>();

        private static string? FindImagesDirectory()
        {
            string? dir = AppContext.BaseDirectory;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(dir); i++)
            {
                string candidate = Path.Combine(dir, "Images");
                if (Directory.Exists(candidate))
                    return candidate;
                dir = Directory.GetParent(dir)?.FullName;
            }
            return null;
        }

        private static Bitmap? LoadBedPhoto(int bedCount)
        {
            int count = bedCount == 3 ? 3 : bedCount == 2 ? 2 : 1;
            if (_bedImageCache.TryGetValue(count, out Bitmap? cached))
                return cached;

            Bitmap? loaded = null;
            try
            {
                string? imagesDir = FindImagesDirectory();
                if (imagesDir != null)
                {
                    string[] exts = { ".jpg", ".jpeg", ".png", ".bmp" };
                    string? match = null;

                    // Prefer exact numeric filename (e.g. 1.jpg, 2.png, 3.jpg)
                    foreach (string ext in exts)
                    {
                        string exact = Path.Combine(imagesDir, $"{count}{ext}");
                        if (File.Exists(exact))
                        {
                            match = exact;
                            break;
                        }
                    }

                    // Otherwise match files starting with the bed count (e.g. "1 Bed.jpg", "2 Beds.jpg", "3 beds.jpg")
                    if (match == null)
                    {
                        match = Directory.GetFiles(imagesDir)
                            .Where(f => exts.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase)
                                && !f.EndsWith(".lnk.png", StringComparison.OrdinalIgnoreCase))
                            .FirstOrDefault(f =>
                            {
                                string name = Path.GetFileNameWithoutExtension(f).Trim();
                                return name.Equals(count.ToString(), StringComparison.OrdinalIgnoreCase)
                                    || name.StartsWith(count + " ", StringComparison.OrdinalIgnoreCase)
                                    || name.StartsWith(count + "_", StringComparison.OrdinalIgnoreCase)
                                    || name.StartsWith(count + "-", StringComparison.OrdinalIgnoreCase);
                            });
                    }

                    if (match != null)
                    {
                        using var fs = new FileStream(match, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                        using var raw = Image.FromStream(fs);
                        loaded = new Bitmap(raw);
                    }
                }
            }
            catch
            {
                loaded = null;
            }

            _bedImageCache[count] = loaded;
            return loaded;
        }

        public static Bitmap CreateRoomPreviewBitmap(string roomType, int bedCount, int width = 268, int height = 150)
        {
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            int topBarH = 26;
            Bitmap? photo = LoadBedPhoto(bedCount);
            if (photo != null)
            {
                // Center-crop ("cover") the bed photo below the top bar so it fills cleanly without distortion
                int targetY = topBarH;
                int targetH = height - topBarH;
                float scale = Math.Max((float)width / photo.Width, (float)targetH / photo.Height);
                float drawW = photo.Width * scale;
                float drawH = photo.Height * scale;
                float drawX = (width - drawW) / 2f;
                float drawY = targetY + (targetH - drawH) / 2f;

                g.SetClip(new Rectangle(0, targetY, width, targetH));
                g.DrawImage(photo, drawX, drawY, drawW, drawH);
                g.ResetClip();

                using (var topBar = new SolidBrush(Color.FromArgb(230, 26, 38, 54)))
                    g.FillRectangle(topBar, 0, 0, width, topBarH);

                using (var font = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(roomType.ToUpperInvariant(), font, Brushes.White, new RectangleF(0, 0, width, topBarH), sf);

                return bmp;
            }

            Color wallTop = ColorTranslator.FromHtml("#F2F4F7");
            Color wallBottom = ColorTranslator.FromHtml("#E0E5EC");
            Color accent = ColorTranslator.FromHtml("#64748B");
            Color headboard = ColorTranslator.FromHtml("#52463C");

            if (roomType.Contains("Presidential", StringComparison.OrdinalIgnoreCase))
            {
                wallTop = ColorTranslator.FromHtml("#F8F1E0");
                wallBottom = ColorTranslator.FromHtml("#E8D9BA");
                accent = ColorTranslator.FromHtml("#B8860B");
                headboard = ColorTranslator.FromHtml("#442C1C");
            }
            else if (roomType.Contains("Executive", StringComparison.OrdinalIgnoreCase))
            {
                wallTop = ColorTranslator.FromHtml("#E8EEF6");
                wallBottom = ColorTranslator.FromHtml("#CFDBEA");
                accent = ColorTranslator.FromHtml("#2C5282");
                headboard = ColorTranslator.FromHtml("#233044");
            }
            else if (roomType.Contains("Junior", StringComparison.OrdinalIgnoreCase))
            {
                wallTop = ColorTranslator.FromHtml("#E8F5F1");
                wallBottom = ColorTranslator.FromHtml("#CDE6DE");
                accent = ColorTranslator.FromHtml("#2A806C");
                headboard = ColorTranslator.FromHtml("#344944");
            }
            else if (roomType.Contains("Deluxe", StringComparison.OrdinalIgnoreCase))
            {
                wallTop = ColorTranslator.FromHtml("#EBF2FA");
                wallBottom = ColorTranslator.FromHtml("#D4E2F2");
                accent = SteelBlue;
                headboard = ColorTranslator.FromHtml("#3A485C");
            }

            using (var wallBrush = new LinearGradientBrush(new Rectangle(0, 0, width, height), wallTop, wallBottom, 90f))
                g.FillRectangle(wallBrush, 0, 0, width, (int)(height * 0.72));

            using (var floorBrush = new SolidBrush(ColorTranslator.FromHtml("#B89474")))
                g.FillRectangle(floorBrush, 0, (int)(height * 0.72), width, height - (int)(height * 0.72));

            // Header strip
            using (var topBar = new SolidBrush(Color.FromArgb(230, 26, 38, 54)))
                g.FillRectangle(topBar, 0, 0, width, 26);

            using (var font = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString(roomType.ToUpperInvariant(), font, Brushes.White, new RectangleF(0, 0, width, 26), sf);

            // Beds
            int count = bedCount == 3 ? 3 : bedCount == 2 ? 2 : 1;
            int bedY = (int)(height * 0.50);
            int bedH = (int)(height * 0.34);
            using var hbBrush = new SolidBrush(headboard);
            using var accBrush = new SolidBrush(accent);

            if (count == 1)
            {
                g.FillRectangle(hbBrush, 68, bedY - 14, 132, 24);
                g.FillRectangle(Brushes.White, 64, bedY, 140, bedH);
                g.FillRectangle(accBrush, 64, bedY + bedH / 2, 140, bedH / 2);
            }
            else if (count == 2)
            {
                foreach (int x in new[] { 34, 146 })
                {
                    g.FillRectangle(hbBrush, x + 2, bedY - 12, 84, 22);
                    g.FillRectangle(Brushes.White, x, bedY, 88, bedH);
                    g.FillRectangle(accBrush, x, bedY + bedH / 2, 88, bedH / 2);
                }
            }
            else
            {
                foreach (int x in new[] { 20, 96, 172 })
                {
                    g.FillRectangle(hbBrush, x + 2, bedY - 10, 68, 20);
                    g.FillRectangle(Brushes.White, x, bedY, 72, bedH);
                    g.FillRectangle(accBrush, x, bedY + bedH / 2, 72, bedH / 2);
                }
            }

            return bmp;
        }
    }
}
