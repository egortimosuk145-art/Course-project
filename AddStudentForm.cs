using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LanguageSchoolProject
{
    public partial class AddStudentForm : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Student NewStudent { get; set; }
        private Student _studentToEdit;

        public AddStudentForm()
        {
            InitializeComponent();
            this.AcceptButton = btnSave;
        }

        public AddStudentForm(Student student) : this()
        {
            _studentToEdit = student;
            txtLastName.Text = student.LastName;
            txtFirstName.Text = student.FirstName;
            cmbLevel.SelectedItem = student.Level;

            txtPrice.Text = student.CoursePrice.ToString();
            txtAmount.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Будь ласка, заповніть всі обов'язкові поля!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtFirstName.Text.Any(char.IsDigit) || txtLastName.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Ім'я та прізвище не можуть містити цифри!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbLevel.SelectedIndex == -1)
            {
                MessageBox.Show("Будь ласка, оберіть рівень знань мови!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double coursePrice = double.Parse(txtPrice.Text);

            if (_studentToEdit != null)
            {
                _studentToEdit.LastName = txtLastName.Text;
                _studentToEdit.FirstName = txtFirstName.Text;
                _studentToEdit.Level = cmbLevel.Text;
                _studentToEdit.CoursePrice = coursePrice;

                this.NewStudent = _studentToEdit;
            }
            else
            {
                this.NewStudent = new Student(
                    txtLastName.Text,
                    txtFirstName.Text,
                    cmbLevel.Text,
                    coursePrice
                );

                if (txtAmount.Visible && !string.IsNullOrWhiteSpace(txtAmount.Text))
                {
                    double paid = double.Parse(txtAmount.Text);
                    if (paid > 0)
                    {
                        this.NewStudent.PaymentHistory.Add(new TuitionFee(paid, "Перший внесок"));
                    }
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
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