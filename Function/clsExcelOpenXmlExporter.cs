using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace MIS.Function
{
    public class clsExcelOpenXmlExporter
    {
        private clsFile dbFile;
        private clsFunction dbFunction;
        private clsAPI dbAPI;
        const uint REPORT_HEADER_ROW_COUNT = 5;

        // ============================================================
        // HELPER: Remove invalid XML characters for Excel OpenXML
        // ============================================================
        private static string SanitizeExcelText(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            int length = value.Length;

            for (int i = 0; i < length; i++)
            {
                char c = value[i];

                if (c == '\t' ||
                    c == '\n' ||
                    c == '\r' ||
                    (c >= 0x20 && c <= 0xD7FF) ||
                    (c >= 0xE000 && c <= 0xFFFD))
                {
                    continue;
                }

                // Allocate only when an invalid character is found.
                char[] buffer = new char[length];

                value.CopyTo(0, buffer, 0, i);

                int index = i;

                for (int j = i + 1; j < length; j++)
                {
                    c = value[j];

                    if (c == '\t' ||
                        c == '\n' ||
                        c == '\r' ||
                        (c >= 0x20 && c <= 0xD7FF) ||
                        (c >= 0xE000 && c <= 0xFFFD))
                    {
                        buffer[index++] = c;
                    }
                }

                return new string(buffer, 0, index);
            }

            // No invalid characters. Return original string.
            return value;
        }

        // ============================================================
        // EXPORT LISTVIEW TO EXCEL WITH MULTIPLE TAB SHEETS
        // FIX: Invalid XML / Hexadecimal characters
        // ============================================================
        public bool ExportListViewToExcelWithTabSheet(
            ListView listView,
            string filePath,
            Dictionary<string, DataSet> dataSets,
            Dictionary<string, string> tabJsonTabMenu)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                return ExportCore(filePath, dataSets, tabJsonTabMenu, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Excel Export", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally { Cursor.Current = Cursors.Default; }
        }

        public bool ExportCore(string filePath, Dictionary<string, DataSet> dataSets,
            Dictionary<string, string> tabJsonTabMenu, clsExportProgress progress)
        {
            bool isValid = false;
            Stopwatch exportTimer = Stopwatch.StartNew();

            Debug.WriteLine("===== ExportListViewToExcelWithTabSheet =====");

            Debug.WriteLine($"DataSets       : {dataSets?.Count}");
            Debug.WriteLine($"JsonTabMenu    : {tabJsonTabMenu}");

            Debug.WriteLine($"Report ID:{clsReport.ClassReportID}");
            Debug.WriteLine($"Report Type:{clsReport.ClassReportDesc}");

            Debug.WriteLine($"Search Report ID:{clsSearch.ClassReportID}");
            Debug.WriteLine($"Search Report Type:{clsSearch.ClassReportDescription}");

            if (tabJsonTabMenu != null)
            {
                foreach (var kvp in tabJsonTabMenu)
                {
                    Debug.WriteLine(
                        $"tabJsonTabMenu -> Key: {kvp.Key}, Value: {kvp.Value}"
                    );
                }
            }

            Debug.WriteLine($"filePath:{filePath}");
            Debug.WriteLine($"dataSets count:{dataSets?.Count}");

            dbFile = new clsFile();
            dbFunction = new clsFunction();

            clsSearch.ClassExportStartTime =
                dbFunction.GetRequestTime(clsDefines.gNull);

            try
            {
                if (dataSets == null || dataSets.Count == 0)
                    return false;

                if (tabJsonTabMenu == null || tabJsonTabMenu.Count == 0)
                    return false;

                // ====================================================
                // Excluded columns from JSON
                // ====================================================
                string excludeFilePath =
                    dbFile.sRespFullPath + "respExcludeExportColumn.json";

                HashSet<string> excludedColumnsSet =
                    dbFile.loadExcludedColumns(excludeFilePath);

                string finalPath = filePath;

                FileInfo excelFile = new FileInfo(finalPath);

                if (dbFile.IsFileOpen(excelFile.FullName))
                {
                    throw new IOException("The file is already open. Please close it and try again.");
                }

                long total = 0;
                foreach (var tab in tabJsonTabMenu)
                {
                    DataSet source;
                    if (dataSets.TryGetValue(tab.Key, out source) && source != null)
                        foreach (DataTable table in source.Tables) total += table.Rows.Count;
                }
                if (progress != null) progress.SetTotal(total);
                // ====================================================
                // Create spreadsheet document (OpenXML)
                // ====================================================
                using (SpreadsheetDocument document =
                    SpreadsheetDocument.Create(
                        finalPath,
                        SpreadsheetDocumentType.Workbook))
                {
                    WorkbookPart workbookPart =
                        document.AddWorkbookPart();

                    workbookPart.Workbook = new Workbook();

                    // =================================================
                    // Add styles
                    // =================================================
                    WorkbookStylesPart stylesPart =
                        workbookPart.AddNewPart<WorkbookStylesPart>();

                    stylesPart.Stylesheet = CreateStylesheet();
                    stylesPart.Stylesheet.Save();

                    Sheets sheets =
                        document.WorkbookPart.Workbook
                            .AppendChild(new Sheets());

                    uint sheetId = 1;

                    // =================================================
                    // Process each tab
                    // =================================================
                    foreach (var tab in tabJsonTabMenu)
                    {
                        string tabKey = tab.Key;

                        string tabName =
                            SanitizeExcelText(tab.Value ?? "");

                        if (!dataSets.ContainsKey(tabKey) ||
                            dataSets[tabKey] == null ||
                            dataSets[tabKey].Tables.Count == 0)
                        {
                            continue;
                        }

                        DataSet ds = dataSets[tabKey];
                        if (progress != null) progress.Stage("Calculating column widths", tabName);
                        bool isSummary = tabName == "Summary";
                        var tableColumns = new Dictionary<DataTable, List<DataColumn>>();
                        foreach (DataTable table in ds.Tables)
                            tableColumns.Add(table, table.Columns.Cast<DataColumn>()
                                .Where(c => !excludedColumnsSet.Contains(c.ColumnName)).ToList());

                        string generatedOn = isSummary ? dbFunction.getCurrentDateTime() : "";
                        string[] reportHeader = isSummary ? BuildReportHeader(
                            SanitizeExcelText(clsReport.ClassReportDesc),
                            clsSearch.ClassDateFrom, clsSearch.ClassDateTo,
                            clsSearch.ClassDetailDateFrom, clsSearch.ClassDetailDateTo,
                            "System", generatedOn) : new string[0];
                        Stopwatch sheetTimer = Stopwatch.StartNew();
                        Columns columns = CalculateColumns(ds, tableColumns, isSummary, reportHeader);
                        Debug.WriteLine($"{tabName}: width scan {sheetTimer.ElapsedMilliseconds} ms");
                        sheetTimer.Restart();
                        if (progress != null) progress.Stage("Writing records", tabName);

                        WorksheetPart worksheetPart =
                            workbookPart.AddNewPart<WorksheetPart>();

                        string relationshipId =
                            workbookPart.GetIdOfPart(worksheetPart);

                        // =============================================
                        // Write worksheet
                        // =============================================
                        using (OpenXmlWriter writer =
                            OpenXmlWriter.Create(worksheetPart))
                        {
                            writer.WriteStartElement(new Worksheet());

                            // =========================================
                            // Hide column A for Summary
                            // =========================================
                            if (columns.HasChildren)
                                writer.WriteElement(columns);

                            writer.WriteStartElement(new SheetData());

                            string previousBValue = "";

                            uint currentRowIndex = 1;

                            // =========================================
                            // Report Information Header
                            // =========================================
                            if (isSummary)
                            {
                                WriteReportHeader(writer, reportHeader, 1);

                                currentRowIndex +=
                                    REPORT_HEADER_ROW_COUNT;
                            }

                            // =========================================
                            // Process DataTables
                            // =========================================
                            foreach (DataTable table in ds.Tables)
                            {
                                var includedColumns = tableColumns[table];
                                bool writeHeader = !isSummary;

                                // =====================================
                                // Column Headers
                                // =====================================
                                if (writeHeader)
                                {
                                    writer.WriteStartElement(new Row());

                                    foreach (var col in includedColumns)
                                    {
                                        string cleanColumnName =
                                            SanitizeExcelText(
                                                col.ColumnName);

                                        writer.WriteElement(
                                            CreateTextCell(
                                                cleanColumnName,
                                                1
                                            )
                                        );
                                    }

                                    writer.WriteEndElement();

                                    currentRowIndex++;
                                }

                                // =====================================
                                // Data Rows
                                // =====================================
                                foreach (DataRow row in table.Rows)
                                {
                                    writer.WriteStartElement(new Row());

                                    int excelColPos = 1;

                                    string colAValue = "", colBValue = "", colCValue = "";
                                    if (isSummary)
                                    {
                                        if (table.Columns.Count > 0) colAValue = row[0]?.ToString() ?? "";
                                        if (table.Columns.Count > 1) colBValue = row[1]?.ToString() ?? "";
                                        if (table.Columns.Count > 2) colCValue = row[2]?.ToString() ?? "";
                                    }

                                    uint rowStyle = 0;

                                    // =================================
                                    // Summary Sheet Styling
                                    // =================================
                                    if (isSummary)
                                    {
                                        if (
                                            colBValue == "GRAND TOTAL" ||

                                            (colAValue == "7" &&
                                             colBValue == "CURRENT SLA %") ||

                                            (colAValue == "2" &&
                                             colBValue.StartsWith(
                                                 "OVERALL REQUESTS") &&
                                             clsSearch.ClassReportID == 53) ||

                                            (colAValue == "3" &&
                                             colBValue == "OVERALL REQUESTS") ||

                                            (colAValue == "4" &&
                                             colBValue == "REQUEST WITHIN SLA") ||

                                            (colAValue == "6" &&
                                             colBValue == "REQUEST PER TEAM LEAD") ||

                                            (colAValue == "1" &&
                                             colBValue ==
                                             "NEGATIVE/UNSUCCESSFUL ACTIVITY")
                                        )
                                        {
                                            rowStyle = 2; // Dark Blue
                                        }
                                        else if (
                                            colAValue == "0" &&
                                            colBValue == "-")
                                        {
                                            rowStyle = 4; // White row
                                        }
                                        else if (
                                            ((colAValue == "3" ||
                                              colAValue == "4") &&
                                             colCValue == "TOTAL") ||

                                            (colAValue == "7" &&
                                             colBValue != "CURRENT SLA %" &&
                                             colBValue != "GRAND TOTAL")
                                        )
                                        {
                                            rowStyle = 3; // Light Green
                                        }
                                    }

                                    // =================================
                                    // Write each cell
                                    // =================================
                                    foreach (DataColumn col
                                        in includedColumns)
                                    {
                                        string cellRawValue =
                                            row[col.Ordinal]?.ToString() ?? "";

                                        // =============================
                                        // FIX: Remove invalid XML chars
                                        // =============================
                                        string cleanCellValue =
                                            SanitizeExcelText(
                                                cellRawValue);

                                        uint cellStyle = rowStyle;

                                        // =============================
                                        // REQUEST PER TEAM LEAD
                                        // =============================
                                        if (
                                            isSummary &&
                                            colAValue == "6" &&
                                            colBValue ==
                                            "REQUEST PER TEAM LEAD")
                                        {
                                            if (excelColPos >= 4 &&
                                                excelColPos <= 9)
                                            {
                                                cellStyle = 5; // Green
                                            }

                                            if (excelColPos == 10 ||
                                                excelColPos == 11)
                                            {
                                                cellStyle = 6; // Orange
                                            }

                                            if (excelColPos >= 12 &&
                                                excelColPos <= 15)
                                            {
                                                cellStyle = 7; // Red
                                            }
                                        }

                                        // =============================
                                        // REQUEST PER TEAM LEAD
                                        // GRAND TOTAL
                                        // =============================
                                        if (
                                            isSummary &&
                                            colAValue == "6" &&
                                            colBValue == "GRAND TOTAL" &&
                                            excelColPos >= 4 &&
                                            excelColPos <= 15)
                                        {
                                            cellStyle = 5; // Green
                                        }

                                        // =============================
                                        // Deduplicate Column B
                                        // =============================
                                        if (
                                            isSummary &&
                                            excelColPos == 2)
                                        {
                                            if (
                                                cleanCellValue ==
                                                previousBValue &&
                                                cleanCellValue != "")
                                            {
                                                cleanCellValue = "-";
                                            }
                                            else
                                            {
                                                previousBValue =
                                                    cleanCellValue;
                                            }
                                        }

                                        // =============================
                                        // Create sanitized Excel cell
                                        // =============================
                                        var cell = CreateTextCell(
                                            cleanCellValue,
                                            cellStyle
                                        );

                                        writer.WriteElement(cell);

                                        excelColPos++;
                                    }

                                    writer.WriteEndElement(); // Row

                                    currentRowIndex++;
                                    if (progress != null) progress.RecordWritten();
                                }
                            }

                            writer.WriteEndElement(); // SheetData
                            writer.WriteEndElement(); // Worksheet

                            writer.Close();
                        }

                        // =============================================
                        // Add worksheet entry
                        // =============================================
                        Debug.WriteLine($"{tabName}: worksheet write {sheetTimer.ElapsedMilliseconds} ms");
                        sheets.Append(new Sheet()
                        {
                            Id = relationshipId,
                            SheetId = sheetId++,
                            Name = tabName.Length > 31
                                ? tabName.Substring(0, 31)
                                : tabName
                        });
                    }

                    // =================================================
                    // Finalize workbook
                    // =================================================
                    // Column widths were written during streaming; no DOM reload.

                    if (progress != null) progress.Stage("Finalizing workbook", "");
                    workbookPart.Workbook.Save();
                }

                // ====================================================
                // Export successful
                // ====================================================
                isValid = true;

                Debug.WriteLine(
                    "Excel export completed successfully."
                );
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"An error occurred in Export to Excel: " +
                    $"\nError: {ex.Message}"
                );

                throw;
            }
            finally
            {
                exportTimer.Stop();
                Debug.WriteLine($"Excel export total: {exportTimer.ElapsedMilliseconds} ms");
            }

            return isValid;
        }

        private static Cell CreateTextCell(string text, uint styleIndex = 0)
        {
            // Always write as shared string alternative is possible, but writing inline string is simpler
            var cell = new Cell()
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text ?? string.Empty)
            };
            if (styleIndex > 0)
                cell.StyleIndex = styleIndex;
            return cell;
        }

        private Stylesheet CreateStylesheet()
        {
            // General font settings
            string defaultFontName = "Courier New";
            double defaultFontSize = 10;

            // Fonts
            Fonts fonts = new Fonts(
                new Font( // 0 - Default
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                ),
                new Font( // 1 - Header (white, bold)
                    new Bold(),
                    new Color() { Rgb = "FFFFFF" },
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                ),
                new Font( // 2 - Dark Blue rows (white bold)
                    new Bold(),
                    new Color() { Rgb = "FFFFFF" },
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                ),
                new Font( // 3 - Light Green rows (black)
                    new Color() { Rgb = "000000" },
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                ),
                new Font( // 4 - White hidden rows
                    new Color() { Rgb = "FFFFFF" },
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                ),
                new Font( // 5 - Green highlight (black, bold)
                    new Bold(),
                    new Color() { Rgb = "000000" },
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                ),
                new Font( // 6 - Orange highlight (black, bold)
                    new Bold(),
                    new Color() { Rgb = "000000" },
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                ),
                new Font( // 7 - Red highlight (white, bold)
                    new Bold(),
                    new Color() { Rgb = "FFFFFF" },
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                ),
                new Font( // 8 - Bold only (for Column P)
                    new Bold(),
                    new Color() { Rgb = "000000" },
                    new FontName() { Val = defaultFontName },
                    new FontSize() { Val = defaultFontSize }
                )
            );

            // Fills
            Fills fills = new Fills(
                new Fill(new PatternFill() { PatternType = PatternValues.None }),   // 0
                new Fill(new PatternFill() { PatternType = PatternValues.Gray125 }), // 1
                new Fill(new PatternFill( // 2 - Header background (Dark Blue)
                    new ForegroundColor { Rgb = "1F4E78" })
                { PatternType = PatternValues.Solid }),
                new Fill(new PatternFill( // 3 - Light Green row
                    new ForegroundColor { Rgb = "C6EFCE" })
                { PatternType = PatternValues.Solid }),
                new Fill(new PatternFill( // 4 - White row (hidden)
                    new ForegroundColor { Rgb = "FFFFFF" })
                { PatternType = PatternValues.Solid }),
                new Fill(new PatternFill( // 5 - Green highlight
                    new ForegroundColor { Rgb = "92D050" })
                { PatternType = PatternValues.Solid }),
                new Fill(new PatternFill( // 6 - Orange highlight
                    new ForegroundColor { Rgb = "F4B084" })
                { PatternType = PatternValues.Solid }),
                new Fill(new PatternFill( // 7 - Red highlight
                    new ForegroundColor { Rgb = "FF0000" })
                { PatternType = PatternValues.Solid })
            );

            // Borders
            Borders borders = new Borders(
                new Border(), // 0 - None
                new Border(   // 1 - Thin border all sides
                    new LeftBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                    new RightBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                    new TopBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                    new BottomBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                    new DiagonalBorder()
                )
            );

            // Cell formats (index = StyleIndex used in code)
            CellFormats cellFormats = new CellFormats(
                new CellFormat() { FontId = 0, FillId = 0, BorderId = 0 }, // 0 - default
                new CellFormat() { FontId = 1, FillId = 2, BorderId = 1, ApplyFill = true, ApplyFont = true }, // 1 - Header
                new CellFormat() { FontId = 2, FillId = 2, BorderId = 1, ApplyFill = true, ApplyFont = true }, // 2 - Dark Blue row
                new CellFormat() { FontId = 3, FillId = 3, BorderId = 1, ApplyFill = true, ApplyFont = true }, // 3 - Light Green row
                new CellFormat() { FontId = 4, FillId = 4, BorderId = 1, ApplyFill = true, ApplyFont = true }, // 4 - White row
                new CellFormat() { FontId = 5, FillId = 5, BorderId = 1, ApplyFill = true, ApplyFont = true }, // 5 - Green highlight
                new CellFormat() { FontId = 6, FillId = 6, BorderId = 1, ApplyFill = true, ApplyFont = true }, // 6 - Orange highlight
                new CellFormat() { FontId = 7, FillId = 7, BorderId = 1, ApplyFill = true, ApplyFont = true }, // 7 - Red highlight
                new CellFormat() { FontId = 8, FillId = 0, BorderId = 1, ApplyFont = true } // 8 - Bold only
            );

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }

        // Widths must precede SheetData in the worksheet XML.
        private static Columns CalculateColumns(DataSet ds,
            Dictionary<DataTable, List<DataColumn>> tableColumns,
            bool isSummary, string[] reportHeader)
        {
            int count = isSummary ? 2 : 0;
            foreach (DataTable table in ds.Tables)
                if (!isSummary || table.Rows.Count > 0)
                    count = Math.Max(count, tableColumns[table].Count);

            int[] lengths = new int[count];
            foreach (string header in reportHeader)
                lengths[1] = Math.Max(lengths[1], header.Length);

            string previousBValue = "";
            foreach (DataTable table in ds.Tables)
            {
                var included = tableColumns[table];
                if (!isSummary)
                    for (int i = 0; i < included.Count; i++)
                        lengths[i] = Math.Max(lengths[i], SanitizeExcelText(included[i].ColumnName).Length);

                foreach (DataRow row in table.Rows)
                {
                    for (int i = 0; i < included.Count; i++)
                    {
                        // Width is capped at 50; no further scan needed for saturated columns.
                        if (lengths[i] >= 48) continue;
                        string value = SanitizeExcelText(row[included[i].Ordinal]?.ToString() ?? "");
                        if (isSummary && i == 1)
                        {
                            if (value == previousBValue && value != "") value = "-";
                            else previousBValue = value;
                        }
                        lengths[i] = Math.Max(lengths[i], value.Length);
                    }
                }
            }

            var columns = new Columns();
            for (int i = 0; i < count; i++)
                columns.Append(new Column
                {
                    Min = (uint)(i + 1),
                    Max = (uint)(i + 1),
                    Width = Math.Max(12, Math.Min(50, (double)lengths[i] + 2)),
                    CustomWidth = true,
                    Hidden = isSummary && i == 0
                });
            return columns;
        }

        private static string CleanXmlString(string text)
        {
            return SanitizeExcelText(text);
        }

        private static string[] BuildReportHeader(string reportType,
            string dateFrom, string dateTo, string detailDateFrom,
            string detailDateTo, string generatedBy, string generatedOn)
        {
            return new[]
            {
                SanitizeExcelText($"Report Type: {reportType}"),
                SanitizeExcelText($"Summary Date Range: {detailDateFrom} - {detailDateTo}"),
                SanitizeExcelText($"Daily Date Range: {dateFrom} - {dateTo}"),
                SanitizeExcelText($"Generated By: {generatedBy}"),
                SanitizeExcelText($"Generated On: {generatedOn}")
            };
        }

        private static void WriteReportHeader(OpenXmlWriter writer,
            string[] reportHeader, uint columnIndex)
        {
            foreach (string value in reportHeader)
            {
                writer.WriteStartElement(new Row());
                writer.WriteElement(CreateTextCell("", columnIndex));
                writer.WriteElement(CreateTextCell(value, columnIndex + 1));
                writer.WriteEndElement();
            }
            writer.WriteStartElement(new Row());
            writer.WriteEndElement();
        }
    }
}
