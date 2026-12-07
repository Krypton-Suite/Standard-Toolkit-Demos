namespace FileOperationsExamples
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this._log = new Krypton.Toolkit.KryptonTextBox();
            this._btnLarge = new Krypton.Toolkit.KryptonButton();
            this._btnConflict = new Krypton.Toolkit.KryptonButton();
            this._btnPermanent = new Krypton.Toolkit.KryptonButton();
            this._btnRecycle = new Krypton.Toolkit.KryptonButton();
            this._btnRename = new Krypton.Toolkit.KryptonButton();
            this._btnMove = new Krypton.Toolkit.KryptonButton();
            this._btnCopy = new Krypton.Toolkit.KryptonButton();
            this._btnReset = new Krypton.Toolkit.KryptonButton();
            this._theme = new Krypton.Toolkit.KryptonThemeComboBox();
            this._lblSandbox = new Krypton.Toolkit.KryptonLabel();
            this._lblInstructions = new Krypton.Toolkit.KryptonWrapLabel();
            ((System.ComponentModel.ISupportInitialize)(this._theme)).BeginInit();
            this.SuspendLayout();
            // 
            // _log
            // 
            this._log.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._log.Location = new System.Drawing.Point(12, 225);
            this._log.Multiline = true;
            this._log.Name = "_log";
            this._log.ReadOnly = true;
            this._log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._log.Size = new System.Drawing.Size(736, 280);
            this._log.TabIndex = 23;
            // 
            // _btnLarge
            // 
            this._btnLarge.Location = new System.Drawing.Point(460, 185);
            this._btnLarge.Name = "_btnLarge";
            this._btnLarge.Size = new System.Drawing.Size(140, 28);
            this._btnLarge.TabIndex = 22;
            this._btnLarge.Values.Text = "Large copy";
            // 
            // _btnConflict
            // 
            this._btnConflict.Location = new System.Drawing.Point(314, 185);
            this._btnConflict.Name = "_btnConflict";
            this._btnConflict.Size = new System.Drawing.Size(140, 28);
            this._btnConflict.TabIndex = 21;
            this._btnConflict.Values.Text = "Name conflict";
            // 
            // _btnPermanent
            // 
            this._btnPermanent.Location = new System.Drawing.Point(158, 185);
            this._btnPermanent.Name = "_btnPermanent";
            this._btnPermanent.Size = new System.Drawing.Size(150, 28);
            this._btnPermanent.TabIndex = 20;
            this._btnPermanent.Values.Text = "Permanent delete";
            // 
            // _btnRecycle
            // 
            this._btnRecycle.Location = new System.Drawing.Point(12, 185);
            this._btnRecycle.Name = "_btnRecycle";
            this._btnRecycle.Size = new System.Drawing.Size(140, 28);
            this._btnRecycle.TabIndex = 19;
            this._btnRecycle.Values.Text = "Recycle";
            // 
            // _btnRename
            // 
            this._btnRename.Location = new System.Drawing.Point(370, 151);
            this._btnRename.Name = "_btnRename";
            this._btnRename.Size = new System.Drawing.Size(110, 28);
            this._btnRename.TabIndex = 18;
            this._btnRename.Values.Text = "Rename";
            // 
            // _btnMove
            // 
            this._btnMove.Location = new System.Drawing.Point(254, 151);
            this._btnMove.Name = "_btnMove";
            this._btnMove.Size = new System.Drawing.Size(110, 28);
            this._btnMove.TabIndex = 17;
            this._btnMove.Values.Text = "Move";
            // 
            // _btnCopy
            // 
            this._btnCopy.Location = new System.Drawing.Point(138, 151);
            this._btnCopy.Name = "_btnCopy";
            this._btnCopy.Size = new System.Drawing.Size(110, 28);
            this._btnCopy.TabIndex = 16;
            this._btnCopy.Values.Text = "Copy";
            // 
            // _btnReset
            // 
            this._btnReset.Location = new System.Drawing.Point(12, 151);
            this._btnReset.Name = "_btnReset";
            this._btnReset.Size = new System.Drawing.Size(120, 28);
            this._btnReset.TabIndex = 15;
            this._btnReset.Values.Text = "Reset sandbox";
            // 
            // _theme
            // 
            this._theme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._theme.DropDownWidth = 220;
            this._theme.Location = new System.Drawing.Point(538, 117);
            this._theme.Name = "_theme";
            this._theme.Size = new System.Drawing.Size(210, 22);
            this._theme.TabIndex = 14;
            // 
            // _lblSandbox
            // 
            this._lblSandbox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._lblSandbox.AutoSize = false;
            this._lblSandbox.Location = new System.Drawing.Point(12, 119);
            this._lblSandbox.Name = "_lblSandbox";
            this._lblSandbox.Size = new System.Drawing.Size(520, 24);
            this._lblSandbox.TabIndex = 13;
            // 
            // _lblInstructions
            // 
            this._lblInstructions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._lblInstructions.Location = new System.Drawing.Point(12, 15);
            this._lblInstructions.MaximumSize = new System.Drawing.Size(736, 0);
            this._lblInstructions.Name = "_lblInstructions";
            this._lblInstructions.Size = new System.Drawing.Size(728, 45);
            this._lblInstructions.Text = resources.GetString("_lblInstructions.Text");
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Controls.Add(this._log);
            this.Controls.Add(this._btnLarge);
            this.Controls.Add(this._btnConflict);
            this.Controls.Add(this._btnPermanent);
            this.Controls.Add(this._btnRecycle);
            this.Controls.Add(this._btnRename);
            this.Controls.Add(this._btnMove);
            this.Controls.Add(this._btnCopy);
            this.Controls.Add(this._btnReset);
            this.Controls.Add(this._theme);
            this.Controls.Add(this._lblSandbox);
            this.Controls.Add(this._lblInstructions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "File operation progress dialogs";
            ((System.ComponentModel.ISupportInitialize)(this._theme)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonTextBox _log;
        private Krypton.Toolkit.KryptonButton _btnLarge;
        private Krypton.Toolkit.KryptonButton _btnConflict;
        private Krypton.Toolkit.KryptonButton _btnPermanent;
        private Krypton.Toolkit.KryptonButton _btnRecycle;
        private Krypton.Toolkit.KryptonButton _btnRename;
        private Krypton.Toolkit.KryptonButton _btnMove;
        private Krypton.Toolkit.KryptonButton _btnCopy;
        private Krypton.Toolkit.KryptonButton _btnReset;
        private Krypton.Toolkit.KryptonThemeComboBox _theme;
        private Krypton.Toolkit.KryptonLabel _lblSandbox;
        private Krypton.Toolkit.KryptonWrapLabel _lblInstructions;
    }
}