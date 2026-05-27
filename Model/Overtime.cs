using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhLuong.Model
{
    internal class Overtime
    {
        public int OvertimeID { get; set; }

        public int EmployeeID { get; set; }

        public DateTime OvertimeDate { get; set; }

        public double Hours { get; set; }

        public int HourlyRate { get; set; }
    }
}
