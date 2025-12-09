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

namespace database_project
{
    public partial class Dashboard : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        public Dashboard()
        {
            InitializeComponent();
            LoadDashboard();
            this.AutoScaleMode = AutoScaleMode.Dpi;  // or AutoScaleMode.Font
            label1.AutoSize = true;
            label1.MaximumSize = new Size(1500, 0); // optional, set width limit, height grows automatically
            this.ClientSize = new Size(650, 500); // ensures usable area is correct
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // prevent resizing
            this.MaximizeBox = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }
        private void LoadDashboard()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Total Customers
                    SqlCommand cmdCustomers = new SqlCommand(
                        "SELECT COUNT(*) FROM Customer", con);
                    int totalCustomers = (int)cmdCustomers.ExecuteScalar();
                    lblTotalCustomers.Text = totalCustomers.ToString();

                    // Total Accounts
                    SqlCommand cmdAccounts = new SqlCommand(
                        "SELECT COUNT(*) FROM Account", con);
                    int totalAccounts = (int)cmdAccounts.ExecuteScalar();
                    lblTotalAccounts.Text = totalAccounts.ToString();

                    // Total Balance in Bank
                    SqlCommand cmdBalance = new SqlCommand(
                        "SELECT ISNULL(SUM(Balance),0) FROM Account", con);
                    decimal totalBalance = (decimal)cmdBalance.ExecuteScalar();
                    lblTotalBalance.Text = totalBalance + " PKR";

                    // Total Transactions Today
                    SqlCommand cmdTransactions = new SqlCommand(
                        "SELECT COUNT(*) FROM Transactions WHERE CAST(DateTime AS DATE) = CAST(GETDATE() AS DATE)", con);
                    int totalTransactions = (int)cmdTransactions.ExecuteScalar();
                    lblTotalTransactions.Text = totalTransactions.ToString();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message,"FAILURE",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
            this.Close();
        }
    }
}

