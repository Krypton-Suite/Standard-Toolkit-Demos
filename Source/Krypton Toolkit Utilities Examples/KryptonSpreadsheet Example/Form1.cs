#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner(aka Wagnerp) & Simon Coghlan(aka Smurf-IV), tobitege, et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System;
using System.Windows.Forms;

using Krypton.Toolkit;
using Krypton.Toolkit.Utilities;

namespace KryptonSpreadsheetExample;

public partial class Form1 : KryptonForm
{
    private readonly KryptonManager _manager;

    public Form1()
    {
        InitializeComponent();
        _manager = new KryptonManager();
        FormClosed += (_, _) => _manager.Dispose();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        var sheet = spreadsheet.ActiveWorksheet;
        if (sheet == null)
        {
            return;
        }

        spreadsheet.Workbook!.BeginUpdate();
        try
        {
            sheet.SetValue(Cell("A1"), "Item");
            sheet.SetValue(Cell("B1"), "Qty");
            sheet.SetValue(Cell("C1"), "Price");
            sheet.SetValue(Cell("D1"), "Total");
            sheet.SetValue(Cell("A2"), "Bolts");
            sheet.SetValue(Cell("B2"), 12d);
            sheet.SetValue(Cell("C2"), 0.35d);
            sheet.SetFormula(Cell("D2"), "=B2*C2");
            sheet.SetValue(Cell("A3"), "Nuts");
            sheet.SetValue(Cell("B3"), 40d);
            sheet.SetValue(Cell("C3"), 0.12d);
            sheet.SetFormula(Cell("D3"), "=B3*C3");
            sheet.SetValue(Cell("A4"), "Washers");
            sheet.SetValue(Cell("B4"), 8d);
            sheet.SetValue(Cell("C4"), 0.08d);
            sheet.SetFormula(Cell("D4"), "=B4*C4");
            sheet.SetFormula(Cell("D5"), "=SUM(D2:D4)");
            sheet.SetValue(Cell("F1"), "Checks");
            sheet.SetFormula(Cell("F2"), "=SUM(B:B)");
            sheet.SetFormula(Cell("F3"), "=SUMIF(B2:B4,\">10\")");
            sheet.SetFormula(Cell("F4"), "=TEXT(D5,\"0.00\")");
            sheet.SetFormula(Cell("F5"), "=SUM((D2,D4))");
            sheet.SetFormula(Cell("F6"), "=SUM({1,2,3})");
            sheet.AddTable("Stock", KryptonSpreadsheetRange.Parse("A1:D4"));
            sheet.SetValue(Cell("H1"), "Spill");
            sheet.SetFormula(Cell("H2"), "=SEQUENCE(3)");
            sheet.SetValue(Cell("I1"), "LET");
            sheet.SetFormula(Cell("I2"), "=LET(x,2,y,x+3,x*y)");
            sheet.SetValue(Cell("J1"), "LAMBDA");
            sheet.SetFormula(Cell("J2"), "=LAMBDA(x,x+1)(3)");
            sheet.SetValue(Cell("K1"), "Lookup");
            sheet.SetFormula(Cell("K2"), "=INDIRECT(\"B2\")");
            sheet.SetFormula(Cell("K3"), "=OFFSET(B2,1,0)");
            sheet.SetFormula(Cell("K4"), "=SUM(Stock[Qty])");
            sheet.SetFormula(Cell("K5"), "=SUM(FILTER(B2:B4,B2:B4>10))");

            var header = sheet.GetStyle(Cell("A1")).Clone();
            header.Bold = true;
            header.HorizontalAlignment = KryptonSpreadsheetHorizontalAlignment.Center;
            for (var column = 1; column <= 4; column++)
            {
                sheet.SetStyle(new KryptonSpreadsheetAddress(column, 1), header);
            }

            var money = sheet.GetStyle(Cell("C2")).Clone();
            money.NumberFormat = KryptonSpreadsheetNumberFormat.Currency(2);
            money.Borders.Bottom = new KryptonSpreadsheetBorderEdge
            {
                Style = KryptonSpreadsheetBorderLineStyle.Thin
            };
            foreach (var address in new[] { "C2", "C3", "C4", "D2", "D3", "D4", "D5" })
            {
                sheet.SetStyle(Cell(address), money);
            }

            sheet.FreezePanes(1, 0);
        }
        finally
        {
            spreadsheet.Workbook.EndUpdate();
        }

        spreadsheet.Workbook.AddWorksheet("Notes").SetValue(Cell("A1"), "Select D2 and drag the fill handle down to copy the formula. Open and save XLSX, CSV, or TSV.");
        spreadsheet.Workbook.AcceptChanges();
        spreadsheet.Workbook.History.Clear();
    }

    private void buttonUndo_Click(object? sender, EventArgs e) => spreadsheet.Undo();

    private void buttonRedo_Click(object? sender, EventArgs e) => spreadsheet.Redo();

    private void buttonBold_Click(object? sender, EventArgs e)
    {
        var sheet = spreadsheet.ActiveWorksheet;
        var style = sheet?.GetStyle(spreadsheet.ActiveCell).Clone();
        if (sheet == null || style == null)
        {
            return;
        }

        style.Bold = !style.Bold;
        sheet.SetStyle(spreadsheet.ActiveCell, style);
    }

    private void buttonCurrency_Click(object? sender, EventArgs e)
    {
        var sheet = spreadsheet.ActiveWorksheet;
        var style = sheet?.GetStyle(spreadsheet.ActiveCell).Clone();
        if (sheet == null || style == null)
        {
            return;
        }

        style.NumberFormat = KryptonSpreadsheetNumberFormat.Currency(2);
        sheet.SetStyle(spreadsheet.ActiveCell, style);
    }

    private void buttonSort_Click(object? sender, EventArgs e) =>
        spreadsheet.SortSelection(KryptonSpreadsheetSortDirection.Ascending);

    private void buttonFilter_Click(object? sender, EventArgs e) => spreadsheet.FilterByActiveCell();

    private void buttonClearFilter_Click(object? sender, EventArgs e) => spreadsheet.ClearFilter();

    private void buttonSheet_Click(object? sender, EventArgs e) => spreadsheet.Workbook?.AddWorksheet();

    private void buttonOpen_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Spreadsheet (*.xlsx;*.csv;*.tsv)|*.xlsx;*.csv;*.tsv|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            spreadsheet.Workbook = KryptonSpreadsheetWorkbook.Load(dialog.FileName);
        }
    }

    private void buttonSave_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel workbook (*.xlsx)|*.xlsx|CSV (*.csv)|*.csv|TSV (*.tsv)|*.tsv",
            FileName = "workbook.xlsx"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK && spreadsheet.Workbook != null)
        {
            spreadsheet.Workbook.Save(dialog.FileName);
        }
    }

    private void buttonLight_Click(object? sender, EventArgs e) =>
        _manager.GlobalPaletteMode = PaletteMode.Microsoft365Blue;

    private void buttonDark_Click(object? sender, EventArgs e) =>
        _manager.GlobalPaletteMode = PaletteMode.Microsoft365BlackDarkMode;

    private void buttonPreview_Click(object? sender, EventArgs e) => spreadsheet.ShowPrintPreview();

    private static KryptonSpreadsheetAddress Cell(string text) => KryptonSpreadsheetAddress.Parse(text);
}
