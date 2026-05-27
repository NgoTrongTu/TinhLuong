using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhLuong.Model
{
    internal class EmployeeBonus
    {
        public int EmployeeBonusID { get; set; }

        public int EmployeeID { get; set; }

        public int BonusID { get; set; }

        public DateTime BonusDate { get; set; }

        public string Note { get; set; }
    }
}
