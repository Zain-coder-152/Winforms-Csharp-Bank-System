using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace database_project
{
    public partial class account : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public account()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;  // or AutoScaleMode.Font
            label1.AutoSize = true;
            label1.MaximumSize = new Size(1500, 0); // optional, set width limit, height grows automatically
            this.ClientSize = new Size(600, 550); // ensures usable area is correct
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // prevent resizing
            this.MaximizeBox = false;

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void savebutton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idtextbox.Text) ||
                    string.IsNullOrWhiteSpace(balancetextbox.Text))
                {
                    MessageBox.Show("All fields are required!","FAILURE", MessageBoxButtons.OK,MessageBoxIcon.Information);
                    return;
                }

                if (!idtextbox.Text.All(char.IsDigit) || !Regex.IsMatch(idtextbox.Text, @"^\d+$"))
                {
                    MessageBox.Show("Customer ID must contain only digits!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!balancetextbox.Text.All(char.IsDigit) || !Regex.IsMatch(balancetextbox.Text, @"^\d+$"))
                {
                    MessageBox.Show("Balance must contain digits only!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!decimal.TryParse(balancetextbox.Text, out decimal balance) || balance <= 0 || !Regex.IsMatch(balancetextbox.Text, @"^\d+$"))
                {
                    MessageBox.Show("Balance must be a positive number!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                string selectedAccType = "";
                if (savingradioButton.Checked) selectedAccType = "Saving";
                else if (currentradioButton.Checked) selectedAccType= "Current";
                else
                {
                    MessageBox.Show("Please select account type!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Check if customer exists
                    string check = "SELECT COUNT(*) FROM Customer WHERE Customer_ID = @cid";
                    SqlCommand checkCmd = new SqlCommand(check, con);
                    checkCmd.Parameters.AddWithValue("@cid", idtextbox.Text);

                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists == 0)
                    {
                        MessageBox.Show("Customer does not exist!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Get account type
                    string accType = "";
                    if (savingradioButton.Checked)
                        accType = "Saving";
                    else if (currentradioButton.Checked)
                        accType = "Current";
                    else
                    {
                        MessageBox.Show("Please select account type.", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Insert new account
                    string query = "INSERT INTO Account (Customer_ID, Type, Balance) " +
                                   "VALUES (@cid, @type, @balance)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@cid", idtextbox.Text);
                    cmd.Parameters.AddWithValue("@type", accType);
                    cmd.Parameters.AddWithValue("@balance", balancetextbox.Text);

                    cmd.ExecuteNonQuery();
                    


                    MessageBox.Show("Account Created Successfully!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
