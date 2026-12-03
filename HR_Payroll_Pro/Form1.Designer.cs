namespace HR_Payroll_Pro
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTopNav = new System.Windows.Forms.Panel();
            this.btnTabPayroll = new System.Windows.Forms.Button();
            this.btnTabTimesheet = new System.Windows.Forms.Button();
            this.btnTabEmployees = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.panelEmployees = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.picPhoto = new System.Windows.Forms.PictureBox();
            this.btnAddPhoto = new System.Windows.Forms.Button();
            this.txtNamePosition = new System.Windows.Forms.TextBox();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.dtpHireDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBirthDate = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelTimesheet = new System.Windows.Forms.Panel();
            this.panelPayroll = new System.Windows.Forms.Panel();
            this.btnSavePayroll = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.panel8 = new System.Windows.Forms.Panel();
            this.lblTotalToPay = new System.Windows.Forms.Label();
            this.lblTotalDeducted = new System.Windows.Forms.Label();
            this.lblTotalAccrued = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.dgvPayroll = new System.Windows.Forms.DataGridView();
            this.label16 = new System.Windows.Forms.Label();
            this.btnCalculatePayroll = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.cmbPayrollMonth = new System.Windows.Forms.ComboBox();
            this.cmbPayrollYear = new System.Windows.Forms.ComboBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.btnClearTimesheet = new System.Windows.Forms.Button();
            this.btnSaveTimesheet = new System.Windows.Forms.Button();
            this.btnAutoFill = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.dgvTimesheet = new System.Windows.Forms.DataGridView();
            this.btnDelete = new System.Windows.Forms.Button();
            this.panelTopNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.panel1.SuspendLayout();
            this.panelTimesheet.SuspendLayout();
            this.panelPayroll.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).BeginInit();
            this.panel6.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimesheet)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTopNav
            // 
            this.panelTopNav.BackColor = System.Drawing.Color.MidnightBlue;
            this.panelTopNav.Controls.Add(this.btnTabPayroll);
            this.panelTopNav.Controls.Add(this.btnTabTimesheet);
            this.panelTopNav.Controls.Add(this.btnTabEmployees);
            this.panelTopNav.Controls.Add(this.lblLogo);
            this.panelTopNav.Controls.Add(this.panelEmployees);
            this.panelTopNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopNav.Location = new System.Drawing.Point(0, 0);
            this.panelTopNav.Name = "panelTopNav";
            this.panelTopNav.Size = new System.Drawing.Size(1082, 80);
            this.panelTopNav.TabIndex = 0;
            // 
            // btnTabPayroll
            // 
            this.btnTabPayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabPayroll.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnTabPayroll.ForeColor = System.Drawing.Color.White;
            this.btnTabPayroll.Location = new System.Drawing.Point(853, 23);
            this.btnTabPayroll.Name = "btnTabPayroll";
            this.btnTabPayroll.Size = new System.Drawing.Size(151, 35);
            this.btnTabPayroll.TabIndex = 3;
            this.btnTabPayroll.Text = "Розрахунок";
            this.btnTabPayroll.UseVisualStyleBackColor = true;
            this.btnTabPayroll.Click += new System.EventHandler(this.btnTabPayroll_Click);
            // 
            // btnTabTimesheet
            // 
            this.btnTabTimesheet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabTimesheet.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnTabTimesheet.ForeColor = System.Drawing.Color.White;
            this.btnTabTimesheet.Location = new System.Drawing.Point(524, 23);
            this.btnTabTimesheet.Name = "btnTabTimesheet";
            this.btnTabTimesheet.Size = new System.Drawing.Size(223, 35);
            this.btnTabTimesheet.TabIndex = 2;
            this.btnTabTimesheet.Text = "Табель && Відпустки";
            this.btnTabTimesheet.UseVisualStyleBackColor = true;
            this.btnTabTimesheet.Click += new System.EventHandler(this.btnTabTimesheet_Click);
            // 
            // btnTabEmployees
            // 
            this.btnTabEmployees.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnTabEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabEmployees.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnTabEmployees.ForeColor = System.Drawing.Color.White;
            this.btnTabEmployees.Location = new System.Drawing.Point(270, 23);
            this.btnTabEmployees.Name = "btnTabEmployees";
            this.btnTabEmployees.Size = new System.Drawing.Size(166, 35);
            this.btnTabEmployees.TabIndex = 1;
            this.btnTabEmployees.Text = "Працівники";
            this.btnTabEmployees.UseVisualStyleBackColor = false;
            this.btnTabEmployees.Click += new System.EventHandler(this.btnTabEmployees_Click);
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(22, 27);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(209, 29);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "HR && Payroll Pro";
            // 
            // panelEmployees
            // 
            this.panelEmployees.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panelEmployees.Location = new System.Drawing.Point(3, 86);
            this.panelEmployees.Name = "panelEmployees";
            this.panelEmployees.Size = new System.Drawing.Size(1082, 571);
            this.panelEmployees.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Кадри";
            // 
            // picPhoto
            // 
            this.picPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPhoto.Location = new System.Drawing.Point(448, 129);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.Size = new System.Drawing.Size(182, 224);
            this.picPhoto.TabIndex = 2;
            this.picPhoto.TabStop = false;
            // 
            // btnAddPhoto
            // 
            this.btnAddPhoto.Location = new System.Drawing.Point(481, 359);
            this.btnAddPhoto.Name = "btnAddPhoto";
            this.btnAddPhoto.Size = new System.Drawing.Size(114, 30);
            this.btnAddPhoto.TabIndex = 3;
            this.btnAddPhoto.Text = "Додати фото";
            this.btnAddPhoto.UseVisualStyleBackColor = true;
            this.btnAddPhoto.Click += new System.EventHandler(this.btnAddPhoto_Click);
            // 
            // txtNamePosition
            // 
            this.txtNamePosition.Location = new System.Drawing.Point(21, 36);
            this.txtNamePosition.Name = "txtNamePosition";
            this.txtNamePosition.Size = new System.Drawing.Size(124, 22);
            this.txtNamePosition.TabIndex = 0;
            // 
            // txtRate
            // 
            this.txtRate.Location = new System.Drawing.Point(21, 86);
            this.txtRate.Name = "txtRate";
            this.txtRate.Size = new System.Drawing.Size(124, 22);
            this.txtRate.TabIndex = 1;
            // 
            // dtpHireDate
            // 
            this.dtpHireDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHireDate.Location = new System.Drawing.Point(159, 55);
            this.dtpHireDate.Name = "dtpHireDate";
            this.dtpHireDate.Size = new System.Drawing.Size(148, 22);
            this.dtpHireDate.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Посада";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Ставка";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(159, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "Дата прийому";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.dtpHireDate);
            this.panel2.Controls.Add(this.txtRate);
            this.panel2.Controls.Add(this.txtNamePosition);
            this.panel2.Location = new System.Drawing.Point(383, 452);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(329, 146);
            this.panel2.TabIndex = 7;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.LightGray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(730, 527);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(138, 34);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Очистити";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Location = new System.Drawing.Point(730, 580);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(138, 33);
            this.btnEdit.TabIndex = 18;
            this.btnEdit.Text = "Оновити";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(895, 527);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(138, 34);
            this.btnSave.TabIndex = 19;
            this.btnSave.Text = "Додати";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(11, 148);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(307, 22);
            this.txtEmail.TabIndex = 14;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(11, 229);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(307, 22);
            this.txtPhone.TabIndex = 15;
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(11, 80);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(307, 22);
            this.txtFullName.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 16);
            this.label6.TabIndex = 8;
            this.label6.Text = "Дані працівника";
            // 
            // txtBirthDate
            // 
            this.txtBirthDate.Location = new System.Drawing.Point(11, 304);
            this.txtBirthDate.Name = "txtBirthDate";
            this.txtBirthDate.Size = new System.Drawing.Size(307, 22);
            this.txtBirthDate.TabIndex = 16;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(8, 268);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(122, 16);
            this.label10.TabIndex = 12;
            this.label10.Text = "Дата народження";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 193);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(119, 16);
            this.label9.TabIndex = 11;
            this.label9.Text = "Номер телефону";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 116);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 16);
            this.label8.TabIndex = 10;
            this.label8.Text = "Пошта";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 46);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 16);
            this.label7.TabIndex = 9;
            this.label7.Text = "ПІБ";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.Control;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.txtBirthDate);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.txtFullName);
            this.panel3.Controls.Add(this.txtPhone);
            this.panel3.Controls.Add(this.txtEmail);
            this.panel3.Location = new System.Drawing.Point(730, 129);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(329, 360);
            this.panel3.TabIndex = 20;
            // 
            // dgvEmployees
            // 
            this.dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmployees.Location = new System.Drawing.Point(13, 80);
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.RowHeadersWidth = 51;
            this.dgvEmployees.RowTemplate.Height = 24;
            this.dgvEmployees.Size = new System.Drawing.Size(307, 373);
            this.dgvEmployees.TabIndex = 5;
            this.dgvEmployees.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployees_CellClick);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(13, 40);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(307, 22);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Список працівників";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.dgvEmployees);
            this.panel1.Location = new System.Drawing.Point(28, 129);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(337, 469);
            this.panel1.TabIndex = 21;
            // 
            // panelTimesheet
            // 
            this.panelTimesheet.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panelTimesheet.Controls.Add(this.panel4);
            this.panelTimesheet.Controls.Add(this.btnClearTimesheet);
            this.panelTimesheet.Controls.Add(this.btnSaveTimesheet);
            this.panelTimesheet.Controls.Add(this.btnAutoFill);
            this.panelTimesheet.Controls.Add(this.panel5);
            this.panelTimesheet.Location = new System.Drawing.Point(0, 83);
            this.panelTimesheet.Name = "panelTimesheet";
            this.panelTimesheet.Size = new System.Drawing.Size(1082, 571);
            this.panelTimesheet.TabIndex = 0;
            this.panelTimesheet.Visible = false;
            // 
            // panelPayroll
            // 
            this.panelPayroll.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panelPayroll.Controls.Add(this.btnSavePayroll);
            this.panelPayroll.Controls.Add(this.btnExportExcel);
            this.panelPayroll.Controls.Add(this.panel8);
            this.panelPayroll.Controls.Add(this.panel7);
            this.panelPayroll.Controls.Add(this.btnCalculatePayroll);
            this.panelPayroll.Controls.Add(this.panel6);
            this.panelPayroll.Location = new System.Drawing.Point(3, 80);
            this.panelPayroll.Name = "panelPayroll";
            this.panelPayroll.Size = new System.Drawing.Size(1079, 574);
            this.panelPayroll.TabIndex = 22;
            // 
            // btnSavePayroll
            // 
            this.btnSavePayroll.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnSavePayroll.FlatAppearance.BorderSize = 0;
            this.btnSavePayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePayroll.Location = new System.Drawing.Point(830, 498);
            this.btnSavePayroll.Name = "btnSavePayroll";
            this.btnSavePayroll.Size = new System.Drawing.Size(192, 33);
            this.btnSavePayroll.TabIndex = 13;
            this.btnSavePayroll.Text = "Зберегти відомість";
            this.btnSavePayroll.UseVisualStyleBackColor = false;
            this.btnSavePayroll.Click += new System.EventHandler(this.btnSavePayroll_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnExportExcel.FlatAppearance.BorderSize = 0;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Location = new System.Drawing.Point(30, 498);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(175, 33);
            this.btnExportExcel.TabIndex = 12;
            this.btnExportExcel.Text = "Експорт в Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.White;
            this.panel8.Controls.Add(this.lblTotalToPay);
            this.panel8.Controls.Add(this.lblTotalDeducted);
            this.panel8.Controls.Add(this.lblTotalAccrued);
            this.panel8.Controls.Add(this.label17);
            this.panel8.Location = new System.Drawing.Point(808, 169);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(238, 281);
            this.panel8.TabIndex = 11;
            // 
            // lblTotalToPay
            // 
            this.lblTotalToPay.AutoSize = true;
            this.lblTotalToPay.Location = new System.Drawing.Point(19, 210);
            this.lblTotalToPay.Name = "lblTotalToPay";
            this.lblTotalToPay.Size = new System.Drawing.Size(135, 16);
            this.lblTotalToPay.TabIndex = 3;
            this.lblTotalToPay.Text = "До виплати: \\n -- грн";
            // 
            // lblTotalDeducted
            // 
            this.lblTotalDeducted.AutoSize = true;
            this.lblTotalDeducted.Location = new System.Drawing.Point(19, 149);
            this.lblTotalDeducted.Name = "lblTotalDeducted";
            this.lblTotalDeducted.Size = new System.Drawing.Size(172, 16);
            this.lblTotalDeducted.TabIndex = 2;
            this.lblTotalDeducted.Text = "Всього утримано: \\n -- грн";
            // 
            // lblTotalAccrued
            // 
            this.lblTotalAccrued.AutoSize = true;
            this.lblTotalAccrued.Location = new System.Drawing.Point(19, 91);
            this.lblTotalAccrued.Name = "lblTotalAccrued";
            this.lblTotalAccrued.Size = new System.Drawing.Size(186, 16);
            this.lblTotalAccrued.TabIndex = 1;
            this.lblTotalAccrued.Text = "Всього нараховано: \\n -- грн";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label17.Location = new System.Drawing.Point(19, 29);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(101, 20);
            this.label17.TabIndex = 0;
            this.label17.Text = "Зведення";
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.White;
            this.panel7.Controls.Add(this.dgvPayroll);
            this.panel7.Controls.Add(this.label16);
            this.panel7.Location = new System.Drawing.Point(30, 169);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(755, 281);
            this.panel7.TabIndex = 10;
            // 
            // dgvPayroll
            // 
            this.dgvPayroll.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayroll.Location = new System.Drawing.Point(8, 32);
            this.dgvPayroll.Name = "dgvPayroll";
            this.dgvPayroll.RowHeadersWidth = 51;
            this.dgvPayroll.RowTemplate.Height = 24;
            this.dgvPayroll.Size = new System.Drawing.Size(727, 234);
            this.dgvPayroll.TabIndex = 1;
            this.dgvPayroll.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPayroll_CellEndEdit);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(8, 7);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(164, 16);
            this.label16.TabIndex = 0;
            this.label16.Text = "Розрахункова відомість";
            // 
            // btnCalculatePayroll
            // 
            this.btnCalculatePayroll.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnCalculatePayroll.FlatAppearance.BorderSize = 0;
            this.btnCalculatePayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculatePayroll.Location = new System.Drawing.Point(402, 60);
            this.btnCalculatePayroll.Name = "btnCalculatePayroll";
            this.btnCalculatePayroll.Size = new System.Drawing.Size(157, 33);
            this.btnCalculatePayroll.TabIndex = 9;
            this.btnCalculatePayroll.Text = "Розрахувати";
            this.btnCalculatePayroll.UseVisualStyleBackColor = false;
            this.btnCalculatePayroll.Click += new System.EventHandler(this.btnCalculatePayroll_Click);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.White;
            this.panel6.Controls.Add(this.label14);
            this.panel6.Controls.Add(this.label15);
            this.panel6.Controls.Add(this.cmbPayrollMonth);
            this.panel6.Controls.Add(this.cmbPayrollYear);
            this.panel6.Location = new System.Drawing.Point(30, 24);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(298, 100);
            this.panel6.TabIndex = 8;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(150, 8);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(26, 16);
            this.label14.TabIndex = 5;
            this.label14.Text = "Рік";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(11, 8);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(50, 16);
            this.label15.TabIndex = 4;
            this.label15.Text = "Місяць";
            // 
            // cmbPayrollMonth
            // 
            this.cmbPayrollMonth.FormattingEnabled = true;
            this.cmbPayrollMonth.Location = new System.Drawing.Point(11, 30);
            this.cmbPayrollMonth.Name = "cmbPayrollMonth";
            this.cmbPayrollMonth.Size = new System.Drawing.Size(121, 24);
            this.cmbPayrollMonth.TabIndex = 2;
            // 
            // cmbPayrollYear
            // 
            this.cmbPayrollYear.FormattingEnabled = true;
            this.cmbPayrollYear.Location = new System.Drawing.Point(153, 30);
            this.cmbPayrollYear.Name = "cmbPayrollYear";
            this.cmbPayrollYear.Size = new System.Drawing.Size(121, 24);
            this.cmbPayrollYear.TabIndex = 3;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Controls.Add(this.label13);
            this.panel4.Controls.Add(this.label12);
            this.panel4.Controls.Add(this.cmbMonth);
            this.panel4.Controls.Add(this.cmbYear);
            this.panel4.Location = new System.Drawing.Point(30, 46);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(298, 100);
            this.panel4.TabIndex = 7;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(150, 8);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(26, 16);
            this.label13.TabIndex = 5;
            this.label13.Text = "Рік";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(11, 8);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(50, 16);
            this.label12.TabIndex = 4;
            this.label12.Text = "Місяць";
            // 
            // cmbMonth
            // 
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Location = new System.Drawing.Point(11, 30);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(121, 24);
            this.cmbMonth.TabIndex = 2;
            // 
            // cmbYear
            // 
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Location = new System.Drawing.Point(153, 30);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(121, 24);
            this.cmbYear.TabIndex = 3;
            // 
            // btnClearTimesheet
            // 
            this.btnClearTimesheet.BackColor = System.Drawing.Color.LightGray;
            this.btnClearTimesheet.FlatAppearance.BorderSize = 0;
            this.btnClearTimesheet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearTimesheet.Location = new System.Drawing.Point(811, 485);
            this.btnClearTimesheet.Name = "btnClearTimesheet";
            this.btnClearTimesheet.Size = new System.Drawing.Size(183, 30);
            this.btnClearTimesheet.TabIndex = 6;
            this.btnClearTimesheet.Text = "Очистити";
            this.btnClearTimesheet.UseVisualStyleBackColor = false;
            this.btnClearTimesheet.Click += new System.EventHandler(this.btnClearTimesheet_Click);
            // 
            // btnSaveTimesheet
            // 
            this.btnSaveTimesheet.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnSaveTimesheet.FlatAppearance.BorderSize = 0;
            this.btnSaveTimesheet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveTimesheet.Location = new System.Drawing.Point(605, 485);
            this.btnSaveTimesheet.Name = "btnSaveTimesheet";
            this.btnSaveTimesheet.Size = new System.Drawing.Size(183, 30);
            this.btnSaveTimesheet.TabIndex = 5;
            this.btnSaveTimesheet.Text = "Зберегти табель";
            this.btnSaveTimesheet.UseVisualStyleBackColor = false;
            this.btnSaveTimesheet.Click += new System.EventHandler(this.btnSaveTimesheet_Click);
            // 
            // btnAutoFill
            // 
            this.btnAutoFill.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAutoFill.FlatAppearance.BorderSize = 0;
            this.btnAutoFill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAutoFill.Location = new System.Drawing.Point(27, 485);
            this.btnAutoFill.Name = "btnAutoFill";
            this.btnAutoFill.Size = new System.Drawing.Size(183, 30);
            this.btnAutoFill.TabIndex = 4;
            this.btnAutoFill.Text = "Автозаповнення";
            this.btnAutoFill.UseVisualStyleBackColor = false;
            this.btnAutoFill.Click += new System.EventHandler(this.btnAutoFill_Click);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.Controls.Add(this.label11);
            this.panel5.Controls.Add(this.dgvTimesheet);
            this.panel5.Location = new System.Drawing.Point(32, 163);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(829, 269);
            this.panel5.TabIndex = 1;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(13, 10);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(134, 16);
            this.label11.TabIndex = 5;
            this.label11.Text = "Табель обліку часу";
            // 
            // dgvTimesheet
            // 
            this.dgvTimesheet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTimesheet.Location = new System.Drawing.Point(10, 32);
            this.dgvTimesheet.Name = "dgvTimesheet";
            this.dgvTimesheet.RowHeadersWidth = 51;
            this.dgvTimesheet.RowTemplate.Height = 24;
            this.dgvTimesheet.Size = new System.Drawing.Size(809, 224);
            this.dgvTimesheet.TabIndex = 4;
            this.dgvTimesheet.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTimesheet_CellEndEdit);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(895, 580);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(138, 36);
            this.btnDelete.TabIndex = 22;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1082, 653);
            this.Controls.Add(this.panelPayroll);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.panelTimesheet);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnAddPhoto);
            this.Controls.Add(this.picPhoto);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panelTopNav);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HR & Payroll Pro";
            this.panelTopNav.ResumeLayout(false);
            this.panelTopNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelTimesheet.ResumeLayout(false);
            this.panelPayroll.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).EndInit();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimesheet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelTopNav;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnTabPayroll;
        private System.Windows.Forms.Button btnTabTimesheet;
        private System.Windows.Forms.Button btnTabEmployees;
        private System.Windows.Forms.Panel panelEmployees;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.Button btnAddPhoto;
        private System.Windows.Forms.TextBox txtNamePosition;
        private System.Windows.Forms.TextBox txtRate;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBirthDate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelTimesheet;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button btnClearTimesheet;
        private System.Windows.Forms.Button btnSaveTimesheet;
        private System.Windows.Forms.Button btnAutoFill;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.DataGridView dgvTimesheet;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panelPayroll;
        private System.Windows.Forms.Button btnSavePayroll;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label lblTotalToPay;
        private System.Windows.Forms.Label lblTotalDeducted;
        private System.Windows.Forms.Label lblTotalAccrued;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.DataGridView dgvPayroll;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button btnCalculatePayroll;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cmbPayrollMonth;
        private System.Windows.Forms.ComboBox cmbPayrollYear;
        private System.Windows.Forms.Button btnDelete;
    }
}

