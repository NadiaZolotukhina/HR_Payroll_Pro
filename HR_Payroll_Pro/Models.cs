using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Payroll_Pro
{
    // 1. Модель працівника (для 1-ї вкладки)
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string BirthDate { get; set; }
        public string Position { get; set; }
        public decimal Rate { get; set; }
        public DateTime HireDate { get; set; }
        public string PhotoPath { get; set; }
    }

    // 2. Модель запису в табелі (для 2-ї вкладки)
    public class TimesheetRecord
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int NormDays { get; set; }
        public int WorkedDays { get; set; }
        public int SickDays { get; set; }
        public int VacationDays { get; set; }
        public int AbsenceDays { get; set; }
    }

    // 3. Модель рядка зарплатної відомості (для 3-ї вкладки)
    public class PayrollRecord
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public decimal BaseRate { get; set; }
        public decimal AccruedBase { get; set; }
        public decimal Bonus { get; set; }
        public decimal TotalAccrued { get; set; }
        public decimal Tax { get; set; }
        public decimal NetPay { get; set; }
    }
}
