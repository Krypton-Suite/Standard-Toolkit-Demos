using System;
using System.Drawing;
using System.Windows.Forms;

using Krypton.Toolkit;
using Krypton.Toolkit.Utilities;

namespace KryptonSpreadsheetExample
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private KryptonPanel panelCommands;
        private FlowLayoutPanel flowCommands;
        private KryptonLabel labelHelp;
        private KryptonButton buttonUndo;
        private KryptonButton buttonRedo;
        private KryptonButton buttonBold;
        private KryptonButton buttonCurrency;
        private KryptonButton buttonSort;
        private KryptonButton buttonFilter;
        private KryptonButton buttonClearFilter;
        private KryptonButton buttonSheet;
        private KryptonButton buttonOpen;
        private KryptonButton buttonSave;
        private KryptonButton buttonLight;
        private KryptonButton buttonDark;
        private KryptonButton buttonPreview;
        private KryptonSpreadsheet spreadsheet;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCommands = new KryptonPanel();
            this.flowCommands = new FlowLayoutPanel();
            this.labelHelp = new KryptonLabel();
            this.buttonUndo = new KryptonButton();
            this.buttonRedo = new KryptonButton();
            this.buttonBold = new KryptonButton();
            this.buttonCurrency = new KryptonButton();
            this.buttonSort = new KryptonButton();
            this.buttonFilter = new KryptonButton();
            this.buttonClearFilter = new KryptonButton();
            this.buttonSheet = new KryptonButton();
            this.buttonOpen = new KryptonButton();
            this.buttonSave = new KryptonButton();
            this.buttonLight = new KryptonButton();
            this.buttonDark = new KryptonButton();
            this.buttonPreview = new KryptonButton();
            this.spreadsheet = new KryptonSpreadsheet();
            ((System.ComponentModel.ISupportInitialize)this.panelCommands).BeginInit();
            this.panelCommands.SuspendLayout();
            this.flowCommands.SuspendLayout();
            this.SuspendLayout();
            //
            // panelCommands
            //
            this.panelCommands.Controls.Add(this.flowCommands);
            this.panelCommands.Controls.Add(this.labelHelp);
            this.panelCommands.Dock = DockStyle.Top;
            this.panelCommands.Location = new Point(0, 0);
            this.panelCommands.Name = "panelCommands";
            this.panelCommands.Size = new Size(1100, 120);
            this.panelCommands.TabIndex = 0;
            //
            // flowCommands
            //
            this.flowCommands.Controls.Add(this.buttonUndo);
            this.flowCommands.Controls.Add(this.buttonRedo);
            this.flowCommands.Controls.Add(this.buttonBold);
            this.flowCommands.Controls.Add(this.buttonCurrency);
            this.flowCommands.Controls.Add(this.buttonSort);
            this.flowCommands.Controls.Add(this.buttonFilter);
            this.flowCommands.Controls.Add(this.buttonClearFilter);
            this.flowCommands.Controls.Add(this.buttonSheet);
            this.flowCommands.Controls.Add(this.buttonOpen);
            this.flowCommands.Controls.Add(this.buttonSave);
            this.flowCommands.Controls.Add(this.buttonLight);
            this.flowCommands.Controls.Add(this.buttonDark);
            this.flowCommands.Controls.Add(this.buttonPreview);
            this.flowCommands.Dock = DockStyle.Fill;
            this.flowCommands.Location = new Point(0, 0);
            this.flowCommands.Name = "flowCommands";
            this.flowCommands.Padding = new Padding(8, 4, 8, 4);
            this.flowCommands.Size = new Size(1100, 72);
            this.flowCommands.TabIndex = 0;
            //
            // labelHelp
            //
            this.labelHelp.AutoSize = false;
            this.labelHelp.Dock = DockStyle.Top;
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new Size(1100, 48);
            this.labelHelp.Values.Text = "Type formulas to complete names and outline references. Column F shows SUM, SUMIF, TEXT, union, and an array constant. H2 spills SEQUENCE. I2 is LET, J2 is LAMBDA, and K shows INDIRECT, OFFSET, Stock[Qty], and FILTER.";
            //
            // buttons
            //
            SizeButton(this.buttonUndo, "Undo", 72, this.buttonUndo_Click);
            SizeButton(this.buttonRedo, "Redo", 72, this.buttonRedo_Click);
            SizeButton(this.buttonBold, "Bold", 64, this.buttonBold_Click);
            SizeButton(this.buttonCurrency, "Currency", 88, this.buttonCurrency_Click);
            SizeButton(this.buttonSort, "Sort", 64, this.buttonSort_Click);
            SizeButton(this.buttonFilter, "Filter", 72, this.buttonFilter_Click);
            SizeButton(this.buttonClearFilter, "Clear filter", 104, this.buttonClearFilter_Click);
            SizeButton(this.buttonSheet, "Add sheet", 96, this.buttonSheet_Click);
            SizeButton(this.buttonOpen, "Open", 72, this.buttonOpen_Click);
            SizeButton(this.buttonSave, "Save", 72, this.buttonSave_Click);
            SizeButton(this.buttonLight, "Light", 64, this.buttonLight_Click);
            SizeButton(this.buttonDark, "Dark", 64, this.buttonDark_Click);
            SizeButton(this.buttonPreview, "Print preview", 120, this.buttonPreview_Click);
            //
            // spreadsheet
            //
            this.spreadsheet.Dock = DockStyle.Fill;
            this.spreadsheet.Location = new Point(0, 120);
            this.spreadsheet.Name = "spreadsheet";
            this.spreadsheet.Size = new Size(1100, 580);
            this.spreadsheet.TabIndex = 1;
            //
            // Form1
            //
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1100, 700);
            this.Controls.Add(this.spreadsheet);
            this.Controls.Add(this.panelCommands);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "KryptonSpreadsheet Example";
            this.Load += new EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)this.panelCommands).EndInit();
            this.panelCommands.ResumeLayout(false);
            this.flowCommands.ResumeLayout(false);
            this.flowCommands.PerformLayout();
            this.ResumeLayout(false);
        }

        private static void SizeButton(KryptonButton button, string text, int width, EventHandler click)
        {
            button.AutoSize = false;
            button.Size = new Size(width, 28);
            button.Text = text;
            button.Click += click;
        }
    }
}
