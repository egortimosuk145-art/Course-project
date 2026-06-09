using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LanguageSchoolProject
{
    public partial class MainForm : Form
    {
        private SchoolManager manager = new SchoolManager();
        public MainForm()
        {
            InitializeComponent();
            manager.LoadData();
            RefreshGrid();
        }

        public void RefreshGrid(List<Student> data = null)
        {
            var listForDisplay = (data ?? manager.Students).Where(s => s != null).ToList();
            dgvStudents.AutoGenerateColumns = false;
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = listForDisplay;

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                var student = (Student)row.DataBoundItem;
                if (student != null && student.GetDebt() > 0)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }

            double totalDebt = listForDisplay.Sum(s => s.GetDebt());
            int totalStudents = listForDisplay.Count;

            string popularLevel = listForDisplay.Any()
                ? listForDisplay.GroupBy(s => s.Level).OrderByDescending(g => g.Count()).First().Key
                : "Н/Д";

            label2.Text = $"Студентів: {totalStudents} | Популярний рівень: {popularLevel} | Загальний борг: {totalDebt} грн";
        }

        private void dgvStudents_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var selectedStudent = (Student)dgvStudents.Rows[e.RowIndex].DataBoundItem;
                using (PaymentForm payForm = new PaymentForm(selectedStudent))
                {
                    payForm.ShowDialog();
                    manager.SaveData();
                    RefreshGrid();
                }
            }
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            using (AddStudentForm addForm = new AddStudentForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    if (addForm.NewStudent != null)
                    {
                        manager.Students.Add(addForm.NewStudent);
                        manager.SaveData();
                        RefreshGrid();
                    }
                }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                Student selectedStudent = (Student)dgvStudents.CurrentRow.DataBoundItem;

                var result = MessageBox.Show($"Ви впевнені, що хочете видалити учня {selectedStudent.LastName}?",
                                             "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    manager.Students.Remove(selectedStudent);

                    manager.SaveData();
                    RefreshGrid();
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть учня в таблиці!");
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            var debtors = manager.Students
               .Where(s => s != null && s.GetDebt() > 0)
               .ToList();
            RefreshGrid(debtors);
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                Student selected = (Student)dgvStudents.CurrentRow.DataBoundItem;

                PaymentForm payForm = new PaymentForm(selected);

                payForm.ShowDialog();

                manager.SaveData();
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Будь ласка, оберіть студента зі списку!");
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            string selectedLevel = Microsoft.VisualBasic.Interaction.InputBox(
       "Введіть рівень для фільтрації (Beginner, Intermediate, Advanced):",
       "Групування за рівнем"
   );

            if (!string.IsNullOrWhiteSpace(selectedLevel))
            {
                var filtered = manager.Students
                    .Where(s => s != null && s.Level.ToLower().Contains(selectedLevel.ToLower()))
                    .ToList();

                if (filtered.Count > 0)
                {
                    RefreshGrid(filtered);
                }
                else
                {
                    MessageBox.Show("Студентів з таким рівнем не знайдено.");
                    RefreshGrid();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Form inputForm = new Form();
            Label lbl = new Label { Text = "Введіть прізвище студента:", Left = 10, Top = 10, Width = 200 };
            TextBox txt = new TextBox { Left = 10, Top = 35, Width = 250 };
            Button btnOk = new Button { Text = "ОК", Left = 185, Top = 70, Width = 75, DialogResult = DialogResult.OK };

            inputForm.AcceptButton = btnOk;

            inputForm.Load += (s, args) => { inputForm.ActiveControl = txt; };

            txt.KeyPress += (s, args) =>
            {
                if (!char.IsLetter(args.KeyChar) && !char.IsControl(args.KeyChar))
                {
                    args.Handled = true;
                }
            };

            inputForm.Text = "Пошук студента";
            inputForm.ClientSize = new Size(275, 110);
            inputForm.Controls.AddRange(new Control[] { lbl, txt, btnOk });
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.MaximizeBox = false;

            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                string searchName = txt.Text.Trim().ToLower();

                var filteredStudents = manager.Students.Where(s =>
                    s != null &&
                    s.LastName != null &&
                    s.LastName.ToLower().Contains(searchName)).ToList();

                if (filteredStudents.Any())
                {
                    RefreshGrid(filteredStudents);
                    label2.Text = $"Результати пошуку: {filteredStudents.Count} осіб";
                }
                else
                {
                    MessageBox.Show("Студентів з таким прізвищем не знайдено.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                Student selected = (Student)dgvStudents.CurrentRow.DataBoundItem;

                AddStudentForm editForm = new AddStudentForm(selected);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    manager.SaveData();
                    RefreshGrid();
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            RefreshGrid(manager.Students);
        }

        private string ShowTextInputDialog(string title, string prompt)
        {
            Form form = new Form();
            Label label = new Label { Left = 10, Top = 20, Text = prompt, Width = 350 };
            TextBox textBox = new TextBox { Left = 10, Top = 45, Width = 350 };
            Button buttonOk = new Button { Text = "OK", Left = 285, Top = 80, Width = 75, DialogResult = DialogResult.OK };

            textBox.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ',')
                {
                    e.Handled = true;
                }
            };

            form.BackColor = Color.White;
            form.Font = new Font("Segoe UI", 9);
            form.Text = title;
            form.ClientSize = new Size(380, 120);
            form.Controls.AddRange(new Control[] { label, textBox, buttonOk });
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;
            form.MaximizeBox = false;

            return form.ShowDialog() == DialogResult.OK ? textBox.Text : null;
        }

        private void tsbExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Text Files|*.txt", FileName = "Звіт_боржників.txt" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var debtors = manager.Students
                        .Where(s => s != null && s.GetDebt() > 0)
                        .ToList();

                    if (debtors.Count == 0)
                    {
                        MessageBox.Show("Боржників не знайдено.");
                        return;
                    }

                    string report = "ЗВІТ ПО БОРЖНИКАХ\n" + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "\n\n";

                    foreach (var s in debtors)
                    {
                        report += $"{s.LastName} {s.FirstName} — Борг: {s.GetDebt()} грн\n";
                    }

                    try
                    {
                        System.IO.File.WriteAllText(sfd.FileName, report);
                        MessageBox.Show("Звіт успішно збережено!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Помилка при збереженні файлу: {ex.Message}");
                    }
                }
            }
        }

        private void tsbSearch_TextChanged(object sender, EventArgs e)
        {
            ToolStripTextBox searchBox = (ToolStripTextBox)sender;
            string query = searchBox.Text.ToLower().Trim();

            var filtered = manager.Students.Where(s =>
                s != null &&
                ((s.LastName != null && s.LastName.ToLower().Contains(query)) ||
                 (s.FirstName != null && s.FirstName.ToLower().Contains(query)))
            ).ToList();

            RefreshGrid(filtered);
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                var student = (Student)dgvStudents.SelectedRows[0].DataBoundItem;

                if (student != null)
                {
                    label2.Text = $"Обрано: {student.LastName} {student.FirstName} | " +
                                  $"Рівень: {student.Level} | Борг: {student.GetDebt()} грн";
                }
            }
        }

        private void dgvStudents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvStudents.Rows[e.RowIndex].DataBoundItem is Student student)
            {
                e.CellStyle.BackColor = Color.FromArgb(45, 45, 48); 
                e.CellStyle.ForeColor = Color.White;               
                e.CellStyle.SelectionBackColor = Color.FromArgb(120, 0, 0); 
                e.CellStyle.SelectionForeColor = Color.White;              

                if (student.Debt > 0)
                {
                    e.CellStyle.BackColor = Color.FromArgb(180, 0, 0);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.SelectionBackColor = Color.FromArgb(180, 0, 0);
                    e.CellStyle.SelectionForeColor = Color.White;
                }
            }
        }
    }
}
