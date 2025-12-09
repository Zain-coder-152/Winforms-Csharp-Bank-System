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
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace database_project
{
    public partial class customer : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        public customer()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;  // or AutoScaleMode.Font
            label1.AutoSize = true;
            label1.MaximumSize = new Size(1500, 0); // optional, set width limit, height grows automatically
            this.ClientSize = new Size(550, 600); // ensures usable area is correct
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // prevent resizing
            this.MaximizeBox = false;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void savebutton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idtextbox.Text) ||
                   string.IsNullOrWhiteSpace(nametextbox.Text) ||
                   string.IsNullOrWhiteSpace(cnicbox.Text) ||
                   string.IsNullOrWhiteSpace(contacttextbox.Text))
                {
                    MessageBox.Show("All fields are required!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!idtextbox.Text.All(char.IsDigit) || !Regex.IsMatch(idtextbox.Text, @"^\d+$"))
                {
                    MessageBox.Show("Customer ID must contain digits only!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!Regex.IsMatch(nametextbox.Text, @"^[A-Za-z]+$"))
                {
                    MessageBox.Show("Customer Name must contain only alphabets!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }



                if (nametextbox.Text.Length > 10 )
                {
                    MessageBox.Show("Customer Name cannot exceed 10 characters!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                if (cnicbox.Text.Length != 13 || !Regex.IsMatch(cnicbox.Text, @"^\d+$"))
                {
                    MessageBox.Show("CNIC must be 13 digits!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                if (contacttextbox.Text.Length != 11 || !Regex.IsMatch(contacttextbox.Text, @"^\d+$"))
                {
                    MessageBox.Show("Contact number must be 11 digits!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                SqlConnection con = new SqlConnection(cs);

               

                string query = "INSERT INTO Customer ( Name, CNIC, Contact) " +
                               "VALUES (@name, @cnic, @contact)";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                cmd.Parameters.AddWithValue("@name", nametextbox.Text);
                cmd.Parameters.AddWithValue("@cnic", cnicbox.Text);
                cmd.Parameters.AddWithValue("@contact", contacttextbox.Text);

                cmd.ExecuteNonQuery();
                

                MessageBox.Show("Customer Added Successfully!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);

                con.Close();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label3_Click(object sender, EventArgs e)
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
