namespace database_project
{
    partial class account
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.savingradioButton = new System.Windows.Forms.RadioButton();
            this.currentradioButton = new System.Windows.Forms.RadioButton();
            this.balancetextbox = new System.Windows.Forms.TextBox();
            this.accountnotextbox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.savebutton = new System.Windows.Forms.Button();
            this.idtextbox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Stencil", 26.1F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(185, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1083, 103);
            this.label1.TabIndex = 0;
            this.label1.Text = "ENTER ACCOUNT DETAILS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Stencil", 18F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(191, 865);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(305, 71);
            this.label2.TabIndex = 1;
            this.label2.Text = "BALANCE:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Stencil", 18F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(193, 600);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(194, 71);
            this.label3.TabIndex = 2;
            this.label3.Text = "TYPE:";
            // 
            // savingradioButton
            // 
            this.savingradioButton.AutoSize = true;
            this.savingradioButton.Font = new System.Drawing.Font("Stencil", 14.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savingradioButton.ForeColor = System.Drawing.Color.White;
            this.savingradioButton.Location = new System.Drawing.Point(557, 621);
            this.savingradioButton.Name = "savingradioButton";
            this.savingradioButton.Size = new System.Drawing.Size(441, 60);
            this.savingradioButton.TabIndex = 3;
            this.savingradioButton.TabStop = true;
            this.savingradioButton.Text = "SAVING ACCOUNT";
            this.savingradioButton.UseVisualStyleBackColor = true;
            this.savingradioButton.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // currentradioButton
            // 
            this.currentradioButton.AutoSize = true;
            this.currentradioButton.Font = new System.Drawing.Font("Stencil", 14.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentradioButton.ForeColor = System.Drawing.Color.White;
            this.currentradioButton.Location = new System.Drawing.Point(557, 726);
            this.currentradioButton.Name = "currentradioButton";
            this.currentradioButton.Size = new System.Drawing.Size(491, 60);
            this.currentradioButton.TabIndex = 4;
            this.currentradioButton.TabStop = true;
            this.currentradioButton.Text = "CURRENT ACCOUNT";
            this.currentradioButton.UseVisualStyleBackColor = true;
            // 
            // balancetextbox
            // 
            this.balancetextbox.Location = new System.Drawing.Point(664, 897);
            this.balancetextbox.Name = "balancetextbox";
            this.balancetextbox.Size = new System.Drawing.Size(610, 38);
            this.balancetextbox.TabIndex = 5;
            // 
            // accountnotextbox
            // 
            this.accountnotextbox.Location = new System.Drawing.Point(669, 498);
            this.accountnotextbox.Name = "accountnotextbox";
            this.accountnotextbox.Size = new System.Drawing.Size(610, 38);
            this.accountnotextbox.TabIndex = 7;
            this.accountnotextbox.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Stencil", 18F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(193, 477);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(404, 71);
            this.label4.TabIndex = 6;
            this.label4.Text = "ACCOUNT NO:";
            // 
            // savebutton
            // 
            this.savebutton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.savebutton.Font = new System.Drawing.Font("Stencil Std", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebutton.ForeColor = System.Drawing.Color.White;
            this.savebutton.Location = new System.Drawing.Point(260, 1005);
            this.savebutton.Name = "savebutton";
            this.savebutton.Size = new System.Drawing.Size(457, 117);
            this.savebutton.TabIndex = 8;
            this.savebutton.Text = "SAVE";
            this.savebutton.UseVisualStyleBackColor = false;
            this.savebutton.Click += new System.EventHandler(this.savebutton_Click);
            // 
            // idtextbox
            // 
            this.idtextbox.Location = new System.Drawing.Point(664, 385);
            this.idtextbox.Name = "idtextbox";
            this.idtextbox.Size = new System.Drawing.Size(610, 38);
            this.idtextbox.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Stencil", 18F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Location = new System.Drawing.Point(193, 373);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(435, 71);
            this.label5.TabIndex = 11;
            this.label5.Text = "CUSTOMER ID:";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(527, 456);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(8, 8);
            this.flowLayoutPanel1.TabIndex = 10;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBack.Font = new System.Drawing.Font("Stencil Std", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(741, 1005);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(457, 117);
            this.btnBack.TabIndex = 12;
            this.btnBack.Text = "BACK";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1553, 1759);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.idtextbox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.savebutton);
            this.Controls.Add(this.accountnotextbox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.balancetextbox);
            this.Controls.Add(this.currentradioButton);
            this.Controls.Add(this.savingradioButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.Chocolate;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "account";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton savingradioButton;
        private System.Windows.Forms.RadioButton currentradioButton;
        private System.Windows.Forms.TextBox balancetextbox;
        private System.Windows.Forms.TextBox accountnotextbox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button savebutton;
        private System.Windows.Forms.TextBox idtextbox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnBack;
    }
}