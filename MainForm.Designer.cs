namespace LanguageSchoolProject
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            dgvStudents = new DataGridView();
            colLastName = new DataGridViewTextBoxColumn();
            colDebt = new DataGridViewTextBoxColumn();
            colCoursePrice = new DataGridViewTextBoxColumn();
            colLevel = new DataGridViewTextBoxColumn();
            colFirstName = new DataGridViewTextBoxColumn();
            contextMenuStrip1 = new ContextMenuStrip(components);
            редагуватиToolStripMenuItem = new ToolStripMenuItem();
            оплатаToolStripMenuItem = new ToolStripMenuItem();
            видалитиToolStripMenuItem = new ToolStripMenuItem();
            label2 = new Label();
            toolStrip1 = new ToolStrip();
            tsbAddStudent = new ToolStripButton();
            tsbDeleteStudent = new ToolStripButton();
            tsbShowDebtors = new ToolStripButton();
            tsbMakePayment = new ToolStripButton();
            tsbGroupByLevel = new ToolStripButton();
            tsbSearch = new ToolStripButton();
            tsbReset = new ToolStripButton();
            tsbEdit = new ToolStripButton();
            tsbExport = new ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            contextMenuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.FromArgb(45, 45, 48);
            dgvStudents.BorderStyle = BorderStyle.None;
            dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { colLastName, colDebt, colCoursePrice, colLevel, colFirstName });
            dgvStudents.ContextMenuStrip = contextMenuStrip1;
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.GridColor = Color.FromArgb(60, 60, 60);
            dgvStudents.Location = new Point(12, 61);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(776, 310);
            dgvStudents.TabIndex = 0;
            dgvStudents.CellFormatting += dgvStudents_CellFormatting;
            // 
            // colLastName
            // 
            colLastName.DataPropertyName = "LastName";
            colLastName.HeaderText = "Прізвище";
            colLastName.MinimumWidth = 6;
            colLastName.Name = "colLastName";
            // 
            // colDebt
            // 
            colDebt.DataPropertyName = "Debt";
            colDebt.HeaderText = "Борг";
            colDebt.MinimumWidth = 6;
            colDebt.Name = "colDebt";
            // 
            // colCoursePrice
            // 
            colCoursePrice.DataPropertyName = "CoursePrice";
            colCoursePrice.HeaderText = "Ціна";
            colCoursePrice.MinimumWidth = 6;
            colCoursePrice.Name = "colCoursePrice";
            // 
            // colLevel
            // 
            colLevel.DataPropertyName = "Level";
            colLevel.HeaderText = "Рівень";
            colLevel.MinimumWidth = 6;
            colLevel.Name = "colLevel";
            // 
            // colFirstName
            // 
            colFirstName.DataPropertyName = "FirstName";
            colFirstName.HeaderText = "Ім'я";
            colFirstName.MinimumWidth = 6;
            colFirstName.Name = "colFirstName";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { редагуватиToolStripMenuItem, оплатаToolStripMenuItem, видалитиToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(155, 76);
            // 
            // редагуватиToolStripMenuItem
            // 
            редагуватиToolStripMenuItem.Name = "редагуватиToolStripMenuItem";
            редагуватиToolStripMenuItem.Size = new Size(154, 24);
            редагуватиToolStripMenuItem.Text = "Редагувати";
            редагуватиToolStripMenuItem.Click += btnEdit_Click;
            // 
            // оплатаToolStripMenuItem
            // 
            оплатаToolStripMenuItem.Name = "оплатаToolStripMenuItem";
            оплатаToolStripMenuItem.Size = new Size(154, 24);
            оплатаToolStripMenuItem.Text = "Оплата";
            оплатаToolStripMenuItem.Click += toolStripButton4_Click;
            // 
            // видалитиToolStripMenuItem
            // 
            видалитиToolStripMenuItem.Name = "видалитиToolStripMenuItem";
            видалитиToolStripMenuItem.Size = new Size(154, 24);
            видалитиToolStripMenuItem.Text = "Видалити";
            видалитиToolStripMenuItem.Click += toolStripButton2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(222, 390);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 7;
            label2.Text = "label2";
            // 
            // toolStrip1
            // 
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.ImageScalingSize = new Size(26, 26);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbAddStudent, tsbDeleteStudent, tsbShowDebtors, tsbMakePayment, tsbGroupByLevel, tsbSearch, tsbReset, tsbEdit, tsbExport });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RenderMode = ToolStripRenderMode.System;
            toolStrip1.Size = new Size(798, 33);
            toolStrip1.TabIndex = 13;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbAddStudent
            // 
            tsbAddStudent.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbAddStudent.Image = Properties.Resources.icons8_добавить_50;
            tsbAddStudent.ImageTransparentColor = Color.Magenta;
            tsbAddStudent.Name = "tsbAddStudent";
            tsbAddStudent.Size = new Size(30, 30);
            tsbAddStudent.Text = "Додати учня";
            tsbAddStudent.Click += toolStripButton1_Click;
            // 
            // tsbDeleteStudent
            // 
            tsbDeleteStudent.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbDeleteStudent.Image = Properties.Resources.icons8_удалить_50;
            tsbDeleteStudent.ImageTransparentColor = Color.Magenta;
            tsbDeleteStudent.Name = "tsbDeleteStudent";
            tsbDeleteStudent.Size = new Size(30, 30);
            tsbDeleteStudent.Text = "Видалити";
            tsbDeleteStudent.Click += toolStripButton2_Click;
            // 
            // tsbShowDebtors
            // 
            tsbShowDebtors.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbShowDebtors.Image = Properties.Resources.icons8_долг_60;
            tsbShowDebtors.ImageTransparentColor = Color.Magenta;
            tsbShowDebtors.Name = "tsbShowDebtors";
            tsbShowDebtors.Size = new Size(30, 30);
            tsbShowDebtors.Text = "Боржники";
            tsbShowDebtors.Click += toolStripButton3_Click;
            // 
            // tsbMakePayment
            // 
            tsbMakePayment.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbMakePayment.Image = Properties.Resources.icons8_оплата_50;
            tsbMakePayment.ImageTransparentColor = Color.Magenta;
            tsbMakePayment.Name = "tsbMakePayment";
            tsbMakePayment.Size = new Size(30, 30);
            tsbMakePayment.Text = "Оплата";
            tsbMakePayment.Click += toolStripButton4_Click;
            // 
            // tsbGroupByLevel
            // 
            tsbGroupByLevel.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbGroupByLevel.Image = Properties.Resources.icons8_группа_50;
            tsbGroupByLevel.ImageTransparentColor = Color.Magenta;
            tsbGroupByLevel.Name = "tsbGroupByLevel";
            tsbGroupByLevel.Size = new Size(30, 30);
            tsbGroupByLevel.Text = "Групування";
            tsbGroupByLevel.Click += toolStripButton5_Click;
            // 
            // tsbSearch
            // 
            tsbSearch.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbSearch.Image = Properties.Resources.icons8_поиск_30;
            tsbSearch.ImageTransparentColor = Color.Magenta;
            tsbSearch.Name = "tsbSearch";
            tsbSearch.Size = new Size(30, 30);
            tsbSearch.Text = "Пошук";
            tsbSearch.Click += btnSearch_Click;
            tsbSearch.TextChanged += tsbSearch_TextChanged;
            // 
            // tsbReset
            // 
            tsbReset.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbReset.Image = Properties.Resources.icons8_повторяющееся_уведомление_50;
            tsbReset.ImageTransparentColor = Color.Magenta;
            tsbReset.Name = "tsbReset";
            tsbReset.Size = new Size(30, 30);
            tsbReset.Text = "Скинути";
            tsbReset.Click += btnReset_Click;
            // 
            // tsbEdit
            // 
            tsbEdit.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbEdit.Image = Properties.Resources.icons8_редактировать_48;
            tsbEdit.ImageTransparentColor = Color.Magenta;
            tsbEdit.Name = "tsbEdit";
            tsbEdit.Size = new Size(30, 30);
            tsbEdit.Text = "Редагувати";
            tsbEdit.Click += btnEdit_Click;
            // 
            // tsbExport
            // 
            tsbExport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbExport.Image = (Image)resources.GetObject("tsbExport.Image");
            tsbExport.ImageTransparentColor = Color.Magenta;
            tsbExport.Name = "tsbExport";
            tsbExport.Size = new Size(30, 30);
            tsbExport.Text = "Експорт у файл";
            tsbExport.Click += tsbExport_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(798, 450);
            Controls.Add(label2);
            Controls.Add(dgvStudents);
            Controls.Add(toolStrip1);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Система керування мовною школою";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudents;
        private Label label2;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbAddStudent;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripButton tsbDeleteStudent;
        private ToolStripButton tsbShowDebtors;
        private ToolStripButton tsbMakePayment;
        private ToolStripButton tsbGroupByLevel;
        private ToolStripButton tsbSearch;
        private ToolStripButton tsbReset;
        private ToolStripButton tsbEdit;
        private ToolStripMenuItem редагуватиToolStripMenuItem;
        private ToolStripMenuItem оплатаToolStripMenuItem;
        private ToolStripMenuItem видалитиToolStripMenuItem;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewTextBoxColumn colDebt;
        private DataGridViewTextBoxColumn colCoursePrice;
        private DataGridViewTextBoxColumn colLevel;
        private DataGridViewTextBoxColumn colFirstName;
        private ToolStripButton tsbExport;
    }
}