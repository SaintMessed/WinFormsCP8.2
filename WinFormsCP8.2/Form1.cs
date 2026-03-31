using System;
using System.Windows.Forms;

namespace TimerApp;

public partial class Form1 : Form
{
    private BankAccount account;
    private Logger logger;

    public Form1()
    {
        InitializeComponent();

        account = new BankAccount();
        logger = new Logger();

        logger.Subscribe(account);

        lblBalance.Text = $"Баланс: {account.Balance}";
    }

    private void btnDeposit_Click(object sender, EventArgs e)
    {
        account.Deposit(100);
        lblBalance.Text = $"Баланс: {account.Balance}";
    }

    private void btnWithdraw_Click(object sender, EventArgs e)
    {
        account.Withdraw(50);
        lblBalance.Text = $"Баланс: {account.Balance}";
    }
}