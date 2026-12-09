using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LorenzoWatkins_EbaySalesApp_Project
{
    public partial class LorenzoWatkins_EbaySalesApp_ProjectForm1 : Form
    {
        private string fileName = "EbaySalesTransactions.txt";
        private string configurationFileName = Path.Combine(AppContext.BaseDirectory, "EbaySalesFees.txt");
        private string selectedCategory = EbaySales.ELECTRONICS;
        private decimal electronicsFee = EbaySales.DEFAULT_ELECTRONICS_FEE;
        private decimal clothingFee = EbaySales.DEFAULT_CLOTHING_FEE;
        private decimal collectiblesFee = EbaySales.DEFAULT_COLLECTIBLES_FEE;
        private Form2 sf;
        private const int LOG_ARRAY_SIZE = 1000;

        internal string ConfigurationFileName
        {
            get { return configurationFileName; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal decimal ElectronicsFee
        {
            get { return electronicsFee; }
            set { electronicsFee = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal decimal ClothingFee
        {
            get { return clothingFee; }
            set { clothingFee = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal decimal CollectiblesFee
        {
            get { return collectiblesFee; }
            set { collectiblesFee = value; }
        }

        public LorenzoWatkins_EbaySalesApp_ProjectForm1()
        {
            InitializeComponent();
            sf = new Form2(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ReadConfigurationFile();
            rdoElectronics.Checked = true;
        }

        private void ReadConfigurationFile()
        {
            bool configurationRead = false;
            do
            {
                try
                {
                    StreamReader inputFile;
                    inputFile = File.OpenText(configurationFileName);
                    try
                    {
                        int lineNumber = 0;
                        do
                        {
                            string configurationLine = inputFile.ReadLine() ?? string.Empty;
                            decimal fee;
                            if (!decimal.TryParse(configurationLine, out fee))
                            {
                                throw new FormatException("The fee configuration file contains an invalid value.");
                            }

                            switch (lineNumber)
                            {
                                case 0:
                                    electronicsFee = fee;
                                    break;
                                case 1:
                                    clothingFee = fee;
                                    break;
                                case 2:
                                    collectiblesFee = fee;
                                    break;
                            }

                            lineNumber++;
                        }
                        while (lineNumber < 3);

                        if (!string.IsNullOrEmpty(inputFile.ReadLine()))
                        {
                            throw new FormatException("The fee configuration file contains too many values.");
                        }

                        configurationRead = true;
                    }
                    finally
                    {
                        inputFile.Close();
                    }
                }
                catch (Exception)
                {
                    openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    openFileDialog1.Title = "Open eBay Fee Configuration File";
                    openFileDialog1.InitialDirectory = AppContext.BaseDirectory;
                    openFileDialog1.FileName = Path.GetFileName(configurationFileName);

                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        configurationFileName = openFileDialog1.FileName;
                        configurationRead = false;
                    }
                    else
                    {
                        MessageBox.Show("The default fee values will be used.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        configurationRead = true;
                    }
                }
            }
            while (!configurationRead);
        }

        private void rdoElectronics_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoElectronics.Checked)
            {
                selectedCategory = EbaySales.ELECTRONICS;
            }
        }

        private void rdoClothing_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoClothing.Checked)
            {
                selectedCategory = EbaySales.CLOTHING;
            }
        }

        private void rdoCollectibles_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoCollectibles.Checked)
            {
                selectedCategory = EbaySales.COLLECTIBLES;
            }
        }

        private void textBox_GotFocus(object sender, EventArgs e)
        {
            ((TextBox)sender).BackColor = Color.LightYellow;
        }

        private void textBox_LostFocus(object sender, EventArgs e)
        {
            ((TextBox)sender).BackColor = SystemColors.Window;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            decimal saleAmount;
            bool saleAmountIsValid = decimal.TryParse(txtPrice.Text, out saleAmount) && saleAmount > 0m;
            bool customerNameIsValid = !string.IsNullOrWhiteSpace(txtProduct.Text);


            // you should not clear the list box except on a clear
            if (saleAmountIsValid && customerNameIsValid)
            {
                txtPrice.BackColor = SystemColors.Window;

                EbaySales sale = new EbaySales(txtProduct.Text, selectedCategory, saleAmount);

                sale.SetFeeRates(electronicsFee, clothingFee, collectiblesFee);
                sale.SetFeeRate();
                sale.Calculate();
                WriteTransaction(sale);
            }
            else
            {
                if (!customerNameIsValid)
                {
                    lstOut.Items.Add("Error: Enter a customer name.");
                }

                if (!saleAmountIsValid)
                {
                    lstOut.Items.Add("Error: Enter a sale price greater than zero.");
                }
            }
        }

        private void WriteTransaction(EbaySales sale)
        {
            StreamWriter outputFile;
            try
            {
                outputFile = File.AppendText(fileName);
                try
                {
                    string dateLine = "Date and Time: " + DateTime.Now.ToString();
                    string transactionHeader = "----- New Transaction -----";
                    char delimiter = '\n';
                    string[] outputLines = sale.ToString().Split(delimiter);

                    outputFile.WriteLine(dateLine);
                    outputFile.WriteLine(transactionHeader);
                    lstOut.Items.Add(dateLine);
                    lstOut.Items.Add(transactionHeader);

                    for (int i = 0; i < outputLines.Length; i++)
                    {
                        string outputLine = outputLines[i].Trim();
                        outputFile.WriteLine(outputLine);
                        lstOut.Items.Add(outputLine);
                    }

                    outputFile.WriteLine();
                    lstOut.Items.Add(string.Empty);
                }
                finally
                {
                    outputFile.Close();
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("The transaction file could not be found.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("You do not have permission to write the transaction file.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string[] ReadLogFile(out int lineCount)
        {
            string[] logLines = new string[LOG_ARRAY_SIZE];
            lineCount = 0;
            StreamReader logFile;

            try
            {
                logFile = File.OpenText(fileName);
                try
                {
                    int nextCharacter = logFile.Peek();
                    while (nextCharacter != -1 && lineCount < LOG_ARRAY_SIZE)
                    {
                        string logLine = logFile.ReadLine() ?? string.Empty;
                        logLines[lineCount] = logLine.Trim();
                        lineCount++;
                        nextCharacter = logFile.Peek();
                    }
                }
                finally
                {
                    logFile.Close();
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("The transaction file could not be found.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("You do not have permission to read the transaction file.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return logLines;
        }

        private void DisplaySelectedTransactions()
        {
            int lineCount;
            string[] logLines = ReadLogFile(out lineCount);
            string categoryText = "Category: " + selectedCategory;
            bool transactionFound = false;

            for (int i = 0; i < lineCount; i++)
            {
                if (logLines[i].Contains(categoryText))
                {
                    int startLine = i - 3;
                    int endLine = i + 5;

                    if (startLine < 0)
                    {
                        startLine = 0;
                    }

                    if (endLine >= lineCount)
                    {
                        endLine = lineCount - 1;
                    }

                    for (int transactionLine = startLine; transactionLine <= endLine; transactionLine++)
                    {
                        lstOut.Items.Add(logLines[transactionLine]);
                    }

                    transactionFound = true;
                    i = endLine;
                }
            }

            if (!transactionFound)
            {
                lstOut.Items.Add("No transactions found for " + selectedCategory + ".");
            }
        }

        private void mnuShowSelectedTransactions_Click(object sender, EventArgs e)
        {
            DisplaySelectedTransactions();
        }

        private void mnuSetSettings_Click(object sender, EventArgs e)
        {
            sf.ShowDialog(this);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtProduct.Text = string.Empty;
            txtPrice.Text = string.Empty;
            lstOut.Items.Clear();
            rdoElectronics.Checked = true;
            txtProduct.Focus();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}