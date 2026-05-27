using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TinhLuong.DAL
{
    internal class Employee:Con
    {
        public List<Model.Employee> GetAll()
        {
            List<Model.Employee> list = new List<Model.Employee>();

            using SqlConnection conn = GetConnection();

            string sql = "SELECT * FROM Employee";

            SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Model.Employee emp = new Model.Employee();
                emp.EmployeeID = Convert.ToInt32(reader["EmployeeID"]);
                emp.FullName = reader["FullName"].ToString();
                emp.CCCD = reader["CCCD"].ToString();
                emp.Gender = reader["Gender"].ToString();
                emp.BirthDate = Convert.ToDateTime(reader["BirthDate"]);
                emp.Phone = reader["Phone"].ToString();
                emp.Address = reader["Address"].ToString();
                emp.PositionID = Convert.ToInt32(reader["PositionID"]);
                emp.CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);

                list.Add(emp);
            }

            return list;
        }

        public bool Insert(Model.Employee emp)
        {
            using SqlConnection conn = GetConnection();

            string sql = @"
                INSERT INTO Employee
                (
                    FullName,
                    CCCD,
                    Gender,
                    BirthDate,
                    Phone,
                    Address,
                    PositionID
                )
                VALUES
                (
                    @FullName,
                    @CCCD,
                    @Gender,
                    @BirthDate,
                    @Phone,
                    @Address,
                    @PositionID
                )";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@FullName", emp.FullName);
            cmd.Parameters.AddWithValue("@CCCD", emp.CCCD);
            cmd.Parameters.AddWithValue("@Gender", emp.Gender);
            cmd.Parameters.AddWithValue("@BirthDate", emp.BirthDate);
            cmd.Parameters.AddWithValue("@Phone", emp.Phone);
            cmd.Parameters.AddWithValue("@Address", emp.Address);
            cmd.Parameters.AddWithValue("@PositionID", emp.PositionID);

            conn.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Update(Model.Employee emp)
        {
            using SqlConnection conn = GetConnection();

            string sql = @"
                UPDATE Employee
                SET
                    FullName = @FullName,
                    CCCD = @CCCD,
                    Gender = @Gender,
                    BirthDate = @BirthDate,
                    Phone = @Phone,
                    Address = @Address,
                    PositionID = @PositionID
                WHERE EmployeeID = @EmployeeID";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@EmployeeID", emp.EmployeeID);
            cmd.Parameters.AddWithValue("@FullName", emp.FullName);
            cmd.Parameters.AddWithValue("@CCCD", emp.CCCD);
            cmd.Parameters.AddWithValue("@Gender", emp.Gender);
            cmd.Parameters.AddWithValue("@BirthDate", emp.BirthDate);
            cmd.Parameters.AddWithValue("@Phone", emp.Phone);
            cmd.Parameters.AddWithValue("@Address", emp.Address);
            cmd.Parameters.AddWithValue("@PositionID", emp.PositionID);

            conn.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using SqlConnection conn = GetConnection();

            string sql = "DELETE FROM Employee WHERE EmployeeID = @EmployeeID";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@EmployeeID", id);

            conn.Open();

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
