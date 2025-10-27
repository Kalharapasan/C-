namespace _03.Pass_Data_Between_Forms_using
{
    partial class Login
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
            this.fnameText = new System.Windows.Forms.TextBox();
            this.lnameText = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.emailText = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Trlabel = new System.Windows.Forms.Label();
            this.SNlabel = new System.Windows.Forms.Label();
            this.treportcheckBox = new System.Windows.Forms.CheckBox();
            this.reportscheckBox = new System.Windows.Forms.CheckBox();
            this.smscheckBox = new System.Windows.Forms.CheckBox();
            this.singupbutton = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Frist Name";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // fnameText
            // 
            this.fnameText.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fnameText.Location = new System.Drawing.Point(183, 24);
            this.fnameText.Name = "fnameText";
            this.fnameText.Size = new System.Drawing.Size(359, 31);
            this.fnameText.TabIndex = 1;
            this.fnameText.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lnameText
            // 
            this.lnameText.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnameText.Location = new System.Drawing.Point(183, 67);
            this.lnameText.Name = "lnameText";
            this.lnameText.Size = new System.Drawing.Size(359, 31);
            this.lnameText.TabIndex = 5;
            this.lnameText.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Last Name";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 25);
            this.label4.TabIndex = 2;
            this.label4.Text = "Email";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // emailText
            // 
            this.emailText.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailText.Location = new System.Drawing.Point(183, 109);
            this.emailText.Name = "emailText";
            this.emailText.Size = new System.Drawing.Size(359, 31);
            this.emailText.TabIndex = 3;
            this.emailText.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Trlabel);
            this.groupBox1.Controls.Add(this.SNlabel);
            this.groupBox1.Controls.Add(this.treportcheckBox);
            this.groupBox1.Controls.Add(this.reportscheckBox);
            this.groupBox1.Controls.Add(this.smscheckBox);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(35, 168);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(545, 191);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Services";
            // 
            // Trlabel
            // 
            this.Trlabel.AutoSize = true;
            this.Trlabel.Location = new System.Drawing.Point(243, 114);
            this.Trlabel.Name = "Trlabel";
            this.Trlabel.Size = new System.Drawing.Size(65, 24);
            this.Trlabel.TabIndex = 11;
            this.Trlabel.Text = "...........";
            // 
            // SNlabel
            // 
            this.SNlabel.AutoSize = true;
            this.SNlabel.Location = new System.Drawing.Point(243, 47);
            this.SNlabel.Name = "SNlabel";
            this.SNlabel.Size = new System.Drawing.Size(65, 24);
            this.SNlabel.TabIndex = 10;
            this.SNlabel.Text = "...........";
            // 
            // treportcheckBox
            // 
            this.treportcheckBox.AutoSize = true;
            this.treportcheckBox.Location = new System.Drawing.Point(26, 114);
            this.treportcheckBox.Name = "treportcheckBox";
            this.treportcheckBox.Size = new System.Drawing.Size(197, 28);
            this.treportcheckBox.TabIndex = 9;
            this.treportcheckBox.Text = "Transactions Report";
            this.treportcheckBox.UseVisualStyleBackColor = true;
            this.treportcheckBox.CheckedChanged += new System.EventHandler(this.treportcheckBox_CheckedChanged);
            // 
            // reportscheckBox
            // 
            this.reportscheckBox.AutoSize = true;
            this.reportscheckBox.Location = new System.Drawing.Point(26, 79);
            this.reportscheckBox.Name = "reportscheckBox";
            this.reportscheckBox.Size = new System.Drawing.Size(94, 28);
            this.reportscheckBox.TabIndex = 8;
            this.reportscheckBox.Text = "Reports";
            this.reportscheckBox.UseVisualStyleBackColor = true;
            this.reportscheckBox.CheckedChanged += new System.EventHandler(this.reportscheckBox_CheckedChanged);
            // 
            // smscheckBox
            // 
            this.smscheckBox.AutoSize = true;
            this.smscheckBox.Location = new System.Drawing.Point(26, 46);
            this.smscheckBox.Name = "smscheckBox";
            this.smscheckBox.Size = new System.Drawing.Size(174, 28);
            this.smscheckBox.TabIndex = 7;
            this.smscheckBox.Text = "SMS Notifications";
            this.smscheckBox.UseVisualStyleBackColor = true;
            this.smscheckBox.CheckedChanged += new System.EventHandler(this.smscheckBox_CheckedChanged);
            // 
            // singupbutton
            // 
            this.singupbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.singupbutton.Location = new System.Drawing.Point(353, 382);
            this.singupbutton.Name = "singupbutton";
            this.singupbutton.Size = new System.Drawing.Size(189, 42);
            this.singupbutton.TabIndex = 7;
            this.singupbutton.Text = "Sing up";
            this.singupbutton.UseVisualStyleBackColor = true;
            this.singupbutton.Click += new System.EventHandler(this.singupbutton_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(605, 436);
            this.Controls.Add(this.singupbutton);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lnameText);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.emailText);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.fnameText);
            this.Controls.Add(this.label1);
            this.Name = "Login";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox fnameText;
        private System.Windows.Forms.TextBox lnameText;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox emailText;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox treportcheckBox;
        private System.Windows.Forms.CheckBox reportscheckBox;
        private System.Windows.Forms.CheckBox smscheckBox;
        private System.Windows.Forms.Label Trlabel;
        private System.Windows.Forms.Label SNlabel;
        private System.Windows.Forms.Button singupbutton;
    }
}

