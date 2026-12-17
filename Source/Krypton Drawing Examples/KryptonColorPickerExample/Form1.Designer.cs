namespace KryptonColorPickerExample
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.kpnlMain = new Krypton.Toolkit.KryptonPanel();
            this.tlpCompare = new System.Windows.Forms.TableLayoutPanel();
            this.kgbKrypton = new Krypton.Toolkit.KryptonGroupBox();
            this.tlpKrypton = new System.Windows.Forms.TableLayoutPanel();
            this.klblFlyout = new Krypton.Toolkit.KryptonLabel();
            this.kcmbFlyout = new Krypton.Toolkit.KryptonComboBox();
            this.klblMagnifier = new Krypton.Toolkit.KryptonLabel();
            this.knudMagnifier = new Krypton.Toolkit.KryptonNumericUpDown();
            this.klblZoom = new Krypton.Toolkit.KryptonLabel();
            this.knudZoom = new Krypton.Toolkit.KryptonNumericUpDown();
            this.klblFormats = new Krypton.Toolkit.KryptonLabel();
            this.kclbFormats = new Krypton.Toolkit.KryptonCheckedListBox();
            this.kchkUseSitedComponent = new Krypton.Toolkit.KryptonCheckBox();
            this.kbtnPickKrypton = new Krypton.Toolkit.KryptonButton();
            this.pnlKryptonSwatch = new System.Windows.Forms.Panel();
            this.klblKryptonResult = new Krypton.Toolkit.KryptonLabel();
            this.kgbNative = new Krypton.Toolkit.KryptonGroupBox();
            this.tlpNative = new System.Windows.Forms.TableLayoutPanel();
            this.klblNativeHint = new Krypton.Toolkit.KryptonWrapLabel();
            this.kbtnPickNative = new Krypton.Toolkit.KryptonButton();
            this.pnlNativeSwatch = new System.Windows.Forms.Panel();
            this.klblNativeResult = new Krypton.Toolkit.KryptonLabel();
            this.klblInstructions = new Krypton.Toolkit.KryptonWrapLabel();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.kryptonColorPicker1 = new Krypton.Drawing.KryptonColorPicker(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.kpnlMain)).BeginInit();
            this.kpnlMain.SuspendLayout();
            this.tlpCompare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kgbKrypton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kgbKrypton.Panel)).BeginInit();
            this.kgbKrypton.Panel.SuspendLayout();
            this.kgbKrypton.SuspendLayout();
            this.tlpKrypton.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbFlyout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kgbNative)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kgbNative.Panel)).BeginInit();
            this.kgbNative.Panel.SuspendLayout();
            this.kgbNative.SuspendLayout();
            this.tlpNative.SuspendLayout();
            this.SuspendLayout();
            // 
            // kpnlMain
            // 
            this.kpnlMain.Controls.Add(this.tlpCompare);
            this.kpnlMain.Controls.Add(this.klblInstructions);
            this.kpnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpnlMain.Location = new System.Drawing.Point(0, 0);
            this.kpnlMain.Name = "kpnlMain";
            this.kpnlMain.Padding = new System.Windows.Forms.Padding(12);
            this.kpnlMain.Size = new System.Drawing.Size(1079, 673);
            this.kpnlMain.TabIndex = 1;
            // 
            // tlpCompare
            // 
            this.tlpCompare.ColumnCount = 2;
            this.tlpCompare.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpCompare.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpCompare.Controls.Add(this.kgbKrypton, 0, 0);
            this.tlpCompare.Controls.Add(this.kgbNative, 1, 0);
            this.tlpCompare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCompare.Location = new System.Drawing.Point(12, 42);
            this.tlpCompare.Name = "tlpCompare";
            this.tlpCompare.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpCompare.RowCount = 1;
            this.tlpCompare.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCompare.Size = new System.Drawing.Size(1055, 619);
            this.tlpCompare.TabIndex = 1;
            // 
            // kgbKrypton
            // 
            this.kgbKrypton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kgbKrypton.Location = new System.Drawing.Point(3, 11);
            // 
            // kgbKrypton.Panel
            // 
            this.kgbKrypton.Panel.Controls.Add(this.tlpKrypton);
            this.kgbKrypton.Size = new System.Drawing.Size(574, 605);
            this.kgbKrypton.TabIndex = 0;
            this.kgbKrypton.Values.Heading = "KryptonColorPicker (screen dropper)";
            // 
            // tlpKrypton
            // 
            this.tlpKrypton.ColumnCount = 2;
            this.tlpKrypton.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpKrypton.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKrypton.Controls.Add(this.klblFlyout, 0, 0);
            this.tlpKrypton.Controls.Add(this.kcmbFlyout, 1, 0);
            this.tlpKrypton.Controls.Add(this.klblMagnifier, 0, 1);
            this.tlpKrypton.Controls.Add(this.knudMagnifier, 1, 1);
            this.tlpKrypton.Controls.Add(this.klblZoom, 0, 2);
            this.tlpKrypton.Controls.Add(this.knudZoom, 1, 2);
            this.tlpKrypton.Controls.Add(this.klblFormats, 0, 3);
            this.tlpKrypton.Controls.Add(this.kclbFormats, 1, 3);
            this.tlpKrypton.Controls.Add(this.kchkUseSitedComponent, 0, 4);
            this.tlpKrypton.Controls.Add(this.kbtnPickKrypton, 0, 5);
            this.tlpKrypton.Controls.Add(this.pnlKryptonSwatch, 0, 6);
            this.tlpKrypton.Controls.Add(this.klblKryptonResult, 1, 6);
            this.tlpKrypton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKrypton.Location = new System.Drawing.Point(0, 0);
            this.tlpKrypton.Name = "tlpKrypton";
            this.tlpKrypton.Padding = new System.Windows.Forms.Padding(8);
            this.tlpKrypton.RowCount = 7;
            this.tlpKrypton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpKrypton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpKrypton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpKrypton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKrypton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpKrypton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpKrypton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpKrypton.Size = new System.Drawing.Size(570, 581);
            this.tlpKrypton.TabIndex = 0;
            // 
            // klblFlyout
            // 
            this.klblFlyout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblFlyout.Location = new System.Drawing.Point(11, 11);
            this.klblFlyout.Name = "klblFlyout";
            this.klblFlyout.Size = new System.Drawing.Size(104, 26);
            this.klblFlyout.TabIndex = 0;
            this.klblFlyout.Values.Text = "Flyout";
            // 
            // kcmbFlyout
            // 
            this.kcmbFlyout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kcmbFlyout.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.kcmbFlyout.Location = new System.Drawing.Point(121, 11);
            this.kcmbFlyout.Name = "kcmbFlyout";
            this.kcmbFlyout.Size = new System.Drawing.Size(438, 26);
            this.kcmbFlyout.TabIndex = 1;
            // 
            // klblMagnifier
            // 
            this.klblMagnifier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblMagnifier.Location = new System.Drawing.Point(11, 43);
            this.klblMagnifier.Name = "klblMagnifier";
            this.klblMagnifier.Size = new System.Drawing.Size(104, 26);
            this.klblMagnifier.TabIndex = 2;
            this.klblMagnifier.Values.Text = "Magnifier";
            // 
            // knudMagnifier
            // 
            this.knudMagnifier.Dock = System.Windows.Forms.DockStyle.Left;
            this.knudMagnifier.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.knudMagnifier.Location = new System.Drawing.Point(121, 43);
            this.knudMagnifier.Maximum = new decimal(new int[] {
            21,
            0,
            0,
            0});
            this.knudMagnifier.Minimum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.knudMagnifier.Name = "knudMagnifier";
            this.knudMagnifier.Size = new System.Drawing.Size(80, 22);
            this.knudMagnifier.TabIndex = 3;
            this.knudMagnifier.Value = new decimal(new int[] {
            11,
            0,
            0,
            0});
            // 
            // klblZoom
            // 
            this.klblZoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblZoom.Location = new System.Drawing.Point(11, 75);
            this.klblZoom.Name = "klblZoom";
            this.klblZoom.Size = new System.Drawing.Size(104, 26);
            this.klblZoom.TabIndex = 4;
            this.klblZoom.Values.Text = "Zoom";
            // 
            // knudZoom
            // 
            this.knudZoom.Dock = System.Windows.Forms.DockStyle.Left;
            this.knudZoom.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.knudZoom.Location = new System.Drawing.Point(121, 75);
            this.knudZoom.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.knudZoom.Minimum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.knudZoom.Name = "knudZoom";
            this.knudZoom.Size = new System.Drawing.Size(80, 22);
            this.knudZoom.TabIndex = 5;
            this.knudZoom.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // klblFormats
            // 
            this.klblFormats.Dock = System.Windows.Forms.DockStyle.Top;
            this.klblFormats.Location = new System.Drawing.Point(11, 107);
            this.klblFormats.Name = "klblFormats";
            this.klblFormats.Size = new System.Drawing.Size(104, 20);
            this.klblFormats.TabIndex = 6;
            this.klblFormats.Values.Text = "Formats";
            // 
            // kclbFormats
            // 
            this.kclbFormats.CheckOnClick = true;
            this.kclbFormats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kclbFormats.Location = new System.Drawing.Point(121, 107);
            this.kclbFormats.Name = "kclbFormats";
            this.kclbFormats.Size = new System.Drawing.Size(438, 327);
            this.kclbFormats.TabIndex = 7;
            // 
            // kchkUseSitedComponent
            // 
            this.kchkUseSitedComponent.Checked = true;
            this.kchkUseSitedComponent.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tlpKrypton.SetColumnSpan(this.kchkUseSitedComponent, 2);
            this.kchkUseSitedComponent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kchkUseSitedComponent.Location = new System.Drawing.Point(11, 440);
            this.kchkUseSitedComponent.Name = "kchkUseSitedComponent";
            this.kchkUseSitedComponent.Size = new System.Drawing.Size(548, 26);
            this.kchkUseSitedComponent.TabIndex = 8;
            this.kchkUseSitedComponent.Values.Text = "Use the form-sited KryptonColorPicker (tray component)";
            // 
            // kbtnPickKrypton
            // 
            this.tlpKrypton.SetColumnSpan(this.kbtnPickKrypton, 2);
            this.kbtnPickKrypton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kbtnPickKrypton.Location = new System.Drawing.Point(11, 472);
            this.kbtnPickKrypton.Name = "kbtnPickKrypton";
            this.kbtnPickKrypton.Size = new System.Drawing.Size(548, 34);
            this.kbtnPickKrypton.TabIndex = 9;
            this.kbtnPickKrypton.Values.Text = "Pick from screen";
            this.kbtnPickKrypton.Click += new System.EventHandler(this.kbtnPickKrypton_Click);
            // 
            // pnlKryptonSwatch
            // 
            this.pnlKryptonSwatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKryptonSwatch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKryptonSwatch.Location = new System.Drawing.Point(11, 512);
            this.pnlKryptonSwatch.Name = "pnlKryptonSwatch";
            this.pnlKryptonSwatch.Size = new System.Drawing.Size(104, 58);
            this.pnlKryptonSwatch.TabIndex = 10;
            // 
            // klblKryptonResult
            // 
            this.klblKryptonResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblKryptonResult.Location = new System.Drawing.Point(121, 512);
            this.klblKryptonResult.Name = "klblKryptonResult";
            this.klblKryptonResult.Size = new System.Drawing.Size(438, 58);
            this.klblKryptonResult.TabIndex = 11;
            this.klblKryptonResult.Values.Text = "No colour sampled yet.";
            // 
            // kgbNative
            // 
            this.kgbNative.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kgbNative.Location = new System.Drawing.Point(583, 11);
            // 
            // kgbNative.Panel
            // 
            this.kgbNative.Panel.Controls.Add(this.tlpNative);
            this.kgbNative.Size = new System.Drawing.Size(469, 605);
            this.kgbNative.TabIndex = 1;
            this.kgbNative.Values.Heading = "Native ColorDialog";
            // 
            // tlpNative
            // 
            this.tlpNative.ColumnCount = 1;
            this.tlpNative.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNative.Controls.Add(this.klblNativeHint, 0, 0);
            this.tlpNative.Controls.Add(this.kbtnPickNative, 0, 1);
            this.tlpNative.Controls.Add(this.pnlNativeSwatch, 0, 2);
            this.tlpNative.Controls.Add(this.klblNativeResult, 0, 3);
            this.tlpNative.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNative.Location = new System.Drawing.Point(0, 0);
            this.tlpNative.Name = "tlpNative";
            this.tlpNative.Padding = new System.Windows.Forms.Padding(8);
            this.tlpNative.RowCount = 4;
            this.tlpNative.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNative.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpNative.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpNative.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpNative.Size = new System.Drawing.Size(465, 581);
            this.tlpNative.TabIndex = 0;
            // 
            // klblNativeHint
            // 
            this.klblNativeHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblNativeHint.LabelStyle = Krypton.Toolkit.LabelStyle.NormalControl;
            this.klblNativeHint.Location = new System.Drawing.Point(11, 8);
            this.klblNativeHint.Name = "klblNativeHint";
            this.klblNativeHint.Size = new System.Drawing.Size(443, 373);
            this.klblNativeHint.Text = resources.GetString("klblNativeHint.Text");
            // 
            // kbtnPickNative
            // 
            this.kbtnPickNative.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kbtnPickNative.Location = new System.Drawing.Point(11, 384);
            this.kbtnPickNative.Name = "kbtnPickNative";
            this.kbtnPickNative.Size = new System.Drawing.Size(443, 34);
            this.kbtnPickNative.TabIndex = 1;
            this.kbtnPickNative.Values.Text = "Show ColorDialog";
            this.kbtnPickNative.Click += new System.EventHandler(this.kbtnPickNative_Click);
            // 
            // pnlNativeSwatch
            // 
            this.pnlNativeSwatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNativeSwatch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNativeSwatch.Location = new System.Drawing.Point(11, 424);
            this.pnlNativeSwatch.Name = "pnlNativeSwatch";
            this.pnlNativeSwatch.Size = new System.Drawing.Size(443, 74);
            this.pnlNativeSwatch.TabIndex = 2;
            // 
            // klblNativeResult
            // 
            this.klblNativeResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblNativeResult.Location = new System.Drawing.Point(11, 504);
            this.klblNativeResult.Name = "klblNativeResult";
            this.klblNativeResult.Size = new System.Drawing.Size(443, 66);
            this.klblNativeResult.TabIndex = 3;
            this.klblNativeResult.Values.Text = "No colour chosen yet.";
            // 
            // klblInstructions
            // 
            this.klblInstructions.Dock = System.Windows.Forms.DockStyle.Top;
            this.klblInstructions.LabelStyle = Krypton.Toolkit.LabelStyle.NormalControl;
            this.klblInstructions.Location = new System.Drawing.Point(12, 12);
            this.klblInstructions.Name = "klblInstructions";
            this.klblInstructions.Size = new System.Drawing.Size(966, 30);
            this.klblInstructions.Text = resources.GetString("klblInstructions.Text");
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 673);
            this.Controls.Add(this.kpnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Krypton Color Picker";
            ((System.ComponentModel.ISupportInitialize)(this.kpnlMain)).EndInit();
            this.kpnlMain.ResumeLayout(false);
            this.kpnlMain.PerformLayout();
            this.tlpCompare.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kgbKrypton.Panel)).EndInit();
            this.kgbKrypton.Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kgbKrypton)).EndInit();
            this.kgbKrypton.ResumeLayout(false);
            this.tlpKrypton.ResumeLayout(false);
            this.tlpKrypton.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbFlyout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kgbNative.Panel)).EndInit();
            this.kgbNative.Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kgbNative)).EndInit();
            this.kgbNative.ResumeLayout(false);
            this.tlpNative.ResumeLayout(false);
            this.tlpNative.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel kpnlMain;
        private System.Windows.Forms.TableLayoutPanel tlpCompare;
        private KryptonGroupBox kgbKrypton;
        private System.Windows.Forms.TableLayoutPanel tlpKrypton;
        private KryptonLabel klblFlyout;
        private KryptonComboBox kcmbFlyout;
        private KryptonLabel klblMagnifier;
        private KryptonNumericUpDown knudMagnifier;
        private KryptonLabel klblZoom;
        private KryptonNumericUpDown knudZoom;
        private KryptonLabel klblFormats;
        private KryptonCheckedListBox kclbFormats;
        private KryptonCheckBox kchkUseSitedComponent;
        private KryptonButton kbtnPickKrypton;
        private System.Windows.Forms.Panel pnlKryptonSwatch;
        private KryptonLabel klblKryptonResult;
        private KryptonGroupBox kgbNative;
        private System.Windows.Forms.TableLayoutPanel tlpNative;
        private KryptonWrapLabel klblNativeHint;
        private KryptonButton kbtnPickNative;
        private System.Windows.Forms.Panel pnlNativeSwatch;
        private KryptonLabel klblNativeResult;
        private KryptonWrapLabel klblInstructions;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private Krypton.Drawing.KryptonColorPicker kryptonColorPicker1;
    }
}