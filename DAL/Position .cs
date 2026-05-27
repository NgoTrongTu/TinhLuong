using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhLuong.DAL
{
    internal class Position:Con
    {
        public List<Model.Position> GetAll()
        {
            List<Model.Position> list = new List<Model.Position>();

            using SqlConnection conn = GetConnection();

            string sql = "SELECT * FROM Position";

            SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Model.Position p = new Model.Position();

                p.PositionID = Convert.ToInt32(reader["PositionID"]);
                p.PositionName = reader["PositionName"].ToString();
                p.BaseSalary = Convert.ToInt32(reader["BaseSalary"]);

                list.Add(p);
            }

            return list;
        }
    }

}
