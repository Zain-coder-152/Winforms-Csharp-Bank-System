namespace database_project
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.customer = new System.Windows.Forms.Button();
            this.account = new System.Windows.Forms.Button();
            this.transaction = new System.Windows.Forms.Button();
            this.audit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dashboard = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // customer
            // 
            this.customer.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.customer.Font = new System.Drawing.Font("Stencil", 14.1F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customer.ForeColor = System.Drawing.Color.Transparent;
            this.customer.Location = new System.Drawing.Point(188, 496);
            this.customer.Name = "customer";
            this.customer.Size = new System.Drawing.Size(424, 127);
            this.customer.TabIndex = 1;
            this.customer.Text = "Add Customer";
            this.customer.UseVisualStyleBackColor = false;
            this.customer.Click += new System.EventHandler(this.customer_Click);
            // 
            // account
            // 
            this.account.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.account.Font = new System.Drawing.Font("Stencil", 14.1F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.account.ForeColor = System.Drawing.Color.Transparent;
            this.account.Location = new System.Drawing.Point(188, 666);
            this.account.Name = "account";
            this.account.Size = new System.Drawing.Size(424, 109);
            this.account.TabIndex = 2;
            this.account.Text = "Add Account";
            this.account.UseVisualStyleBackColor = false;
            this.account.Click += new System.EventHandler(this.account_Click);
            // 
            // transaction
            // 
            this.transaction.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.transaction.Font = new System.Drawing.Font("Stencil", 14.1F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.transaction.ForeColor = System.Drawing.Color.Transparent;
            this.transaction.Location = new System.Drawing.Point(987, 666);
            this.transaction.Name = "transaction";
            this.transaction.Size = new System.Drawing.Size(393, 109);
            this.transaction.TabIndex = 3;
            this.transaction.Text = "Transaction";
            this.transaction.UseVisualStyleBackColor = false;
            this.transaction.Click += new System.EventHandler(this.transaction_Click);
            // 
            // audit
            // 
            this.audit.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.audit.Font = new System.Drawing.Font("Stencil", 14.1F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.audit.ForeColor = System.Drawing.Color.Transparent;
            this.audit.Location = new System.Drawing.Point(625, 588);
            this.audit.Name = "audit";
            this.audit.Size = new System.Drawing.Size(353, 106);
            this.audit.TabIndex = 4;
            this.audit.Text = "Audit";
            this.audit.UseVisualStyleBackColor = false;
            this.audit.Click += new System.EventHandler(this.audit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Font = new System.Drawing.Font("Stencil Std", 20.1F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(610, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(377, 88);
            this.label1.TabIndex = 2;
            this.label1.Text = "WELCOME";
            // 
            // dashboard
            // 
            this.dashboard.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dashboard.Font = new System.Drawing.Font("Stencil", 14.1F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboard.ForeColor = System.Drawing.Color.Transparent;
            this.dashboard.Location = new System.Drawing.Point(987, 496);
            this.dashboard.Name = "dashboard";
            this.dashboard.Size = new System.Drawing.Size(393, 127);
            this.dashboard.TabIndex = 5;
            this.dashboard.Text = "DASHBOARD";
            this.dashboard.UseVisualStyleBackColor = false;
            this.dashboard.Click += new System.EventHandler(this.dashboard_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Font = new System.Drawing.Font("Stencil Std", 20.1F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(291, 295);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1040, 88);
            this.label2.TabIndex = 6;
            this.label2.Text = "PLEASE SELECT ANY OPTION";
            // 
            // panel1
            // 
            this.panel1.AutoSize = true;
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dashboard);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.audit);
            this.panel1.Controls.Add(this.transaction);
            this.panel1.Controls.Add(this.account);
            this.panel1.Controls.Add(this.customer);
            this.panel1.Location = new System.Drawing.Point(-1, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1711, 1317);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1710, 1124);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button customer;
        private System.Windows.Forms.Button account;
        private System.Windows.Forms.Button transaction;
        private System.Windows.Forms.Button audit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button dashboard;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
    }
}

