using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhLuong.BLL
{
    internal class Employee
    {
        private DAL.Employee dal = new DAL.Employee();

        public List<Model.Employee> GetAll()
        {
            return dal.GetAll();
        }

        public bool Insert(Model.Employee emp)
        {
            if (string.IsNullOrWhiteSpace(emp.FullName))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(emp.CCCD))
            {
                return false;
            }

            return dal.Insert(emp);
        }

        public bool Update(Model.Employee emp)
        {
            if (emp.EmployeeID <= 0)
            {
                return false;
            }

            return dal.Update(emp);
        }

        public bool Delete(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return dal.Delete(id);
        }
   }
}
