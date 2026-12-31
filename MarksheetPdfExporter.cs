using System.Diagnostics;
using System.Drawing.Printing;

namespace Student_Record_Management_System;

// Exports a formatted A4 Amrapali University Provisional Statement of Marks as a PDF
// using Windows' built-in "Microsoft Print to PDF" printer (no external NuGet packages).
public static class MarksheetPdfExporter
{
    public static void ExportStudentMarksheetPdf(Student st, DataManager data)
    {
        var rows = data.GetStudentMarksheet(st.UniversityRollNo, out double obt, out int max,
            out int credits, out double cgpa, out double pct, out string res);

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "PDF Files (*.pdf)|*.pdf";
            sfd.FileName = $"{st.FirstName}_{st.LastName}_{st.UniversityRollNo}_Marksheet.pdf";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                PrintDocument doc = new PrintDocument();
                doc.DefaultPageSettings.Margins = new Margins(35, 35, 35, 35);

                // Check if "Microsoft Print to PDF" is installed
                bool hasPdfPrinter = false;
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    if (printer.Equals("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        hasPdfPrinter = true;
                        break;
                    }
                }

                if (hasPdfPrinter)
                {
                    doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    doc.PrinterSettings.PrintToFile = true;
                    doc.PrinterSettings.PrintFileName = sfd.FileName;
                }
                else
                {
                    using (PrintDialog pd = new PrintDialog { Document = doc })
                    {
                        if (pd.ShowDialog() != DialogResult.OK) return;
                    }
                }

                int rowIndex = 0;
                doc.PrintPage += (s, ev) =>
                {
                    if (ev.Graphics == null) return;
                    Graphics g = ev.Graphics;
                    int left = ev.MarginBounds.Left;
                    int right = ev.MarginBounds.Right;
                    int width = right - left;
                    float y = ev.MarginBounds.Top;

                    Font fUni = new Font("Segoe UI", 16f, FontStyle.Bold);
                    Font fSub = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                    Font fTitle = new Font("Segoe UI", 11.5f, FontStyle.Bold);
                    Font fBold = new Font("Segoe UI", 9f, FontStyle.Bold);
                    Font fReg = new Font("Segoe UI", 8.5f, FontStyle.Regular);
                    Font fTblHead = new Font("Segoe UI", 7.5f, FontStyle.Bold);
                    Font fTblCell = new Font("Segoe UI", 7.5f, FontStyle.Regular);

                    StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center };

                    // 1. University Header
                    g.DrawString("Amrapali University", fUni, Brushes.DarkBlue, new RectangleF(left, y, width, 28), centerFmt);
                    y += 26;
                    g.DrawString("Shiksha Nagar, Lamachaur Kaladhungi Road, Haldwani - 263139", fSub, Brushes.Black, new RectangleF(left, y, width, 18), centerFmt);
                    y += 20;
                    g.DrawString("STATEMENT OF MARKS (PROVISIONAL)", fTitle, Brushes.Black, new RectangleF(left, y, width, 22), centerFmt);
                    y += 20;
                    g.DrawString($"{st.CourseName.ToUpper()} EXAMINATION", fBold, Brushes.DarkSlateGray, new RectangleF(left, y, width, 18), centerFmt);
                    y += 24;

                    g.DrawLine(new Pen(Color.DarkBlue, 1.5f), left, y, right, y);
                    y += 10;

                    // 2. Student Info + Photo Box on Top Right
                    int photoSize = 85;
                    Rectangle photoRect = new Rectangle(right - photoSize, (int)y, photoSize, photoSize);
                    g.DrawRectangle(Pens.Gray, photoRect);

                    Image? photo = LoadImage(st.ImagePath);
                    if (photo != null)
                    {
                        g.DrawImage(photo, photoRect);
                        photo.Dispose();
                    }
                    else
                    {
                        StringFormat midCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("No Photo", fReg, Brushes.Gray, photoRect, midCenter);
                    }

                    int infoLeft2 = left + 275;
                    int valOffset1 = 122;
                    int valOffset2 = 84;
                    g.DrawString("Name of Candidate", fBold, Brushes.Black, left, y);
                    g.DrawString($": {st.FirstName} {st.LastName}", fBold, Brushes.Black, left + valOffset1, y);
                    g.DrawString("Student ID", fReg, Brushes.Black, infoLeft2, y);
                    g.DrawString($": {st.Id}", fReg, Brushes.Black, infoLeft2 + valOffset2, y);
                    y += 20;
                    g.DrawString("University Roll No", fBold, Brushes.Black, left, y);
                    g.DrawString($": {st.UniversityRollNo}", fBold, Brushes.Black, left + valOffset1, y);
                    g.DrawString("Course", fReg, Brushes.Black, infoLeft2, y);
                    g.DrawString($": {st.CourseName}", fReg, Brushes.Black, infoLeft2 + valOffset2, y);
                    y += 20;
                    g.DrawString("Gender", fReg, Brushes.Black, left, y);
                    g.DrawString($": {st.Gender}", fReg, Brushes.Black, left + valOffset1, y);
                    g.DrawString("Birth Date", fReg, Brushes.Black, infoLeft2, y);
                    g.DrawString($": {st.BirthDate:dd-MM-yyyy}", fReg, Brushes.Black, infoLeft2 + valOffset2, y);
                    y += 20;
                    g.DrawString("Phone", fReg, Brushes.Black, left, y);
                    g.DrawString($": {st.Phone}", fReg, Brushes.Black, left + valOffset1, y);
                    y += 32;

                    // 3. Marks Table (13 columns)
                    int[] colWidths = { 52, 62, 163, 28, 38, 38, 40, 38, 38, 40, 32, 44, 48 };
                    string[] headers = { "Type", "Code", "Subject", "Cr", "MaxE", "MaxI", "MaxT", "ObtE", "ObtI", "ObtT", "GP", "Grd", "CrObt" };

                    float tableWidth = colWidths.Sum();
                    float scale = width / tableWidth;
                    int[] scaledW = colWidths.Select(w => (int)Math.Floor(w * scale)).ToArray();

                    // Header row
                    float x = left;
                    int headH = 24;
                    g.FillRectangle(new SolidBrush(Color.FromArgb(30, 41, 59)), left, y, scaledW.Sum(), headH);
                    for (int c = 0; c < headers.Length; c++)
                    {
                        RectangleF cellRect = new RectangleF(x, y, scaledW[c], headH);
                        g.DrawRectangle(Pens.DarkGray, x, y, scaledW[c], headH);
                        g.DrawString(headers[c], fTblHead, Brushes.White, cellRect,
                            new StringFormat { Alignment = c == 2 ? StringAlignment.Near : StringAlignment.Center, LineAlignment = StringAlignment.Center });
                        x += scaledW[c];
                    }
                    y += headH;

                    // Data rows
                    int rowH = 22;
                    while (rowIndex < rows.Count)
                    {
                        if (y + rowH > ev.MarginBounds.Bottom - 95)
                        {
                            ev.HasMorePages = true;
                            return;
                        }

                        var r = rows[rowIndex];
                        string subName = r.SubjectName.Length > 28 ? r.SubjectName.Substring(0, 28) + ".." : r.SubjectName;
                        string[] vals =
                        {
                            r.Type, r.SubjectCode, subName, r.Credit.ToString(),
                            r.MaxExt.ToString(), r.MaxInt.ToString(), r.MaxTotal.ToString(),
                            r.ObtExt, r.ObtInt, r.ObtTotal, r.GradePoint, r.Grade, r.CreditObt
                        };

                        StringFormat cellCenterFmt = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center,
                            FormatFlags = StringFormatFlags.NoWrap,
                            Trimming = StringTrimming.None
                        };
                        StringFormat cellLeftFmt = new StringFormat
                        {
                            Alignment = StringAlignment.Near,
                            LineAlignment = StringAlignment.Center,
                            FormatFlags = StringFormatFlags.NoWrap,
                            Trimming = StringTrimming.EllipsisCharacter
                        };

                        x = left;
                        for (int c = 0; c < vals.Length; c++)
                        {
                            RectangleF cellRect = c == 2
                                ? new RectangleF(x + 3, y, scaledW[c] - 6, rowH)
                                : new RectangleF(x, y, scaledW[c], rowH);
                            g.DrawRectangle(Pens.LightGray, x, y, scaledW[c], rowH);
                            g.DrawString(vals[c], fTblCell, Brushes.Black, cellRect, c == 2 ? cellLeftFmt : cellCenterFmt);
                            x += scaledW[c];
                        }
                        y += rowH;
                        rowIndex++;
                    }

