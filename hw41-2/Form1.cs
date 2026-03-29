using Microsoft.EntityFrameworkCore;
using System.Data;

namespace hw41_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeBusinessLogic();
        }

        private void InitializeBusinessLogic()
        {
            cbStrategy.Items.AddRange(["TPH", "TPT", "TPC"]);
            cbStrategy.SelectedIndex = 0;

            cbPaymentType.Items.AddRange(["Card", "Cash", "Crypto"]);
            cbPaymentType.SelectedIndex = 0;

            using (var db1 = new AppDbContextTPH()) db1.Database.EnsureCreated();
            using (var db2 = new AppDbContextTPT()) db2.Database.EnsureCreated();
            using (var db3 = new AppDbContextTPC()) db3.Database.EnsureCreated();
        }

        private void cbPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblExtra.Text = cbPaymentType.SelectedItem?.ToString() switch
            {
                "Card" => "номер картки:",
                "Cash" => "валюта:",
                "Crypto" => "адреса гаманця:",
                _ => "додатково:"
            };
        }

        private DbContext GetContext() => cbStrategy.SelectedItem?.ToString() switch
        {
            "TPH" => new AppDbContextTPH(),
            "TPT" => new AppDbContextTPT(),
            "TPC" => new AppDbContextTPC(),
            _ => new AppDbContextTPH()
        };

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount)) return;

            using var db = GetContext();
            Payment payment = cbPaymentType.SelectedItem?.ToString() switch
            {
                "Card" => new CardPayment { CardNumber = txtExtra.Text },
                "Cash" => new CashPayment { Currency = txtExtra.Text },
                "Crypto" => new CryptoPayment { WalletAddress = txtExtra.Text },
                _ => null
            };

            if (payment != null)
            {
                payment.Amount = amount;
                payment.Date = DateTime.Now;
                db.Add(payment);
                await db.SaveChangesAsync();
                txtAmount.Clear();
                txtExtra.Clear();
                MessageBox.Show("вроді збереглось але не факт");
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            using var db = GetContext();
            var list = db.Set<Payment>().ToList();
            dgvPayments.DataSource = list.Select(p => new
            {
                p.Id,
                p.Amount,
                p.Date,
                Type = p.GetType().Name,
                Info = p switch
                {
                    CardPayment cp => cp.CardNumber,
                    CashPayment cash => cash.Currency,
                    CryptoPayment crypto => crypto.WalletAddress,
                    _ => ""
                }
            }).ToList();
        }
    }
}
