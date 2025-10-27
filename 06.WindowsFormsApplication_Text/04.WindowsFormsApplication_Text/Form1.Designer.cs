namespace _04.WindowsFormsApplication_Text
{
    partial class BookPaying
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
            this.toText = new System.Windows.Forms.TextBox();
            this.fromText = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.fnameText = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.idcardradio = new System.Windows.Forms.RadioButton();
            this.passportradio = new System.Windows.Forms.RadioButton();
            this.Dlabel1 = new System.Windows.Forms.Label();
            this.documentText = new System.Windows.Forms.TextBox();
            this.Dlabel2 = new System.Windows.Forms.Label();
            this.Dissuedate = new System.Windows.Forms.DateTimePicker();
            this.Dexpirydate = new System.Windows.Forms.DateTimePicker();
            this.Dlabel3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.baggsNumber = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.baggsNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "To.";
            // 
            // toText
            // 
            this.toText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toText.Location = new System.Drawing.Point(58, 25);
            this.toText.Name = "toText";
            this.toText.Size = new System.Drawing.Size(195, 24);
            this.toText.TabIndex = 1;
            // 
            // fromText
            // 
            this.fromText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fromText.Location = new System.Drawing.Point(494, 22);
            this.fromText.Name = "fromText";
            this.fromText.Size = new System.Drawing.Size(224, 24);
            this.fromText.TabIndex = 3;
            this.fromText.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(429, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "From.";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.CalendarDimensions = new System.Drawing.Size(1, 2);
            this.monthCalendar1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.monthCalendar1.Location = new System.Drawing.Point(31, 94);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.SelectionRange = new System.Windows.Forms.SelectionRange(new System.DateTime(2021, 7, 5, 0, 0, 0, 0), new System.DateTime(2021, 7, 8, 0, 0, 0, 0));
            this.monthCalendar1.ShowToday = false;
            this.monthCalendar1.ShowTodayCircle = false;
            this.monthCalendar1.ShowWeekNumbers = true;
            this.monthCalendar1.TabIndex = 4;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(489, 136);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(224, 24);
            this.textBox3.TabIndex = 8;
            this.textBox3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(295, 141);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 18);
            this.label3.TabIndex = 7;
            this.label3.Text = "Last Name";
            // 
            // fnameText
            // 
            this.fnameText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fnameText.Location = new System.Drawing.Point(489, 94);
            this.fnameText.Name = "fnameText";
            this.fnameText.Size = new System.Drawing.Size(224, 24);
            this.fnameText.TabIndex = 6;
            this.fnameText.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(295, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "Frist Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(295, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 18);
            this.label5.TabIndex = 9;
            this.label5.Text = "Travel Document";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.idcardradio);
            this.groupBox1.Controls.Add(this.passportradio);
            this.groupBox1.Location = new System.Drawing.Point(489, 166);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(211, 36);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            // 
            // idcardradio
            // 
            this.idcardradio.AutoSize = true;
            this.idcardradio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idcardradio.Location = new System.Drawing.Point(115, 12);
            this.idcardradio.Name = "idcardradio";
            this.idcardradio.Size = new System.Drawing.Size(78, 20);
            this.idcardradio.TabIndex = 1;
            this.idcardradio.TabStop = true;
            this.idcardradio.Text = "ID Crad";
            this.idcardradio.UseVisualStyleBackColor = true;
            this.idcardradio.CheckedChanged += new System.EventHandler(this.idcardradio_CheckedChanged);
            // 
            // passportradio
            // 
            this.passportradio.AutoSize = true;
            this.passportradio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passportradio.Location = new System.Drawing.Point(17, 12);
            this.passportradio.Name = "passportradio";
            this.passportradio.Size = new System.Drawing.Size(88, 20);
            this.passportradio.TabIndex = 0;
            this.passportradio.TabStop = true;
            this.passportradio.Text = "Passport";
            this.passportradio.UseVisualStyleBackColor = true;
            this.passportradio.CheckedChanged += new System.EventHandler(this.passportradio_CheckedChanged);
            // 
            // Dlabel1
            // 
            this.Dlabel1.AutoSize = true;
            this.Dlabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dlabel1.Location = new System.Drawing.Point(295, 220);
            this.Dlabel1.Name = "Dlabel1";
            this.Dlabel1.Size = new System.Drawing.Size(117, 18);
            this.Dlabel1.TabIndex = 11;
            this.Dlabel1.Text = "Document  No";
            // 
            // documentText
            // 
            this.documentText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.documentText.Location = new System.Drawing.Point(489, 218);
            this.documentText.Name = "documentText";
            this.documentText.Size = new System.Drawing.Size(224, 24);
            this.documentText.TabIndex = 12;
            // 
            // Dlabel2
            // 
            this.Dlabel2.AutoSize = true;
            this.Dlabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dlabel2.Location = new System.Drawing.Point(295, 260);
            this.Dlabel2.Name = "Dlabel2";
            this.Dlabel2.Size = new System.Drawing.Size(175, 18);
            this.Dlabel2.TabIndex = 13;
            this.Dlabel2.Text = "Document  Issue Date";
            // 
            // Dissuedate
            // 
            this.Dissuedate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dissuedate.Location = new System.Drawing.Point(489, 262);
            this.Dissuedate.Name = "Dissuedate";
            this.Dissuedate.Size = new System.Drawing.Size(224, 20);
            this.Dissuedate.TabIndex = 14;
            // 
            // Dexpirydate
            // 
            this.Dexpirydate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dexpirydate.Location = new System.Drawing.Point(489, 302);
            this.Dexpirydate.Name = "Dexpirydate";
            this.Dexpirydate.Size = new System.Drawing.Size(224, 20);
            this.Dexpirydate.TabIndex = 16;
            // 
            // Dlabel3
            // 
            this.Dlabel3.AutoSize = true;
            this.Dlabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dlabel3.Location = new System.Drawing.Point(295, 301);
            this.Dlabel3.Name = "Dlabel3";
            this.Dlabel3.Size = new System.Drawing.Size(181, 18);
            this.Dlabel3.TabIndex = 15;
            this.Dlabel3.Text = "Document  Expiry Date";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(295, 341);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 18);
            this.label9.TabIndex = 17;
            this.label9.Text = "Baggage";
            // 
            // baggsNumber
            // 
            this.baggsNumber.Location = new System.Drawing.Point(489, 343);
            this.baggsNumber.Name = "baggsNumber";
            this.baggsNumber.Size = new System.Drawing.Size(105, 20);
            this.baggsNumber.TabIndex = 18;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Tomato;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(5, 410);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(726, 34);
            this.button1.TabIndex = 19;
            this.button1.Text = "Book (without paying)";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(591, 343);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(35, 18);
            this.label10.TabIndex = 20;
            this.label10.Text = "kgs";
            // 
            // BookPaying
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 444);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.baggsNumber);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.Dexpirydate);
            this.Controls.Add(this.Dlabel3);
            this.Controls.Add(this.Dissuedate);
            this.Controls.Add(this.Dlabel2);
            this.Controls.Add(this.documentText);
            this.Controls.Add(this.Dlabel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.fnameText);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.fromText);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.toText);
            this.Controls.Add(this.label1);
            this.Name = "BookPaying";
            this.Text = "Book_Paying";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.baggsNumber)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox toText;
        private System.Windows.Forms.TextBox fromText;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox fnameText;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton idcardradio;
        private System.Windows.Forms.RadioButton passportradio;
        private System.Windows.Forms.Label Dlabel1;
        private System.Windows.Forms.TextBox documentText;
        private System.Windows.Forms.Label Dlabel2;
        private System.Windows.Forms.DateTimePicker Dissuedate;
        private System.Windows.Forms.DateTimePicker Dexpirydate;
        private System.Windows.Forms.Label Dlabel3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown baggsNumber;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label10;
    }
}

