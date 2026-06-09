using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LanguageSchoolProject
{
    public partial class PaymentForm : Form
    {
        private Student currentStudent;

        public PaymentForm(Student student)
        {
            InitializeComponent();
            this.currentStudent = student;

            lblStudentName.Text = $"Учень: {student.LastName} {student.FirstName}";

            RefreshPaymentGrid();
            this.AcceptButton = btnAddPayment;
        }

        private void RefreshPaymentGrid()
        {
            dgvPayments.DataSource = null;
            dgvPayments.DataSource = currentStudent.PaymentHistory;

            if (dgvPayments.Columns.Count > 0)
            {
                if (dgvPayments.Columns.Contains("Date"))
                    dgvPayments.Columns["Date"].HeaderText = "Дата";

                if (dgvPayments.Columns.Contains("Amount"))
                    dgvPayments.Columns["Amount"].HeaderText = "Сума";

                if (dgvPayments.Columns.Contains("Description"))
                    dgvPayments.Columns["Description"].HeaderText = "Призначення";
            }
        }

        private void btnAddPayment_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPayAmount.Text))
            {
                MessageBox.Show("Будь ласка, введіть суму оплати!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double amount = double.Parse(txtPayAmount.Text);

            if (amount <= 0)
            {
                MessageBox.Show("Сума оплати повинна бути більшою за нуль!");
                return;
            }

            string description = string.IsNullOrWhiteSpace(txtDescription.Text)
                                 ? "Оплата за курс"
                                 : txtDescription.Text;

            TuitionFee newPayment = new TuitionFee(amount, description);
            currentStudent.PaymentHistory.Add(newPayment);

            RefreshPaymentGrid();

            txtPayAmount.Clear(); 
            txtDescription.Clear();

            MessageBox.Show("Оплату успішно додано!");
        }

        private void txtTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }

            TextBox txt = sender as TextBox;
            if (e.KeyChar == ' ' && txt.Text.Length == 0)
            {
                e.Handled = true;
            }
        }

        private void txtNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}