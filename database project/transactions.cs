using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.RegularExpressions;

namespace database_project
{
    public partial class transactions : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public transactions()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi; 
            label1.AutoSize = true;
            label1.MaximumSize = new Size(1500, 0);
            this.ClientSize = new Size(900, 600); // ensures usable area is correct
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // prevent resizing
            this.MaximizeBox = false;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void depositbutton_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(depositacctextBox.Text) || string.IsNullOrWhiteSpace(deposittextbox.Text))
            {
                MessageBox.Show("All fields are required!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (depositacctextBox.Text.Length != 4 || !Regex.IsMatch(depositacctextBox.Text, @"^\d+$"))
            {
                MessageBox.Show("Account number must be 4 digits!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!depositacctextBox.Text.All(char.IsDigit) || !Regex.IsMatch(depositacctextBox.Text, @"^\d+$"))
            {
                MessageBox.Show("Account must contain only digits!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!decimal.TryParse(deposittextbox.Text, out decimal amount) || amount <= 0 || !Regex.IsMatch(deposittextbox.Text, @"^\d+$"))
            {
                MessageBox.Show("Amount must be a positive number!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {

                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    string query = "UPDATE Account SET Balance = Balance + @amount WHERE AccountNo = @acc";
                    SqlCommand cmd = new SqlCommand(query, con, tr);

                    cmd.Parameters.AddWithValue("@amount", deposittextbox.Text);
                    cmd.Parameters.AddWithValue("@acc", depositacctextBox.Text);
                    cmd.ExecuteNonQuery();

                    tr.Commit(); // TRANSACTION COMMITTED
                    AuditHelper.LogAction("Admin", "COMMIT", "Deposit successful");
                    MessageBox.Show("Deposit Successful!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    tr.Rollback(); //ERROR so ROLLBACK
                    AuditHelper.LogAction("Admin", "ROLLBACK", "Deposit failed: " + ex.Message);
                    MessageBox.Show("Deposit Failed!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void withdrawbutton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(withdrawacctextbox.Text) || string.IsNullOrWhiteSpace(withdrawtextBox.Text))
            {
                MessageBox.Show("All fields are required!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (withdrawacctextbox.Text.Length != 4 || !Regex.IsMatch(withdrawacctextbox.Text, @"^\d+$"))
            {
                MessageBox.Show("Account number must be 4 digits!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!withdrawacctextbox.Text.All(char.IsDigit) || !Regex.IsMatch(withdrawacctextbox.Text, @"^\d+$"))
            {
                MessageBox.Show("Account must contain only digits!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!decimal.TryParse(withdrawtextBox.Text, out decimal amount) || amount <= 0 || !Regex.IsMatch(withdrawtextBox.Text, @"^\d+$"))
            {
                MessageBox.Show("Amount must be a positive number!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    
                    SqlCommand check = new SqlCommand(
                        "SELECT Balance FROM Account WHERE AccountNo = @acc",
                        con, tr);
                    check.Parameters.AddWithValue("@acc", withdrawacctextbox.Text);

                    decimal bal = Convert.ToDecimal(check.ExecuteScalar());
                    decimal withdrawAmount = Convert.ToDecimal(withdrawtextBox.Text);

                    if (withdrawAmount > bal)
                    {
                        tr.Rollback();  //Not enough balance so rollback
                        AuditHelper.LogAction("Admin", "ROLLBACK", "Insufficient balance");
                        MessageBox.Show("Not enough balance!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Account SET Balance = Balance - @amount WHERE AccountNo = @acc",
                        con, tr);

                    cmd.Parameters.AddWithValue("@amount", withdrawAmount);
                    cmd.Parameters.AddWithValue("@acc", withdrawacctextbox.Text);
                    cmd.ExecuteNonQuery();

                    tr.Commit(); // Successful so commit
                    AuditHelper.LogAction("Admin", "COMMIT", "Withdraw successful");
                    MessageBox.Show("Withdraw Successful!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    AuditHelper.LogAction("Admin", "ROLLBACK", "Withdraw failed: " + ex.Message);
                }
            }
        }

        private void transactionbutton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(fromacctextbox.Text) ||
                string.IsNullOrWhiteSpace(toacctextbox.Text) ||
                string.IsNullOrWhiteSpace(fromamounttextbox.Text))
            {
                MessageBox.Show("All fields are required!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (fromacctextbox.Text.Length != 4 || toacctextbox.Text.Length != 4 ||
                !Regex.IsMatch(fromacctextbox.Text, @"^\d+$") || !Regex.IsMatch(toacctextbox.Text, @"^\d+$"))
            {
                MessageBox.Show("Both account numbers must be 4 digits!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal withdrawAmount = 0;
            if (!decimal.TryParse(fromamounttextbox.Text, out withdrawAmount) || withdrawAmount <= 0 ||
                !Regex.IsMatch(fromamounttextbox.Text, @"^\d+$"))
            {
                MessageBox.Show("Amount must be a positive number!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    decimal amount = Convert.ToDecimal(fromamounttextbox.Text);

                    // 0 — Check sender's balance
                    SqlCommand checkBalance = new SqlCommand(
                        "SELECT Balance FROM Account WHERE AccountNo = @from",
                        con, tr);
                    checkBalance.Parameters.AddWithValue("@from", fromacctextbox.Text);
                    object result = checkBalance.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Sender account does not exist!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        tr.Rollback();
                        return;
                    }

                    decimal senderBalance = Convert.ToDecimal(result);

                    if (amount > senderBalance)
                    {
                        MessageBox.Show($"Insufficient balance!\nCurrent Balance: {senderBalance}",
                                        "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        tr.Rollback();
                        return;
                    }

                    // 1 — Debit sender
                    SqlCommand debit = new SqlCommand(
                        "UPDATE Account SET Balance = Balance - @amount WHERE AccountNo = @from",
                        con, tr);
                    debit.Parameters.AddWithValue("@amount", amount);
                    debit.Parameters.AddWithValue("@from", fromacctextbox.Text);
                    debit.ExecuteNonQuery();

                    // 2 — Credit receiver
                    SqlCommand credit = new SqlCommand(
                        "UPDATE Account SET Balance = Balance + @amount WHERE AccountNo = @to",
                        con, tr);
                    credit.Parameters.AddWithValue("@amount", amount);
                    credit.Parameters.AddWithValue("@to", toacctextbox.Text);
                    credit.ExecuteNonQuery();

                    tr.Commit();

                    // Log the successful transfer
                    AuditHelper.LogAction(
                        "Admin",
                        "Transfer",
                        $"Transferred {amount} from Account {fromacctextbox.Text} to Account {toacctextbox.Text}"
                    );

                    MessageBox.Show("Transfer Successful!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    AuditHelper.LogAction(
                        "Admin",
                        "Transfer-Failed",
                        $"Transfer failed from Account {fromacctextbox.Text} to Account {toacctextbox.Text}. Amount: {fromamounttextbox.Text}. Error: {ex.Message}"
                    );

                    MessageBox.Show("Transfer Failed!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    
                    SqlCommand cmdAcc = new SqlCommand(
                        "SELECT TOP 2 AccountNo FROM Account ORDER BY AccountNo",
                        con, tr);

                    SqlDataReader reader = cmdAcc.ExecuteReader();
                    List<string> accounts = new List<string>();

                    while (reader.Read())
                        accounts.Add(reader["AccountNo"].ToString());

                    reader.Close();

                    if (accounts.Count < 2)
                    {
                        MessageBox.Show("At least 2 accounts are required to demonstrate savepoint.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tr.Rollback();
                        return;
                    }

                    string firstAcc = accounts[0];
                    string secondAcc = accounts[1];

                   
                    SqlCommand cmd1 = new SqlCommand(
                        "INSERT INTO Transactions (AccountNo, TransactionType, Amount, DateTime) " +
                        "VALUES (@acc, @type, @amt, GETDATE())",
                        con, tr);

                    cmd1.Parameters.AddWithValue("@acc", firstAcc);
                    cmd1.Parameters.AddWithValue("@type", "Savepoint-Test-1");
                    cmd1.Parameters.AddWithValue("@amt", 100);
                    cmd1.ExecuteNonQuery();

                    //Create SAVEPOINT
                    tr.Save("A");

                    // Second insert will be rolled back
                    SqlCommand cmd2 = new SqlCommand(
                        "INSERT INTO Transactions (AccountNo, TransactionType, Amount, DateTime) " +
                        "VALUES (@acc, @type, @amt, GETDATE())",
                        con, tr);

                    cmd2.Parameters.AddWithValue("@acc", secondAcc);
                    cmd2.Parameters.AddWithValue("@type", "Savepoint-Test-2");
                    cmd2.Parameters.AddWithValue("@amt", 200);
                    cmd2.ExecuteNonQuery();

                    // Rollback only the second insert
                    tr.Rollback("A");

                    //Commit the remaining transaction (first insert)
                    tr.Commit();

                
                    AuditHelper.LogAction("Admin", "SAVEPOINT", $"Savepoint demo executed: First insert saved ({firstAcc}), second rolled back ({secondAcc})");

                    MessageBox.Show("SAVEPOINT Demonstration Complete!\nRecord 1 saved, record 2 rolled back.",
                                    "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    AuditHelper.LogAction("Admin", "ROLLBACK", "Savepoint demo failed: " + ex.Message);
                    MessageBox.Show("Error in Savepoint demonstration!\n" + ex.Message, "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
