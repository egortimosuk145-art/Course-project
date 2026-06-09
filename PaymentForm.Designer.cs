namespace LanguageSchoolProject
{
    partial class PaymentForm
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
            lblStudentName = new Label();
            dgvPayments = new DataGridView();
            groupBox1 = new GroupBox();
            txtPayAmount = new TextBox();
            txtDescription = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnAddPayment = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblStudentName.Location = new Point(367, 20);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(53, 23);
            lblStudentName.TabIndex = 0;
            lblStudentName.Text = "label1";
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.BackgroundColor = Color.FromArgb(45, 45, 48);
            dgvPayments.BorderStyle = BorderStyle.None;
            dgvPayments.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.EnableHeadersVisualStyles = false;
            dgvPayments.GridColor = Color.FromArgb(60, 60, 60);
            dgvPayments.Location = new Point(12, 46);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersWidth = 51;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(776, 140);
            dgvPayments.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtPayAmount);
            groupBox1.Controls.Add(txtDescription);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnAddPayment);
            groupBox1.Location = new Point(12, 240);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 176);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Поле оплати";
            // 
            // txtPayAmount
            // 
            txtPayAmount.Location = new Point(299, 26);
            txtPayAmount.Name = "txtPayAmount";
            txtPayAmount.Size = new Size(184, 27);
            txtPayAmount.TabIndex = 5;
            txtPayAmount.KeyPress += txtNumeric_KeyPress;
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Location = new Point(299, 78);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(184, 27);
            txtDescription.TabIndex = 4;
            txtDescription.KeyPress += txtTextBox_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 85);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 2;
            label2.Text = "Призначення";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 36);
            label1.Name = "label1";
            label1.Size = new Size(44, 20);
            label1.TabIndex = 1;
            label1.Text = "Сума";
            // 
            // btnAddPayment
            // 
            btnAddPayment.BackColor = Color.FromArgb(0, 95, 184);
            btnAddPayment.FlatAppearance.BorderSize = 0;
            btnAddPayment.FlatStyle = FlatStyle.Flat;
            btnAddPayment.ForeColor = Color.White;
            btnAddPayment.Location = new Point(299, 129);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(184, 41);
            btnAddPayment.TabIndex = 0;
            btnAddPayment.Text = "Оплата";
            btnAddPayment.UseVisualStyleBackColor = false;
            btnAddPayment.Click += btnAddPayment_Click_1;
            // 
            // PaymentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(dgvPayments);
            Controls.Add(lblStudentName);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "PaymentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Фінансовий звіт студента";
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentName;
        private DataGridView dgvPayments;
        private GroupBox groupBox1;
        private Button btnAddPayment;
        private TextBox txtDescription;
        private Label label2;
        private Label label1;
        private TextBox txtPayAmount;
    }
}