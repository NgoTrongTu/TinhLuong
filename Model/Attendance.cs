using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhLuong.Model
{
    internal class Attendance
    {
        public int AttendanceID { get; set; }

        public int EmployeeID { get; set; }

        public DateTime AttendanceDate { get; set; }

        public string Status { get; set; }

        public string Note { get; set; }
    }
}
