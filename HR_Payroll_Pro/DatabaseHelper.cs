using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Payroll_Pro
{
    public static class DatabaseHelper
    {
        // Стандартний рядок підключення для XAMPP (користувач root, без пароля)
        private static readonly string connectionString = "Server=localhost;Database=hr_payroll_db;Uid=root;Pwd=;Charset=utf8mb4;";

        // Вкладка 1. ПРАЦІВНИКИ 
        // Метод отримання повного списку працівників із бази даних
        public static List<Employee> GetAllEmployees()
        {
            var list = new List<Employee>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM employees ORDER BY id ASC";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Employee
                        {
                            Id = reader.GetInt32("id"),
                            FullName = reader.GetString("full_name"),
                            Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
                            Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
                            BirthDate = reader.IsDBNull(reader.GetOrdinal("birth_date")) ? "" : reader.GetString("birth_date"),
                            Position = reader.GetString("position"),
                            Rate = reader.GetDecimal("rate"),
                            HireDate = reader.GetDateTime("hire_date"),
                            PhotoPath = reader.IsDBNull(reader.GetOrdinal("photo_path")) ? "" : reader.GetString("photo_path")
                        });
                    }
                }
            }
            return list;
        }

        // Метод додавання нового працівника у БД та повернення його згенерованого ID
        public static int AddEmployee(Employee emp)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO employees (full_name, email, phone, birth_date, position, rate, hire_date, photo_path) 
                                 VALUES (@name, @email, @phone, @birth, @pos, @rate, @hire, @photo);
                                 SELECT LAST_INSERT_ID();";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", emp.FullName);
                    cmd.Parameters.AddWithValue("@email", emp.Email ?? "");
                    cmd.Parameters.AddWithValue("@phone", emp.Phone ?? "");
                    cmd.Parameters.AddWithValue("@birth", emp.BirthDate ?? "");
                    cmd.Parameters.AddWithValue("@pos", emp.Position);
                    cmd.Parameters.AddWithValue("@rate", emp.Rate);
                    cmd.Parameters.AddWithValue("@hire", emp.HireDate.Date);
                    cmd.Parameters.AddWithValue("@photo", emp.PhotoPath ?? "");

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // Метод оновлення даних існуючого працівника в базі даних за його ID
        public static void UpdateEmployee(Employee emp)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE employees 
                                 SET full_name=@name, email=@email, phone=@phone, birth_date=@birth, 
                                     position=@pos, rate=@rate, hire_date=@hire, photo_path=@photo 
                                 WHERE id=@id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", emp.Id);
                    cmd.Parameters.AddWithValue("@name", emp.FullName);
                    cmd.Parameters.AddWithValue("@email", emp.Email ?? "");
                    cmd.Parameters.AddWithValue("@phone", emp.Phone ?? "");
                    cmd.Parameters.AddWithValue("@birth", emp.BirthDate ?? "");
                    cmd.Parameters.AddWithValue("@pos", emp.Position);
                    cmd.Parameters.AddWithValue("@rate", emp.Rate);
                    cmd.Parameters.AddWithValue("@hire", emp.HireDate.Date);
                    cmd.Parameters.AddWithValue("@photo", emp.PhotoPath ?? "");

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Метод видалення працівника та пов'язаних із ним записів із бази даних
        public static void DeleteEmployee(int id)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                using (var cmdPay = new MySqlCommand("DELETE FROM payroll WHERE employee_id=@id", conn))
                {
                    cmdPay.Parameters.AddWithValue("@id", id);
                    cmdPay.ExecuteNonQuery();
                }

                using (var cmdTs = new MySqlCommand("DELETE FROM timesheet WHERE employee_id=@id", conn))
                {
                    cmdTs.Parameters.AddWithValue("@id", id);
                    cmdTs.ExecuteNonQuery();
                }

                using (var cmdEmp = new MySqlCommand("DELETE FROM employees WHERE id=@id", conn))
                {
                    cmdEmp.Parameters.AddWithValue("@id", id);
                    cmdEmp.ExecuteNonQuery();
                }
            }
        }

        // Вкладка 2. ТАБЕЛЬ ОБЛІКУ ЧАСУ 

        // Метод завантаження записів табеля з БД за вказаний місяць та рік
        public static List<TimesheetRecord> GetTimesheetByPeriod(int month, int year)
        {
            var list = new List<TimesheetRecord>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM timesheet WHERE month=@m AND year=@y";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@m", month);
                    cmd.Parameters.AddWithValue("@y", year);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new TimesheetRecord
                            {
                                EmployeeId = reader.GetInt32("employee_id"),
                                FullName = reader.GetString("full_name"),
                                Position = reader.GetString("position"),
                                Month = reader.GetInt32("month"),
                                Year = reader.GetInt32("year"),
                                NormDays = reader.GetInt32("norm_days"),
                                WorkedDays = reader.GetInt32("worked_days"),
                                SickDays = reader.GetInt32("sick_days"),
                                VacationDays = reader.GetInt32("vacation_days"),
                                AbsenceDays = reader.GetInt32("absence_days")
                            });
                        }
                    }
                }
            }
            return list;
        }

        // Метод збереження табеля обліку робочого часу за обраний місяць та рік
        public static void SaveTimesheetRecords(List<TimesheetRecord> records, int month, int year)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // Спочатку видаляємо старі записи за цей місяць/рік, щоб оновити актуальними
                using (var delCmd = new MySqlCommand("DELETE FROM timesheet WHERE month=@m AND year=@y", conn))
                {
                    delCmd.Parameters.AddWithValue("@m", month);
                    delCmd.Parameters.AddWithValue("@y", year);
                    delCmd.ExecuteNonQuery();
                }

                string insertQuery = @"INSERT INTO timesheet 
                                       (employee_id, full_name, position, month, year, norm_days, worked_days, sick_days, vacation_days, absence_days)
                                       VALUES (@empId, @name, @pos, @m, @y, @norm, @worked, @sick, @vac, @abs)";

                foreach (var r in records)
                {
                    using (var cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@empId", r.EmployeeId);
                        cmd.Parameters.AddWithValue("@name", r.FullName);
                        cmd.Parameters.AddWithValue("@pos", r.Position);
                        cmd.Parameters.AddWithValue("@m", r.Month);
                        cmd.Parameters.AddWithValue("@y", r.Year);
                        cmd.Parameters.AddWithValue("@norm", r.NormDays);
                        cmd.Parameters.AddWithValue("@worked", r.WorkedDays);
                        cmd.Parameters.AddWithValue("@sick", r.SickDays);
                        cmd.Parameters.AddWithValue("@vac", r.VacationDays);
                        cmd.Parameters.AddWithValue("@abs", r.AbsenceDays);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        // Вкладка 3. РОЗРАХУНКОВА ВІДОМІСТЬ 
        // Метод збереження розрахункової відомості заробітної плати у БД за місяць та рік
        public static void SavePayrollRecords(List<PayrollRecord> records, int month, int year)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                using (var delCmd = new MySqlCommand("DELETE FROM payroll WHERE month=@m AND year=@y", conn))
                {
                    delCmd.Parameters.AddWithValue("@m", month);
                    delCmd.Parameters.AddWithValue("@y", year);
                    delCmd.ExecuteNonQuery();
                }

                string insertQuery = @"INSERT INTO payroll 
                                       (employee_id, full_name, month, year, base_rate, accrued_base, bonus, total_accrued, tax, net_pay)
                                       VALUES (@empId, @name, @m, @y, @rate, @accBase, @bonus, @totAcc, @tax, @net)";

                foreach (var p in records)
                {
                    using (var cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@empId", p.EmployeeId);
                        cmd.Parameters.AddWithValue("@name", p.FullName);
                        cmd.Parameters.AddWithValue("@m", month);
                        cmd.Parameters.AddWithValue("@y", year);
                        cmd.Parameters.AddWithValue("@rate", p.BaseRate);
                        cmd.Parameters.AddWithValue("@accBase", p.AccruedBase);
                        cmd.Parameters.AddWithValue("@bonus", p.Bonus);
                        cmd.Parameters.AddWithValue("@totAcc", p.TotalAccrued);
                        cmd.Parameters.AddWithValue("@tax", p.Tax);
                        cmd.Parameters.AddWithValue("@net", p.NetPay);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}

