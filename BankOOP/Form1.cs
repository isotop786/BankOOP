namespace BankOOP
{
    public partial class Form1 : Form
    {
        List<BankAccount> BankAccounts = new List<BankAccount>();


        public Form1()
        {
            InitializeComponent();

            //BankAccount bank1 = new BankAccount("Maruf");
            //BankAccount bank2 = new BankAccount("john");
            //BankAccount bank3 = new BankAccount("gkoo");


            List<BankAccount> bankAccounts = new List<BankAccount>();
            //bankAccounts.Add(bank1);
            //bankAccounts.Add(bank2);
            //bankAccounts.Add(bank3);


            //BankAccountsGrid.DataSource = bankAccounts;

        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ownerTxt.Text))
            {

                if(interestNum.Value > 0)
                {
                    BankAccounts.Add(new SavingAccount(ownerTxt.Text, interestNum.Value));
                    MessageBox.Show("New saving account added!!");
                }
                else
                {
                    BankAccounts.Add(new BankAccount(ownerTxt.Text));
                    MessageBox.Show("New bank account added!!");

                }


                RefreshGrid();
                ownerTxt.Text = string.Empty;
                interestNum.Value = 0;

            }
            else
            {
                MessageBox.Show("!!Error!! Owner's name can not be empty");
            }

        }

        private void RefreshGrid()
        {
            BankAccountsGrid.DataSource = null;
            BankAccountsGrid.DataSource = BankAccounts;
        }

        private void DepositBtn_click(object sender, EventArgs e)
        {
            /// first check if the a valid row has been selected
            if (BankAccountsGrid.SelectedRows.Count == 1 && AmountNum.Value > 0)
            {
                BankAccount selectedBankAccount = BankAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;

                decimal depositAmmount = (decimal)AmountNum.Value + (AmountNum.Value * interestNum.Value) /100;

                string msg = selectedBankAccount.Deposit(depositAmmount);

                Refresh();

                MessageBox.Show(msg);
                AmountNum.Value = 0;
            }
        }

        private void WithdrawBtn_click(object sender, EventArgs e)
        {
            if (BankAccountsGrid.SelectedRows.Count == 1 && AmountNum.Value > 0)
            {

                BankAccount selectedBankAccount = BankAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;

                decimal depositAmmount = (decimal)AmountNum.Value;

                string msg = selectedBankAccount.withdraw(depositAmmount);

                Refresh();

                MessageBox.Show(msg);
                AmountNum.Value = 0;
            }
        }

       
    }
}
