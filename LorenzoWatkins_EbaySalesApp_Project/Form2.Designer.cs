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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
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
            lblElectronicsFee.Size = new Size(109, 15);
            lblElectronicsFee.TabIndex = 4;
            lblElectronicsFee.Text = "Electronics fee rate:";
            // 
            // lblClothingFee
            // 
            lblClothingFee.AutoSize = true;
            lblClothingFee.Location = new Point(25, 79);
            lblClothingFee.Name = "lblClothingFee";
            lblClothingFee.Size = new Size(98, 15);
            lblClothingFee.TabIndex = 5;
            lblClothingFee.Text = "Clothing fee rate:";
            // 
            // lblCollectiblesFee
            // 
            lblCollectiblesFee.AutoSize = true;
            lblCollectiblesFee.Location = new Point(25, 124);
            lblCollectiblesFee.Name = "lblCollectiblesFee";
            lblCollectiblesFee.Size = new Size(113, 15);
            lblCollectiblesFee.TabIndex = 6;
            lblCollectiblesFee.Text = "Collectibles fee rate:";
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(25, 165);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            lblError.TabIndex = 7;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(301, 38);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 8;
            label1.Text = "%";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(301, 79);
            label2.Name = "label2";
            label2.Size = new Size(17, 15);
            label2.TabIndex = 9;
            label2.Text = "%";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(301, 124);
            label3.Name = "label3";
            label3.Size = new Size(17, 15);
            label3.TabIndex = 10;
            label3.Text = "%";
            // 
            // Form2
            // 
            AcceptButton = btnUpdate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 250);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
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
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
