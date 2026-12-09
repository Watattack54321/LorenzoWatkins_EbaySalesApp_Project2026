using System;
using System.IO;
using System.Windows.Forms;

namespace LorenzoWatkins_EbaySalesApp_Project
{
    public partial class Form2 : Form
    {
        private LorenzoWatkins_EbaySalesApp_ProjectForm1 firstForm;

        public Form2(LorenzoWatkins_EbaySalesApp_ProjectForm1 firstForm)
        {
            InitializeComponent();
            this.firstForm = firstForm;
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            txtElectronicsFee.Text = firstForm.ElectronicsFee.ToString();
            txtClothingFee.Text = firstForm.ClothingFee.ToString();
            txtCollectiblesFee.Text = firstForm.CollectiblesFee.ToString();
            lblError.Text = string.Empty;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            decimal electronicsFee;
            decimal clothingFee;
            decimal collectiblesFee;

            bool electronicsFeeIsValid = decimal.TryParse(txtElectronicsFee.Text, out electronicsFee) && electronicsFee >= 0m;
            bool clothingFeeIsValid = decimal.TryParse(txtClothingFee.Text, out clothingFee) && clothingFee >= 0m;
            bool collectiblesFeeIsValid = decimal.TryParse(txtCollectiblesFee.Text, out collectiblesFee) && collectiblesFee >= 0m;

            if (!electronicsFeeIsValid || !clothingFeeIsValid || !collectiblesFeeIsValid)
            {
                lblError.Text = "Enter zero or greater for each fee.";
                return;
            }

            try
            {
                StreamWriter outputFile = File.CreateText(firstForm.ConfigurationFileName);
                try
                {
                    outputFile.WriteLine(electronicsFee);
                    outputFile.WriteLine(clothingFee);
                    outputFile.WriteLine(collectiblesFee);
                }
                finally
                {
                    outputFile.Close();
                }

                firstForm.ElectronicsFee = electronicsFee;
                firstForm.ClothingFee = clothingFee;
                firstForm.CollectiblesFee = collectiblesFee;
                lblError.Text = string.Empty;
                Hide();
            }
            catch (UnauthorizedAccessException)
            {
                lblError.Text = "You do not have permission to update the settings file.";
            }
            catch (FileNotFoundException)
            {
                lblError.Text = "The settings file could not be found.";
            }
        }
    }
}
