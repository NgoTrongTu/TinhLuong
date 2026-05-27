using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhLuong.Model
{
    internal class Employee
    {
        public int EmployeeID { get; set; }

        public string FullName { get; set; }

        public string CCCD { get; set; }

        public string Gender { get; set; }

        public DateTime BirthDate { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public int PositionID { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
