namespace LorenzoWatkins_EbaySalesApp_Project
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtElectronicsFee = new TextBox();
            txtClothingFee = new TextBox();
            txtCollectiblesFee = new TextBox();
            lblElectronicsFee = new Label();
            lblClothingFee = new Label();
            lblCollectiblesFee = new Label();
            lblError = new Label();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // txtElectronicsFee
            // 
            txtElectronicsFee.Location = new Point(175, 30);
            txtElectronicsFee.Name = "txtElectronicsFee";
            txtElectronicsFee.Size = new Size(120, 23);
            txtElectronicsFee.TabIndex = 1;
            // 
            // txtClothingFee
            // 
            txtClothingFee.Location = new Point(175, 75);
            txtClothingFee.Name = "txtClothingFee";
            txtClothingFee.Size = new Size(120, 23);
            txtClothingFee.TabIndex = 2;
            // 
            // txtCollectiblesFee
            // 
            txtCollectiblesFee.Location = new Point(175, 120);
            txtCollectiblesFee.Name = "txtCollectiblesFee";
            txtCollectiblesFee.Size = new Size(120, 23);
            txtCollectiblesFee.TabIndex = 3;
            // 
            // lblElectronicsFee
            // 
            lblElectronicsFee.AutoSize = true;
            lblElectronicsFee.Location = new Point(25, 34);
            lblElectronicsFee.Name = "lblElectronicsFee";
            lblElectronicsFee.Size = new Size(125, 15);
            lblElectronicsFee.Text = "Electronics fee rate:";
            // 
            // lblClothingFee
            // 
            lblClothingFee.AutoSize = true;
            lblClothingFee.Location = new Point(25, 79);
            lblClothingFee.Name = "lblClothingFee";
            lblClothingFee.Size = new Size(107, 15);
            lblClothingFee.Text = "Clothing fee rate:";
            // 
            // lblCollectiblesFee
            // 
            lblCollectiblesFee.AutoSize = true;
            lblCollectiblesFee.Location = new Point(25, 124);
            lblCollectiblesFee.Name = "lblCollectiblesFee";
            lblCollectiblesFee.Size = new Size(132, 15);
            lblCollectiblesFee.Text = "Collectibles fee rate:";
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(25, 165);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(175, 195);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 30);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "&Update Settings";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Form2
            // 
            AcceptButton = btnUpdate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 250);
            Controls.Add(txtElectronicsFee);
            Controls.Add(txtClothingFee);
            Controls.Add(txtCollectiblesFee);
            Controls.Add(lblElectronicsFee);
            Controls.Add(lblClothingFee);
            Controls.Add(lblCollectiblesFee);
            Controls.Add(lblError);
            Controls.Add(btnUpdate);
            Name = "Form2";
            Text = "Settings";
            Shown += Form2_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtElectronicsFee;
        private TextBox txtClothingFee;
        private TextBox txtCollectiblesFee;
        private Label lblElectronicsFee;
        private Label lblClothingFee;
        private Label lblCollectiblesFee;
        private Label lblError;
        private Button btnUpdate;
    }
}
