using ERPSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ERPSystem.DAL
{
    public class CustomerDAL
    {
        private readonly DbHelper _db;

        public CustomerDAL(DbHelper db)
        {
            _db = db;
        }

        // INSERT
        public void InsertCustomer(CustomerMaster c)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertCustomer", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CustomerID", c.CustomerID);
            cmd.Parameters.AddWithValue("@Address", c.Address ?? "");
            cmd.Parameters.AddWithValue("@Region", c.Region ?? "");
            cmd.Parameters.AddWithValue("@Email", c.Email ?? "");
            cmd.Parameters.AddWithValue("@ContactPerson", c.ContactPerson ?? "");
            cmd.Parameters.AddWithValue("@PhoneNo", c.PhoneNo ?? "");

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // GET ALL
        public List<CustomerMaster> GetAllCustomers()
        {
            List<CustomerMaster> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllCustomers", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new CustomerMaster
                {
                    CustomerID = dr["CustomerID"].ToString(),
                    Address = dr["Address"].ToString(),
                    Region = dr["Region"].ToString(),
                    Email = dr["Email"].ToString(),
                    ContactPerson = dr["ContactPerson"].ToString(),
                    PhoneNo = dr["PhoneNo"].ToString()
                });
            }

            return list;
        }

        // GET BY ID
        public CustomerMaster GetCustomerById(string id)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetCustomerById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CustomerID", id);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new CustomerMaster
                {
                    CustomerID = dr["CustomerID"].ToString(),
                    Address = dr["Address"].ToString(),
                    Region = dr["Region"].ToString(),
                    Email = dr["Email"].ToString(),
                    ContactPerson = dr["ContactPerson"].ToString(),
                    PhoneNo = dr["PhoneNo"].ToString()
                };
            }

            return null;
        }

        // UPDATE
        public void UpdateCustomer(CustomerMaster c)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdateCustomer", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CustomerID", c.CustomerID);
            cmd.Parameters.AddWithValue("@Address", c.Address ?? "");
            cmd.Parameters.AddWithValue("@Region", c.Region ?? "");
            cmd.Parameters.AddWithValue("@Email", c.Email ?? "");
            cmd.Parameters.AddWithValue("@ContactPerson", c.ContactPerson ?? "");
            cmd.Parameters.AddWithValue("@PhoneNo", c.PhoneNo ?? "");

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
