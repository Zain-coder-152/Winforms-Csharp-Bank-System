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
    public partial class audit : Form
    {
        public audit()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;  // or AutoScaleMode.Font
            label1.AutoSize = true;
            label1.MaximumSize = new Size(1500, 0); // optional, set width limit, height grows automatically
            this.ClientSize = new Size(600, 500); // ensures usable area is correct
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // prevent resizing
            this.MaximizeBox = false;
        }

        private void audit_Load(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
        SELECT 
            c.Customer_ID,
            c.Name AS CustomerName,
            a.AccountNo,
            a.Balance,
            ISNULL(
                CASE 
                    WHEN t.TransactionType = 'Transfer' THEN t.Amount 
                    ELSE 0 
                END, 0
            ) AS AmountTransferred,
             ISNULL(t.DateTime, GETDATE()) AS DateTime
        FROM Account a
        INNER JOIN Customer c ON a.Customer_ID = c.Customer_ID
        LEFT JOIN Transactions t ON a.AccountNo = t.AccountNo
        ORDER BY t.DateTime DESC";

                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dataGridView1.DataSource = dt;
            }

        }

        private void loadbutton_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
            this.Close();
        }
    }
}
