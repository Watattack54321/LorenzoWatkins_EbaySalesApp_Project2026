namespace LorenzoWatkins_EbaySalesApp_Project
{
    partial class LorenzoWatkins_EbaySalesApp_ProjectForm1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtProduct = new TextBox();
            txtPrice = new TextBox();
            btnCalc = new Button();
            lstOut = new ListBox();
            btnClear = new Button();
            btnQuit = new Button();
            lblProduct = new Label();
            lblPrice = new Label();
            grpCategory = new GroupBox();
            rdoCollectibles = new RadioButton();
            rdoClothing = new RadioButton();
            rdoElectronics = new RadioButton();
            openFileDialog1 = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            mnuTransactions = new ToolStripMenuItem();
            mnuShowSelectedTransactions = new ToolStripMenuItem();
            mnuSetSettings = new ToolStripMenuItem();
            components.Add(openFileDialog1);
            grpCategory.SuspendLayout();
            SuspendLayout();
            // 
            // txtProduct
            // 
            txtProduct.Location = new Point(20, 45);
            txtProduct.Name = "txtProduct";
            txtProduct.PlaceholderText = "Enter customer name (Alt+C)";
            txtProduct.Size = new Size(300, 23);
            txtProduct.TabIndex = 1;
            txtProduct.GotFocus += textBox_GotFocus;
            txtProduct.LostFocus += textBox_LostFocus;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(20, 92);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "Enter sale price";
            txtPrice.Size = new Size(150, 23);
            txtPrice.TabIndex = 3;
            txtPrice.GotFocus += textBox_GotFocus;
            txtPrice.LostFocus += textBox_LostFocus;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(20, 185);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(120, 30);
            btnCalc.TabIndex = 4;
            btnCalc.Text = "&Calculate Fees";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lstOut
            // 
            lstOut.FormattingEnabled = true;
            lstOut.Location = new Point(20, 240);
            lstOut.Name = "lstOut";
            lstOut.Size = new Size(540, 145);
            lstOut.TabIndex = 10;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(243, 185);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(77, 30);
            btnClear.TabIndex = 5;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnQuit
            // 
            btnQuit.Location = new Point(440, 185);
            btnQuit.Name = "btnQuit";
            btnQuit.Size = new Size(78, 30);
            btnQuit.TabIndex = 6;
            btnQuit.Text = "&Quit";
            btnQuit.UseVisualStyleBackColor = true;
            btnQuit.Click += btnQuit_Click;
            // 
            Controls.Add(lblProduct);
            Controls.Add(txtProduct);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(btnCalc);
            Controls.Add(btnClear);
            Controls.Add(btnQuit);
            Controls.Add(grpCategory);
            Controls.Add(lstOut);
            Controls.Add(menuStrip1);
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(20, 27);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(97, 15);
            lblProduct.TabIndex = 0;
            lblProduct.Text = "&Customer Name:";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 71);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(36, 15);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "&Price:";
            // 
            // grpCategory
            // 
            grpCategory.Controls.Add(rdoCollectibles);
            grpCategory.Controls.Add(rdoClothing);
            grpCategory.Controls.Add(rdoElectronics);
            grpCategory.Location = new Point(340, 35);
            grpCategory.Name = "grpCategory";
            grpCategory.Size = new Size(200, 125);
            grpCategory.TabIndex = 12;
            grpCategory.TabStop = false;
            grpCategory.Text = "Product Category";
            // 
            // rdoCollectibles
            // 
            rdoCollectibles.AutoSize = true;
            rdoCollectibles.Location = new Point(15, 85);
            rdoCollectibles.Name = "rdoCollectibles";
            rdoCollectibles.Size = new Size(86, 19);
            rdoCollectibles.TabIndex = 15;
            rdoCollectibles.Text = "Collectibles";
            rdoCollectibles.UseVisualStyleBackColor = true;
            rdoCollectibles.CheckedChanged += rdoCollectibles_CheckedChanged;
            // 
            // rdoClothing
            // 
            rdoClothing.AutoSize = true;
            rdoClothing.Location = new Point(15, 55);
            rdoClothing.Name = "rdoClothing";
            rdoClothing.Size = new Size(72, 19);
            rdoClothing.TabIndex = 14;
            rdoClothing.Text = "Clothing";
            rdoClothing.UseVisualStyleBackColor = true;
            rdoClothing.CheckedChanged += rdoClothing_CheckedChanged;
            // 
            // rdoElectronics
            // 
            rdoElectronics.AutoSize = true;
            rdoElectronics.Location = new Point(15, 25);
            rdoElectronics.Name = "rdoElectronics";
            rdoElectronics.Size = new Size(81, 19);
            rdoElectronics.TabIndex = 13;
            rdoElectronics.TabStop = true;
            rdoElectronics.Text = "Electronics";
            rdoElectronics.UseVisualStyleBackColor = true;
            rdoElectronics.CheckedChanged += rdoElectronics_CheckedChanged;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.Title = "Open eBay Fee Configuration File";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuTransactions, mnuSetSettings });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(600, 24);
            menuStrip1.TabIndex = 16;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuTransactions
            // 
            mnuTransactions.DropDownItems.AddRange(new ToolStripItem[] { mnuShowSelectedTransactions });
            mnuTransactions.Name = "mnuTransactions";
            mnuTransactions.Size = new Size(86, 20);
            mnuTransactions.Text = "Transactions";
            // 
            // mnuShowSelectedTransactions
            // 
            mnuShowSelectedTransactions.Name = "mnuShowSelectedTransactions";
            mnuShowSelectedTransactions.Size = new Size(220, 22);
            mnuShowSelectedTransactions.Text = "Show Selected Transactions";
            mnuShowSelectedTransactions.Click += mnuShowSelectedTransactions_Click;
            // 
            // mnuSetSettings
            // 
            mnuSetSettings.Name = "mnuSetSettings";
            mnuSetSettings.Size = new Size(79, 20);
            mnuSetSettings.Text = "Set Settings";
            mnuSetSettings.Click += mnuSetSettings_Click;
            // 
            // LorenzoWatkins_EbaySalesApp_ProjectForm1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 425);
            MainMenuStrip = menuStrip1;
            Name = "LorenzoWatkins_EbaySalesApp_ProjectForm1";
            Text = "EbaySalesApp";
            AcceptButton = btnCalc;
            CancelButton = btnQuit;
            Load += Form1_Load;
            grpCategory.ResumeLayout(false);
            grpCategory.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtProduct;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.ListBox lstOut;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.GroupBox grpCategory;
        private System.Windows.Forms.RadioButton rdoElectronics;
        private System.Windows.Forms.RadioButton rdoClothing;
        private System.Windows.Forms.RadioButton rdoCollectibles;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuTransactions;
        private System.Windows.Forms.ToolStripMenuItem mnuShowSelectedTransactions;
        private System.Windows.Forms.ToolStripMenuItem mnuSetSettings;
    }
}