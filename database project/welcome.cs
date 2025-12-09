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
    public partial class welcome : Form
    {
        public welcome()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;  // or AutoScaleMode.Font
            label1.AutoSize = true;
            label1.MaximumSize = new Size(1500, 0); // optional, set width limit, height grows automatically
            this.ClientSize = new Size(625, 500); // ensures usable area is correct
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // prevent resizing
            this.MaximizeBox = false;
        }

        private void welcome_Load(object sender, EventArgs e)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
