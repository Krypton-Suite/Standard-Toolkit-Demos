namespace KryptonCaptionFormExample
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
            Krypton.Toolkit.KryptonFormCaptionItem kryptonFormCaptionItem1 = new Krypton.Toolkit.KryptonFormCaptionItem();
            Krypton.Toolkit.KryptonFormCaptionItem kryptonFormCaptionItem2 = new Krypton.Toolkit.KryptonFormCaptionItem();
            Krypton.Toolkit.KryptonFormCaptionItem kryptonFormCaptionItem3 = new Krypton.Toolkit.KryptonFormCaptionItem();
            Krypton.Toolkit.KryptonFormCaptionItem kryptonFormCaptionItem4 = new Krypton.Toolkit.KryptonFormCaptionItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.kryptonTextBox1 = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonButton1 = new Krypton.Toolkit.KryptonButton();
            this.kryptonComboBox1 = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonThemeListBox1 = new Krypton.Toolkit.KryptonThemeListBox();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonComboBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonTextBox1
            // 
            this.kryptonTextBox1.Location = new System.Drawing.Point(0, 0);
            this.kryptonTextBox1.Name = "kryptonTextBox1";
            this.kryptonTextBox1.Size = new System.Drawing.Size(100, 23);
            this.kryptonTextBox1.TabIndex = 6;
            this.kryptonTextBox1.Text = "kryptonTextBox1";
            // 
            // kryptonButton1
            // 
            this.kryptonButton1.Location = new System.Drawing.Point(0, 0);
            this.kryptonButton1.Name = "kryptonButton1";
            this.kryptonButton1.Size = new System.Drawing.Size(90, 25);
            this.kryptonButton1.TabIndex = 7;
            this.kryptonButton1.Values.Text = "kryptonButton1";
            // 
            // kryptonComboBox1
            // 
            this.kryptonComboBox1.Location = new System.Drawing.Point(0, 0);
            this.kryptonComboBox1.Name = "kryptonComboBox1";
            this.kryptonComboBox1.Size = new System.Drawing.Size(160, 22);
            this.kryptonComboBox1.TabIndex = 8;
            this.kryptonComboBox1.Text = "kryptonComboBox1";
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(88, 20);
            this.kryptonLabel1.TabIndex = 9;
            this.kryptonLabel1.Values.Text = "kryptonLabel1";
            // 
            // kryptonThemeListBox1
            // 
            this.kryptonThemeListBox1.Location = new System.Drawing.Point(13, 13);
            this.kryptonThemeListBox1.Name = "kryptonThemeListBox1";
            this.kryptonThemeListBox1.Size = new System.Drawing.Size(775, 416);
            this.kryptonThemeListBox1.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            kryptonFormCaptionItem1.Control = this.kryptonTextBox1;
            kryptonFormCaptionItem2.Control = this.kryptonButton1;
            kryptonFormCaptionItem3.Control = this.kryptonComboBox1;
            kryptonFormCaptionItem3.Edge = Krypton.Toolkit.FormCaptionTextBoxEdge.Left;
            kryptonFormCaptionItem4.Control = this.kryptonLabel1;
            kryptonFormCaptionItem4.Edge = Krypton.Toolkit.FormCaptionTextBoxEdge.Center;
            this.CaptionItems.AddRange(new Krypton.Toolkit.KryptonFormCaptionItem[] {
            kryptonFormCaptionItem1,
            kryptonFormCaptionItem2,
            kryptonFormCaptionItem3,
            kryptonFormCaptionItem4});
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.kryptonThemeListBox1);
            this.Controls.Add(this.kryptonTextBox1);
            this.Controls.Add(this.kryptonButton1);
            this.Controls.Add(this.kryptonComboBox1);
            this.Controls.Add(this.kryptonLabel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Krypton Caption Form";
            ((System.ComponentModel.ISupportInitialize)(this.kryptonComboBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private KryptonTextBox kryptonTextBox1;
        private KryptonButton kryptonButton1;
        private KryptonComboBox kryptonComboBox1;
        private KryptonLabel kryptonLabel1;
        private KryptonThemeListBox kryptonThemeListBox1;
    }
}