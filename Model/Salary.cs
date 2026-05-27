using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhLuong.Model
{
    internal class Salary
    {
        public int SalaryID { get; set; }

        public int EmployeeID { get; set; }

        public int SalaryMonth { get; set; }

        public int SalaryYear { get; set; }

        public int BaseSalary { get; set; }

        public int TotalBonus { get; set; }

        public int TotalOvertime { get; set; }

        public int LatePenalty { get; set; }

        public int TotalSalary { get; set; }

        public DateTime CreatedDate { get; set; }

        public string FullName { get; set; }

        public string CCCD { get; set; }

        public string PositionName { get; set; }
    }
}