                    y += 14;

                    // 4. Bottom Summary Box
                    Rectangle sumBox = new Rectangle(left, (int)y, scaledW.Sum(), 58);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(244, 246, 249)), sumBox);
                    g.DrawRectangle(new Pen(Color.DarkBlue, 1.2f), sumBox);

                    double actualPct = max > 0 ? Math.Round((obt / max) * 100.0, 2, MidpointRounding.AwayFromZero) : 0;
                    g.DrawString($"Total Max Marks: {max}     |     Total Marks Obtained: {obt:0.##}     |     Actual %: {actualPct:0.00}%", fBold, Brushes.Black, left + 12, y + 10);
                    g.DrawString($"Total Credits: {credits}     |     SGPA / CGPA: {cgpa:0.00} / 10     |     Eq. % (CGPA×9.5): {pct:0.00}%     |     Result: {res}",
                        fBold, Brushes.DarkBlue, left + 12, y + 32);

                    y += 72;
                    g.DrawString("NOTE: Generated by Student Record Management System for academic/informational purposes only.",
                        fReg, Brushes.Gray, left, y);

                    ev.HasMorePages = false;
                };

                doc.Print();

                DialogResult openChoice = MessageBox.Show(
                    "PDF marksheet saved successfully!\n\nDo you want to open it now?",
                    "Export PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (openChoice == DialogResult.Yes && File.Exists(sfd.FileName))
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not export PDF: " + ex.Message, "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private static Image? LoadImage(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
        try
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                return Image.FromStream(fs);
        }
        catch { return null; }
    }
}
