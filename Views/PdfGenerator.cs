using System;
using System.Collections.Generic;
using System.Text;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using static System.Net.Mime.MediaTypeNames;

namespace visual2_1125170080.Views
{
    public class WindowsFontResolver : IFontResolver
    {
        public string DefaultFontName => "Arial";

        public byte[]? GetFont(string faceName)
        {
            string fontPath = faceName switch
            {
                "Arial#Regular" => @"C:\Windows\Fonts\arial.ttf",
                "Arial#Bold" => @"C:\Windows\Fonts\arialbd.ttf",
                _ => @"C:\Windows\Fonts\arial.ttf"
            };

            return File.ReadAllBytes(fontPath);
        }

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
            {
                return new FontResolverInfo(isBold ? "Arial#Bold" : "Arial#Regular");
            }
            return null;
        }
    }

    public class PdfGenerator
    {
        public PdfGenerator()
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        }
        public void generateReceiptPdf(string filename, string title, string subtitle, Dictionary<string, string> mapReceipt)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveFileDialog.Title = $"Save {filename}";
                saveFileDialog.FileName = $"{filename}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = saveFileDialog.FileName;

                        PdfDocument pdfDocument = new PdfDocument();
                        pdfDocument.Info.Title = filename;

                        PdfPage page = pdfDocument.AddPage();
                        page.Size = PdfSharp.PageSize.A5;
                        page.Orientation = PdfSharp.PageOrientation.Portrait;

                        XGraphics gfx = XGraphics.FromPdfPage(page);
                        XFont titleFont = new XFont("Arial", 18, XFontStyleEx.Bold);
                        XFont headerFont = new XFont("Arial", 9, XFontStyleEx.Bold);
                        XFont normalFont = new XFont("Arial", 9, XFontStyleEx.Regular);

                        double[] margins = { 40, 40, 40 };

                        double y = margins[2];

                        gfx.DrawString(title, titleFont, XBrushes.Black,
                            new XRect(margins[0], y, page.Width - margins[0] - margins[1], 30),
                            XStringFormats.TopCenter
                        );
                        y += 45;

                        gfx.DrawString(subtitle, normalFont, XBrushes.Black, margins[0], y);
                        y += 18;

                        double[] columnWidths = { 100, 120 };

                        double rowHeight = 25;
                        double x = margins[0];

                        foreach (var item in mapReceipt)
                        {
                            x = margins[0];
                            string key = item.Key;
                            string value = item.Value;

                            gfx.DrawString(key, normalFont, XBrushes.Black,
                                new XRect(x + 3, y, columnWidths[0] - 6, rowHeight),
                                XStringFormats.CenterLeft
                            );
                            x += columnWidths[0];

                            gfx.DrawString($": {value}", normalFont, XBrushes.Black,
                                    new XRect(x + 3, y, columnWidths[1] - 6, rowHeight),
                                    XStringFormats.CenterLeft
                            );
                            y += rowHeight;
                        }

                        pdfDocument.Save(filePath);
                        pdfDocument.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error generating PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void generateBalancePdf(string filePath, string heading, string title, string subtitle, string balance, string account, string transaction, DataGridView dataGridView)
        {
            PdfDocument pdfDocument = new PdfDocument();
            pdfDocument.Info.Title = title;

            PdfPage page = pdfDocument.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            page.Orientation = PdfSharp.PageOrientation.Portrait;

            XGraphics gfx = XGraphics.FromPdfPage(page);
            XFont titleFont = new XFont("Arial", 18, XFontStyleEx.Bold);
            XFont headerFont = new XFont("Arial", 9, XFontStyleEx.Bold);
            XFont normalFont = new XFont("Arial", 9, XFontStyleEx.Regular);

            double[] margins = { 40, 40, 40 };

            double y = margins[2];

            gfx.DrawString(heading, titleFont, XBrushes.Black,
                new XRect(margins[0], y, page.Width - margins[0] - margins[1], 30),
                XStringFormats.TopCenter
            );

            y += 45;

            gfx.DrawString(subtitle, normalFont, XBrushes.Black, margins[0], y);
            y += 18;

            gfx.DrawString(account, normalFont, XBrushes.Black, margins[0], y);
            y += 18;

            gfx.DrawString(transaction, normalFont, XBrushes.Black, margins[0], y);
            y += 18;

            gfx.DrawString(balance, headerFont, XBrushes.Black, margins[0], y);
            y += 30;

            // Table configuration
            double[] columnWidths =
            {
            100, // Created At
            120, // Account Number
            140, // Account Name
            110, // Current Amount
            100, // Transaction
            100  // Purpose
        };

            double rowHeight = 25;
            double x = margins[0];

            // Draw table header
            drawTableHeader(gfx, x, y, columnWidths, rowHeight, headerFont, dataGridView);
            y += rowHeight;

            // Draw table data
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.IsNewRow)
                    continue;

                // Check page overflow
                if (y + rowHeight > page.Height - 40)
                {
                    page = pdfDocument.AddPage();
                    page.Size = PdfSharp.PageSize.A4;
                    page.Orientation = PdfSharp.PageOrientation.Landscape;

                    gfx = XGraphics.FromPdfPage(page);
                    y = margins[2];

                    // Repeat header on new page
                    drawTableHeader(gfx, margins[0], y, columnWidths, rowHeight, headerFont, dataGridView);
                    y += rowHeight;
                }

                x = margins[0];

                for (int i = 0; i < dataGridView.Columns.Count; i++)
                {
                    string value = row.Cells[i].Value?.ToString() ?? "";

                    XRect rect = new XRect(
                        x,
                        y,
                        columnWidths[i],
                        rowHeight
                    );

                    gfx.DrawRectangle(XPens.Black, rect);

                    gfx.DrawString(value, normalFont, XBrushes.Black,
                        new XRect(x + 3, y, columnWidths[i] - 6, rowHeight),
                        XStringFormats.CenterLeft
                    );

                    x += columnWidths[i];
                }

                y += rowHeight;
            }

            // Save PDF
            pdfDocument.Save(filePath);
            pdfDocument.Close();
        }

        private void drawTableHeader(XGraphics gfx, double x, double y, double[] columnWidths, double rowHeight, XFont headerFont, DataGridView dataGridView)
        {
            for (int i = 0; i < dataGridView.Columns.Count; i++)
            {
                XRect rect = new XRect(x, y, columnWidths[i], rowHeight);

                gfx.DrawRectangle(XBrushes.LightGray, rect);
                gfx.DrawRectangle(XPens.Black, rect);

                gfx.DrawString(
                    dataGridView.Columns[i].HeaderText,
                    headerFont,
                    XBrushes.Black,
                    rect,
                    XStringFormats.Center
                );

                x += columnWidths[i];
            }
        }
    }
}