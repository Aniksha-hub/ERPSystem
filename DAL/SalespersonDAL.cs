using ERPSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ERPSystem.DAL
{
    public class SalespersonDAL
    {
        private readonly DbHelper _db;

        public SalespersonDAL(DbHelper db)
        {
            _db = db;
        }

        // INSERT
        public void Insert(Salesperson s)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertSalesperson", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmpID", s.EmpID);
            cmd.Parameters.AddWithValue("@Name", s.Name ?? "");
            cmd.Parameters.AddWithValue("@Region", s.Region ?? "");
            cmd.Parameters.AddWithValue("@Target", s.Target);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // GET ALL
        public List<Salesperson> GetAll()
        {
            List<Salesperson> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllSalesperson", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Salesperson
                {
                    EmpID = dr["EmpID"].ToString(),
                    Name = dr["Name"].ToString(),
                    Region = dr["Region"].ToString(),
                    Target = Convert.ToInt32(dr["Target"])
                });
            }

            return list;
        }

        // GET BY ID
        public Salesperson GetById(string id)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetSalespersonById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmpID", id);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Salesperson
                {
                    EmpID = dr["EmpID"].ToString(),
                    Name = dr["Name"].ToString(),
                    Region = dr["Region"].ToString(),
                    Target = Convert.ToInt32(dr["Target"])
                };
            }

            return null;
        }

        // UPDATE
        public void Update(Salesperson s)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdateSalesperson", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmpID", s.EmpID);
            cmd.Parameters.AddWithValue("@Name", s.Name ?? "");
            cmd.Parameters.AddWithValue("@Region", s.Region ?? "");
            cmd.Parameters.AddWithValue("@Target", s.Target);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
