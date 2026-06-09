namespace LanguageSchoolProject
{
    partial class AddStudentForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            cmbLevel = new ComboBox();
            btnSave = new Button();
            txtPrice = new TextBox();
            txtAmount = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(0, 9, 102, 225);
            label1.Location = new Point(196, 45);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 0;
            label1.Text = "Прізвище";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(0, 9, 102, 225);
            label2.Location = new Point(238, 115);
            label2.Name = "label2";
            label2.Size = new Size(35, 20);
            label2.TabIndex = 1;
            label2.Text = "Ім'я";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(0, 9, 102, 225);
            label3.Location = new Point(219, 178);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "Рівень";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(0, 9, 102, 225);
            label4.Location = new Point(191, 236);
            label4.Name = "label4";
            label4.Size = new Size(82, 20);
            label4.TabIndex = 3;
            label4.Text = "Ціна курсу";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(0, 9, 102, 225);
            label5.Location = new Point(109, 296);
            label5.Name = "label5";
            label5.Size = new Size(164, 20);
            label5.TabIndex = 4;
            label5.Text = "Скільки вже оплачено";
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Location = new Point(296, 42);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(194, 27);
            txtLastName.TabIndex = 5;
            txtLastName.KeyPress += txtTextBox_KeyPress;
            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Location = new Point(296, 112);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(194, 27);
            txtFirstName.TabIndex = 6;
            txtFirstName.KeyPress += txtTextBox_KeyPress;
            // 
            // cmbLevel
            // 
            cmbLevel.FormattingEnabled = true;
            cmbLevel.Items.AddRange(new object[] { "Beginner ", "Intermediate ", "Advanced" });
            cmbLevel.Location = new Point(296, 170);
            cmbLevel.Name = "cmbLevel";
            cmbLevel.Size = new Size(194, 28);
            cmbLevel.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 95, 184);
            btnSave.DialogResult = DialogResult.OK;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(317, 371);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(136, 41);
            btnSave.TabIndex = 10;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(296, 233);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(194, 27);
            txtPrice.TabIndex = 13;
            txtPrice.KeyPress += txtNumeric_KeyPress;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(296, 289);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(194, 27);
            txtAmount.TabIndex = 12;
            txtAmount.KeyPress += txtNumeric_KeyPress;
            // 
            // AddStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(800, 450);
            Controls.Add(txtAmount);
            Controls.Add(txtPrice);
            Controls.Add(btnSave);
            Controls.Add(cmbLevel);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AddStudentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редагування даних студента";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private ComboBox cmbLevel;
        private Button btnSave;
        private TextBox txtPrice;
        private TextBox txtAmount;
    }
}