using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace HR_Payroll_Pro
{
    public partial class MainForm : Form
    {
        private List<Employee> employeesList = new List<Employee>();
        private int selectedEmployeeId = -1;
        private string currentPhotoPath = "";

        private List<TimesheetRecord> timesheetList = new List<TimesheetRecord>();
        private List<PayrollRecord> payrollList = new List<PayrollRecord>();

        // Конструктор головної форми: початкове налаштування таблиць, списків та інтерфейсу
        public MainForm()
        {
            InitializeComponent();

            SetupEmployeesGrid();
            SetupTimesheetGrid();
            SetupPayrollGrid();

            FillMonthAndYearCombos();
            LoadEmployeesFromDb();
            ApplyModernDesign();

            btnTabEmployees_Click(btnTabEmployees, EventArgs.Empty);
        }

        // Метод підсвічування активної кнопки верхнього меню
        private void HighlightActiveTabButton(Button activeButton)
        {
            Color normalColor = Color.FromArgb(30, 50, 130);
            Color activeColor = Color.FromArgb(20, 30, 90);

            btnTabEmployees.BackColor = normalColor;
            btnTabTimesheet.BackColor = normalColor;
            btnTabPayroll.BackColor = normalColor;

            activeButton.BackColor = activeColor;
        }

        // Кнопка переходу на вкладку "Працівники"
        private void btnTabEmployees_Click(object sender, EventArgs e)
        {
            HighlightActiveTabButton(btnTabEmployees);

            label1.Visible = true;
            panelEmployees.Visible = true;
            panel1.Visible = true;
            panel2.Visible = true;
            panel3.Visible = true;
            picPhoto.Visible = true;
            btnAddPhoto.Visible = true;
            btnSave.Visible = true;
            btnEdit.Visible = true;
            btnCancel.Visible = true;
            btnDelete.Visible = true;


            panelTimesheet.Visible = false;
            panelPayroll.Visible = false;
        }

        // Кнопка переходу на вкладку "Табель & Відпустки"
        private void btnTabTimesheet_Click(object sender, EventArgs e)
        {
            HighlightActiveTabButton(btnTabTimesheet);

            label1.Visible = false;
            panelEmployees.Visible = false;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            picPhoto.Visible = false;
            btnAddPhoto.Visible = false;
            btnSave.Visible = false;
            btnEdit.Visible = false;
            btnCancel.Visible = false;
            btnDelete.Visible = false;

            panelTimesheet.Visible = true;
            panelPayroll.Visible = false;
        }

        // Кнопка переходу на вкладку "Розрахунок"
        private void btnTabPayroll_Click(object sender, EventArgs e)
        {
            HighlightActiveTabButton(btnTabPayroll);

            label1.Visible = false;
            panelEmployees.Visible = false;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            picPhoto.Visible = false;
            btnAddPhoto.Visible = false;
            btnSave.Visible = false;
            btnEdit.Visible = false;
            btnCancel.Visible = false;
            btnDelete.Visible = false;

            panelTimesheet.Visible = false;
            panelPayroll.Visible = true;
            panelPayroll.BringToFront();
        }

        // Метод заповнення випадаючих списків місяців та років на вкладках табеля і розрахунку
        private void FillMonthAndYearCombos()
        {
            string[] months = {
                "Січень", "Лютий", "Березень", "Квітень", "Травень", "Червень",
                "Липень", "Серпень", "Вересень", "Жовтень", "Листопад", "Грудень"
            };
            string[] years = { "2024", "2025", "2026", "2027", "2028", "2029", "2030" };

            cmbMonth.Items.Clear();
            cmbMonth.Items.AddRange(months);
            cmbYear.Items.Clear();
            cmbYear.Items.AddRange(years);
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;
            cmbYear.SelectedItem = DateTime.Now.Year.ToString();

            cmbPayrollMonth.Items.Clear();
            cmbPayrollMonth.Items.AddRange(months);
            cmbPayrollYear.Items.Clear();
            cmbPayrollYear.Items.AddRange(years);
            cmbPayrollMonth.SelectedIndex = DateTime.Now.Month - 1;
            cmbPayrollYear.SelectedItem = DateTime.Now.Year.ToString();
        }

        // ВКЛАДКА 1: ОБЛІК ПРАЦІВНИКІВ
        // Метод налаштування колонок таблиці працівників
        private void SetupEmployeesGrid()
        {
            dgvEmployees.Columns.Clear();
            dgvEmployees.Columns.Add("colEmpId", "Код ID");
            dgvEmployees.Columns.Add("colEmpName", "ПІБ");
            dgvEmployees.Columns.Add("colEmpPosition", "Посада");

            dgvEmployees.Columns["colEmpId"].Width = 70;
            dgvEmployees.Columns["colEmpName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvEmployees.Columns["colEmpPosition"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        // Метод завантаження списку працівників із бази даних MySQL
        private void LoadEmployeesFromDb()
        {
            try
            {
                employeesList = DatabaseHelper.GetAllEmployees();
                RefreshEmployeesGrid(employeesList);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося підключитися до MySQL (перевірте XAMPP):\n" + ex.Message,
                    "Помилка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод оновлення рядків у таблиці працівників
        private void RefreshEmployeesGrid(List<Employee> list)
        {
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.ReadOnly = true;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Rows.Clear();

            foreach (var emp in list)
            {
                dgvEmployees.Rows.Add(emp.Id, emp.FullName, emp.Position);
            }
        }

        // Метод очищення полів картки працівника
        private void ClearEmployeeFields()
        {
            selectedEmployeeId = -1;
            currentPhotoPath = "";
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtBirthDate.Clear();
            txtNamePosition.Clear();
            txtRate.Clear();
            dtpHireDate.Value = DateTime.Now;
            picPhoto.Image = null;
            dgvEmployees.ClearSelection();
        }

        // Кнопка "Додати фото" на вкладці працівників
        private void btnAddPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Зображення (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentPhotoPath = ofd.FileName;
                    picPhoto.Image = Image.FromFile(currentPhotoPath);
                    picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        // Кнопка "Очистити" (очищення форми на вкладці працівників)
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearEmployeeFields();
        }

        // Кнопка "Додати" (додавання нового працівника до бази даних)
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId != -1)
            {
                MessageBox.Show("Ви переглядаєте картку наявного працівника. Натисніть «Оновити» або спочатку «Очистити» для створення нового!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtNamePosition.Text))
            {
                MessageBox.Show("Заповніть хоча б ПІБ та Посаду!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtRate.Text, out decimal rate) || rate < 0)
            {
                MessageBox.Show("Введіть коректну суму ставки!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Employee newEmp = new Employee
                {
                    FullName = txtFullName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    BirthDate = txtBirthDate.Text.Trim(),
                    Position = txtNamePosition.Text.Trim(),
                    Rate = rate,
                    HireDate = dtpHireDate.Value.Date,
                    PhotoPath = currentPhotoPath
                };

                newEmp.Id = DatabaseHelper.AddEmployee(newEmp);
                employeesList.Add(newEmp);

                RefreshEmployeesGrid(employeesList);
                ClearEmployeeFields();
                MessageBox.Show("Працівника додано в базу даних!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження в БД:\n" + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Оновити" (оновлення даних обраного працівника у БД)
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("Спочатку оберіть працівника зі списку!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var emp = employeesList.FirstOrDefault(x => x.Id == selectedEmployeeId);
            if (emp != null)
            {
                if (!decimal.TryParse(txtRate.Text, out decimal rate) || rate < 0)
                {
                    MessageBox.Show("Введіть коректну суму ставки!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                emp.FullName = txtFullName.Text.Trim();
                emp.Email = txtEmail.Text.Trim();
                emp.Phone = txtPhone.Text.Trim();
                emp.BirthDate = txtBirthDate.Text.Trim();
                emp.Position = txtNamePosition.Text.Trim();
                emp.Rate = rate;
                emp.HireDate = dtpHireDate.Value;
                emp.PhotoPath = currentPhotoPath;

                DatabaseHelper.UpdateEmployee(emp);
                RefreshEmployeesGrid(employeesList);
                MessageBox.Show("Дані працівника оновлено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Кнопка "Видалити" (видалення даних обраного працівника у БД)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("Спочатку оберіть працівника зі списку!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var emp = employeesList.FirstOrDefault(x => x.Id == selectedEmployeeId);
            if (emp != null)
            {
                var confirm = MessageBox.Show(
                    $"Ви дійсно хочете видалити працівника «{emp.FullName}»?",
                    "Підтвердження видалення",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        DatabaseHelper.DeleteEmployee(emp.Id);
                        employeesList.Remove(emp);
                        RefreshEmployeesGrid(employeesList);
                        ClearEmployeeFields();
                        MessageBox.Show("Працівника видалено з бази даних!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка при видаленні:\n" + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Поле пошуку працівників за ПІБ, посадою або кодом ID
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim().ToLower();
            var filtered = employeesList.Where(emp =>
                emp.FullName.ToLower().Contains(query) ||
                emp.Position.ToLower().Contains(query) ||
                emp.Id.ToString().Contains(query)
            ).ToList();

            RefreshEmployeesGrid(filtered);
        }

        // Подія вибору рядка у таблиці працівників для заповнення полів картки
        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvEmployees.Rows[e.RowIndex].Cells["colEmpId"].Value);
            var emp = employeesList.FirstOrDefault(x => x.Id == id);

            if (emp != null)
            {
                selectedEmployeeId = emp.Id;
                txtFullName.Text = emp.FullName;
                txtEmail.Text = emp.Email;
                txtPhone.Text = emp.Phone;
                txtBirthDate.Text = emp.BirthDate;
                txtNamePosition.Text = emp.Position;
                txtRate.Text = emp.Rate.ToString();
                dtpHireDate.Value = emp.HireDate;
                currentPhotoPath = emp.PhotoPath;

                if (!string.IsNullOrEmpty(emp.PhotoPath) && System.IO.File.Exists(emp.PhotoPath))
                {
                    picPhoto.Image = Image.FromFile(emp.PhotoPath);
                    picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    picPhoto.Image = null;
                }
            }
        }

        // ВКЛАДКА 2: ТАБЕЛЬ ОБЛІКУ РОБОЧОГО ЧАСУ ТА ВІДПУСТОК
        // Метод налаштування колонок таблиці табеля
        private void SetupTimesheetGrid()
        {
            dgvTimesheet.Columns.Clear();
            dgvTimesheet.Columns.Add("colId", "Код ID");
            dgvTimesheet.Columns.Add("colName", "ПІБ працівника");
            dgvTimesheet.Columns.Add("colPosition", "Посада");
            dgvTimesheet.Columns.Add("colNorm", "Норма");
            dgvTimesheet.Columns.Add("colWorked", "Відпрацьовано");
            dgvTimesheet.Columns.Add("colSick", "Лікарняні");
            dgvTimesheet.Columns.Add("colVacation", "Відпустка");
            dgvTimesheet.Columns.Add("colAbsence", "Прогули");

            dgvTimesheet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTimesheet.AllowUserToAddRows = false;

            dgvTimesheet.Columns["colId"].ReadOnly = true;
            dgvTimesheet.Columns["colName"].ReadOnly = true;
            dgvTimesheet.Columns["colPosition"].ReadOnly = true;
            dgvTimesheet.Columns["colWorked"].ReadOnly = true;

            // Підсвічені комірки, які доступні для редагування
            dgvTimesheet.EditMode = DataGridViewEditMode.EditOnEnter;
            Color editableColor = Color.FromArgb(255, 253, 235);
            dgvTimesheet.Columns["colSick"].DefaultCellStyle.BackColor = editableColor;
            dgvTimesheet.Columns["colVacation"].DefaultCellStyle.BackColor = editableColor;
            dgvTimesheet.Columns["colAbsence"].DefaultCellStyle.BackColor = editableColor;
        }

        // Метод розрахунку кількості робочих днів у місяці без субот та неділь
        private int GetWorkingDaysInMonth(int year, int month)
        {
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int workingDays = 0;

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = new DateTime(year, month, day);
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    workingDays++;
                }
            }
            return workingDays;
        }

        // Кнопка "Автозаповнення" на вкладці табеля
        private void btnAutoFill_Click(object sender, EventArgs e)
        {
            if (employeesList.Count == 0)
            {
                MessageBox.Show("Список працівників порожній!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int month = cmbMonth.SelectedIndex + 1;
            int year = int.Parse(cmbYear.SelectedItem.ToString());
            int normDays = GetWorkingDaysInMonth(year, month);

            dgvTimesheet.Rows.Clear();
            var savedFromDb = DatabaseHelper.GetTimesheetByPeriod(month, year);

            foreach (var emp in employeesList)
            {
                var existing = savedFromDb.FirstOrDefault(t => t.EmployeeId == emp.Id);

                if (existing != null)
                {
                    dgvTimesheet.Rows.Add(
                        existing.EmployeeId, existing.FullName, existing.Position,
                        existing.NormDays, existing.WorkedDays,
                        existing.SickDays, existing.VacationDays, existing.AbsenceDays
                    );
                }
                else
                {
                    dgvTimesheet.Rows.Add(
                        emp.Id, emp.FullName, emp.Position,
                        normDays, normDays, 0, 0, 0
                    );
                }
            }
        }

        // Кнопка "Зберегти табель" у базу даних
        private void btnSaveTimesheet_Click(object sender, EventArgs e)
        {
            if (dgvTimesheet.Rows.Count == 0)
            {
                MessageBox.Show("Таблиця табеля порожня! Натисніть «Автозаповнення».", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int month = cmbMonth.SelectedIndex + 1;
            int year = int.Parse(cmbYear.SelectedItem.ToString());

            timesheetList.RemoveAll(t => t.Month == month && t.Year == year);

            foreach (DataGridViewRow row in dgvTimesheet.Rows)
            {
                timesheetList.Add(new TimesheetRecord
                {
                    EmployeeId = Convert.ToInt32(row.Cells["colId"].Value),
                    FullName = row.Cells["colName"].Value.ToString(),
                    Position = row.Cells["colPosition"].Value.ToString(),
                    Month = month,
                    Year = year,
                    NormDays = ParseCellInt(row.Cells["colNorm"]),
                    WorkedDays = ParseCellInt(row.Cells["colWorked"]),
                    SickDays = ParseCellInt(row.Cells["colSick"]),
                    VacationDays = ParseCellInt(row.Cells["colVacation"]),
                    AbsenceDays = ParseCellInt(row.Cells["colAbsence"])
                });
            }

            var currentPeriodRecords = timesheetList.Where(t => t.Month == month && t.Year == year).ToList();
            DatabaseHelper.SaveTimesheetRecords(currentPeriodRecords, month, year);

            MessageBox.Show($"Табель за {cmbMonth.SelectedItem} {year} року збережено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Кнопка "Очистити" на вкладці табеля
        private void btnClearTimesheet_Click(object sender, EventArgs e)
        {
            dgvTimesheet.Rows.Clear();
        }

        // Подія перерахунку відпрацьованих днів після редагування лікарняних, відпустки або прогулів
        private void dgvTimesheet_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvTimesheet.Rows[e.RowIndex];
            int norm = ParseCellInt(row.Cells["colNorm"]);
            int sick = ParseCellInt(row.Cells["colSick"]);
            int vacation = ParseCellInt(row.Cells["colVacation"]);
            int absence = ParseCellInt(row.Cells["colAbsence"]);

            int worked = norm - (sick + vacation + absence);
            if (worked < 0)
            {
                MessageBox.Show("Сума пропусків перевищує норму днів!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                worked = 0;
            }

            row.Cells["colWorked"].Value = worked;
        }

        // Допоміжний метод безпечного перетворення значення комірки таблиці у ціле число
        private int ParseCellInt(DataGridViewCell cell)
        {
            if (cell.Value != null && int.TryParse(cell.Value.ToString(), out int result) && result >= 0)
            {
                cell.Value = result;
                return result;
            }
            cell.Value = 0;
            return 0;
        }

        // ВКЛАДКА 3: РОЗРАХУНОК ЗАРОБІТНОЇ ПЛАТИ ТА ЕКСПОРТ В EXCEL
        // Метод налаштування колонок розрахункової відомості
        private void SetupPayrollGrid()
        {
            dgvPayroll.Columns.Clear();
            dgvPayroll.Columns.Add("colPayId", "ID");
            dgvPayroll.Columns.Add("colPayName", "ПІБ");
            dgvPayroll.Columns.Add("colSalary", "Оклад");
            dgvPayroll.Columns.Add("colBonus", "Премія");
            dgvPayroll.Columns.Add("colAccrued", "Нараховано");
            dgvPayroll.Columns.Add("colTax", "ПДФО (18%)");
            dgvPayroll.Columns.Add("colToPay", "До виплати");

            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayroll.AllowUserToAddRows = false;
            dgvPayroll.EditMode = DataGridViewEditMode.EditOnEnter;

            dgvPayroll.Columns["colPayId"].ReadOnly = true;
            dgvPayroll.Columns["colPayName"].ReadOnly = true;
            dgvPayroll.Columns["colSalary"].ReadOnly = true;
            dgvPayroll.Columns["colAccrued"].ReadOnly = true;
            dgvPayroll.Columns["colTax"].ReadOnly = true;
            dgvPayroll.Columns["colToPay"].ReadOnly = true;
            dgvPayroll.Columns["colBonus"].DefaultCellStyle.BackColor = Color.FromArgb(255, 253, 235);
        }

        // Кнопка "Розрахувати" на вкладці розрахунку зарплати
        private void btnCalculatePayroll_Click(object sender, EventArgs e)
        {
            if (employeesList.Count == 0)
            {
                MessageBox.Show("Список працівників порожній!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int month = cmbPayrollMonth.SelectedIndex + 1;
            int year = int.Parse(cmbPayrollYear.SelectedItem.ToString());
            int defaultNorm = GetWorkingDaysInMonth(year, month);

            payrollList.Clear();
            dgvPayroll.Rows.Clear();

            var savedTimesheet = DatabaseHelper.GetTimesheetByPeriod(month, year);

            foreach (var emp in employeesList)
            {
                var ts = savedTimesheet.FirstOrDefault(t => t.EmployeeId == emp.Id);

                int normDays = ts != null ? ts.NormDays : defaultNorm;
                int workedDays = ts != null ? ts.WorkedDays : defaultNorm;
                int absenceDays = ts != null ? ts.AbsenceDays : 0;

                // Пропорційний оклад за відпрацьовані дні
                decimal accruedBase = normDays > 0 ? Math.Round(emp.Rate * workedDays / normDays, 2) : 0;

                // Премія 10% нараховується за відсутності прогулів
                decimal bonus = (absenceDays == 0 && workedDays > 0) ? Math.Round(accruedBase * 0.10m, 2) : 0;

                decimal totalAccrued = accruedBase + bonus;
                decimal tax = Math.Round(totalAccrued * 0.18m, 2);
                decimal netPay = totalAccrued - tax;

                var record = new PayrollRecord
                {
                    EmployeeId = emp.Id,
                    FullName = emp.FullName,
                    BaseRate = emp.Rate,
                    AccruedBase = accruedBase,
                    Bonus = bonus,
                    TotalAccrued = totalAccrued,
                    Tax = tax,
                    NetPay = netPay
                };

                payrollList.Add(record);

                dgvPayroll.Rows.Add(
                    record.EmployeeId,
                    record.FullName,
                    record.BaseRate.ToString("F2"),
                    record.Bonus.ToString("F2"),
                    record.TotalAccrued.ToString("F2"),
                    record.Tax.ToString("F2"),
                    record.NetPay.ToString("F2")
                );
            }

            UpdatePayrollSummary();
        }

        // Кнопка "Зберегти відомість" у базу даних
        private void btnSavePayroll_Click(object sender, EventArgs e)
        {
            if (payrollList.Count == 0)
            {
                MessageBox.Show("Спочатку натисніть «Розрахувати»!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int month = cmbPayrollMonth.SelectedIndex + 1;
            int year = int.Parse(cmbPayrollYear.SelectedItem.ToString());
            DatabaseHelper.SavePayrollRecords(payrollList, month, year);

            MessageBox.Show($"Розрахункову відомість за {cmbPayrollMonth.SelectedItem} {cmbPayrollYear.SelectedItem} року збережено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Подія перерахунку податку та суми до виплати при ручній зміні премії в таблиці
        private void dgvPayroll_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgvPayroll.Columns["colBonus"].Index) return;

            var row = dgvPayroll.Rows[e.RowIndex];
            int empId = Convert.ToInt32(row.Cells["colPayId"].Value);
            var record = payrollList.FirstOrDefault(p => p.EmployeeId == empId);

            if (record != null)
            {
                string rawVal = row.Cells["colBonus"].Value?.ToString().Replace(',', '.') ?? "0";
                if (!decimal.TryParse(rawVal, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal newBonus) || newBonus < 0)
                {
                    newBonus = 0;
                }

                record.Bonus = Math.Round(newBonus, 2);
                record.TotalAccrued = record.AccruedBase + record.Bonus;
                record.Tax = Math.Round(record.TotalAccrued * 0.18m, 2);
                record.NetPay = record.TotalAccrued - record.Tax;

                row.Cells["colBonus"].Value = record.Bonus.ToString("F2");
                row.Cells["colAccrued"].Value = record.TotalAccrued.ToString("F2");
                row.Cells["colTax"].Value = record.Tax.ToString("F2");
                row.Cells["colToPay"].Value = record.NetPay.ToString("F2");

                UpdatePayrollSummary();
            }
        }

        // Метод оновлення підсумкових показників у блоці "Зведення"
        private void UpdatePayrollSummary()
        {
            decimal sumAccrued = payrollList.Sum(p => p.TotalAccrued);
            decimal sumTax = payrollList.Sum(p => p.Tax);
            decimal sumToPay = payrollList.Sum(p => p.NetPay);

            lblTotalAccrued.Text = $"Всього нараховано:{Environment.NewLine}{sumAccrued:N2} грн";
            lblTotalDeducted.Text = $"Всього утримано:{Environment.NewLine}{sumTax:N2} грн";
            lblTotalToPay.Text = $"До виплати:{Environment.NewLine}{sumToPay:N2} грн";
        }

        // Кнопка "Експорт в Excel" (формування звіту у форматі .xlsx)
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvPayroll.Rows.Count == 0)
            {
                MessageBox.Show("Таблиця розрахунків порожня! Спочатку натисніть «Розрахувати».", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string monthName = cmbPayrollMonth.SelectedItem.ToString();
            string yearName = cmbPayrollYear.SelectedItem.ToString();

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = $"Розрахункова_відомість_{monthName}_{yearName}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("Відомість");

                            // Заголовок документа
                            ws.Cell(1, 1).Value = $"РОЗРАХУНКОВА ВІДОМІСТЬ ЗА {monthName.ToUpper()} {yearName} РОКУ";
                            ws.Range(1, 1, 1, 7).Merge();
                            ws.Cell(1, 1).Style.Font.Bold = true;
                            ws.Cell(1, 1).Style.Font.FontSize = 14;
                            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                            ws.Cell(2, 1).Value = $"Дата формування: {DateTime.Now:dd.MM.yyyy HH:mm}";
                            ws.Range(2, 1, 2, 7).Merge();
                            ws.Cell(2, 1).Style.Font.Italic = true;
                            ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                            // Шапка таблиці
                            string[] headers = { "Код ID", "ПІБ працівника", "Оклад (грн)", "Премія (грн)", "Нараховано (грн)", "ПДФО 18% (грн)", "До виплати (грн)" };
                            for (int col = 0; col < headers.Length; col++)
                            {
                                var cell = ws.Cell(4, col + 1);
                                cell.Value = headers[col];
                                cell.Style.Font.Bold = true;
                                cell.Style.Font.FontColor = XLColor.White;
                                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 50, 130);
                                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            }

                            // Заповнення рядків відомості
                            int currentRow = 5;
                            foreach (var rec in payrollList)
                            {
                                ws.Cell(currentRow, 1).Value = rec.EmployeeId;
                                ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                ws.Cell(currentRow, 2).Value = rec.FullName;

                                ws.Cell(currentRow, 3).Value = rec.BaseRate;
                                ws.Cell(currentRow, 4).Value = rec.Bonus;
                                ws.Cell(currentRow, 5).Value = rec.TotalAccrued;
                                ws.Cell(currentRow, 6).Value = rec.Tax;
                                ws.Cell(currentRow, 7).Value = rec.NetPay;

                                for (int c = 3; c <= 7; c++)
                                {
                                    ws.Cell(currentRow, c).Style.NumberFormat.Format = "#,##0.00";
                                }

                                ws.Range(currentRow, 1, currentRow, 7).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                                ws.Range(currentRow, 1, currentRow, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                                currentRow++;
                            }

                            // Підсумковий рядок
                            ws.Cell(currentRow, 1).Value = "РАЗОМ:";
                            ws.Range(currentRow, 1, currentRow, 2).Merge();
                            ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                            ws.Cell(currentRow, 3).Value = payrollList.Sum(x => x.BaseRate);
                            ws.Cell(currentRow, 4).Value = payrollList.Sum(x => x.Bonus);
                            ws.Cell(currentRow, 5).Value = payrollList.Sum(x => x.TotalAccrued);
                            ws.Cell(currentRow, 6).Value = payrollList.Sum(x => x.Tax);
                            ws.Cell(currentRow, 7).Value = payrollList.Sum(x => x.NetPay);

                            var totalRange = ws.Range(currentRow, 1, currentRow, 7);
                            totalRange.Style.Font.Bold = true;
                            totalRange.Style.Fill.BackgroundColor = XLColor.FromArgb(235, 240, 250);
                            totalRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
                            totalRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                            for (int c = 3; c <= 7; c++)
                            {
                                ws.Cell(currentRow, c).Style.NumberFormat.Format = "#,##0.00";
                            }

                            ws.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Розрахункову відомість експортовано у файл Excel (.xlsx)!", "Експорт завершено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка при створенні Excel-файлу:\n" + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ПРОГРАМНА СТИЛІЗАЦІЯ ІНТЕРФЕЙСУ КОРИСТУВАЧА
        // Метод застосування сучасної кольорової палітри та стилів кнопок форми
        private void ApplyModernDesign()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            StyleControlsRecursive(this);

            StylePrimaryButton(btnSave, Color.FromArgb(37, 99, 235));
            StylePrimaryButton(btnEdit, Color.FromArgb(22, 163, 74));
            StylePrimaryButton(btnDelete, Color.FromArgb(220, 38, 38));
            StylePrimaryButton(btnSaveTimesheet, Color.FromArgb(22, 163, 74));
            StylePrimaryButton(btnCalculatePayroll, Color.FromArgb(37, 99, 235));
            StylePrimaryButton(btnSavePayroll, Color.FromArgb(22, 163, 74));
            StylePrimaryButton(btnExportExcel, Color.FromArgb(15, 118, 110));

            if (dgvTimesheet.Columns.Contains("colWorked"))
                dgvTimesheet.Columns["colWorked"].Width = 115;
            if (dgvTimesheet.Columns.Contains("colName"))
                dgvTimesheet.Columns["colName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        // Метод стилізації акцентних кнопок дій
        private void StylePrimaryButton(Button btn, Color bgColor)
        {
            if (btn == null) return;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = bgColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        // Рекурсивний метод оформлення панелей, текстових полів, рамок фото та таблиць
        private void StyleControlsRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // Фонові панелі та картки
                if (c is Panel || c is GroupBox)
                {
                    if (c.BackColor.R > 100)
                    {
                        c.BackColor = (c.Parent == this)
                            ? Color.FromArgb(241, 245, 249)
                            : Color.White;
                    }
                }

                // Текстові поля
                if (c is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.BackColor = Color.FromArgb(248, 250, 252);
                    txt.Font = new Font("Segoe UI", 10F);
                }

                // Випадаючі списки
                if (c is ComboBox cmb)
                {
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.BackColor = Color.White;
                }

                // Рамка для фото з іконкою камери за замовчуванням
                if (c is PictureBox pb)
                {
                    pb.BackColor = Color.FromArgb(241, 245, 249);
                    pb.BorderStyle = BorderStyle.FixedSingle;
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Paint += (s, e) =>
                    {
                        if (pb.Image != null) return;

                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        int d = 72;
                        int x = (pb.Width - d) / 2;
                        int y = (pb.Height - d) / 2;

                        using (Brush circleBrush = new SolidBrush(Color.FromArgb(51, 51, 51)))
                            e.Graphics.FillEllipse(circleBrush, x, y, d, d);

                        using (Brush camBrush = new SolidBrush(Color.FromArgb(140, 140, 140)))
                        {
                            e.Graphics.FillRectangle(camBrush, x + 18, y + 26, 36, 24);
                            e.Graphics.FillRectangle(camBrush, x + 28, y + 21, 16, 6);
                        }

                        using (Pen lensPen = new Pen(Color.FromArgb(51, 51, 51), 3))
                            e.Graphics.DrawEllipse(lensPen, x + 29, y + 31, 14, 14);
                    };
                }

                // Стандартні кнопки
                if (c is Button btn && btn.Parent != null && btn.Parent.BackColor.R > 100)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = Color.FromArgb(226, 232, 240);
                    btn.ForeColor = Color.FromArgb(30, 41, 59);
                    btn.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                }

                // Оформлення таблиць DataGridView
                if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.FromArgb(248, 250, 252);
                    dgv.BorderStyle = BorderStyle.FixedSingle;
                    dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    dgv.GridColor = Color.FromArgb(226, 232, 240);
                    dgv.RowHeadersVisible = false;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.RowTemplate.Height = 32;

                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                    dgv.ColumnHeadersHeight = 36;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 242, 246);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
                    dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
                }

                if (c.HasChildren)
                {
                    StyleControlsRecursive(c);
                }
            }
        }

    }
}