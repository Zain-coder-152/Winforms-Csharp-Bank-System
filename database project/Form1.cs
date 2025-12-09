using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace database_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;  // or AutoScaleMode.Font
            label1.AutoSize = true;
            label1.MaximumSize = new Size(1500, 0); // optional, set width limit, height grows automatically
            this.ClientSize = new Size(600, 550); // ensures usable area is correct
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // prevent resizing
            this.MaximizeBox = false;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void customer_Click(object sender, EventArgs e)
        {
            customer f = new customer();
            f.ShowDialog(); 
        }

        private void account_Click(object sender, EventArgs e)
        {
            account f = new account();
            f.ShowDialog();
        }

        private void transaction_Click(object sender, EventArgs e)
        {
            transactions f = new transactions();
            f.ShowDialog();
        }

        private void audit_Click(object sender, EventArgs e)
        {
            audit f = new audit();
            f.ShowDialog();
        }

        private void dashboard_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.ShowDialog();
        }
    }

    
}
