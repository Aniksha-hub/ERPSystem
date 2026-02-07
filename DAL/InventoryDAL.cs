using ERPSystem.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace ERPSystem.DAL
{
    public class InventoryDAL
    {
        private readonly DbHelper _db;

        public InventoryDAL(DbHelper db)
        {
            _db = db;
        }

        public void InsertInventory(Inventory i)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertInventory", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemCode", i.ItemCode);
            cmd.Parameters.AddWithValue("@AvlQty", i.AvlQty);
            cmd.Parameters.AddWithValue("@MinQty", i.MinQty);
            cmd.Parameters.AddWithValue("@OrderQty", i.OrderQty);
            cmd.Parameters.AddWithValue("@Description",
                string.IsNullOrEmpty(i.Description) ? DBNull.Value : i.Description);
            cmd.Parameters.AddWithValue("@LoginID",
                string.IsNullOrEmpty(i.LoginID) ? DBNull.Value : i.LoginID);
            cmd.Parameters.AddWithValue("@LoginName",
                string.IsNullOrEmpty(i.LoginName) ? DBNull.Value : i.LoginName);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Inventory> GetAllInventory()
        {
            List<Inventory> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllInventory", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Inventory
                {
                    ItemCode = dr["ItemCode"].ToString(),
                    AvlQty = (int)dr["AvlQty"],
                    MinQty = (int)dr["MinQty"],
                    OrderQty = (int)dr["OrderQty"],
                    Description = dr["Description"]?.ToString(),
                    LoginID = dr["LoginID"]?.ToString(),
                    LoginName = dr["LoginName"]?.ToString(),
                    CreatedDate = (DateTime)dr["CreatedDate"]
                });
            }
            return list;
        }

        public Inventory GetByItemCode(string code)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetInventoryByItem", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ItemCode", code);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Inventory
                {
                    ItemCode = dr["ItemCode"].ToString(),
                    AvlQty = (int)dr["AvlQty"],
                    MinQty = (int)dr["MinQty"],
                    OrderQty = (int)dr["OrderQty"],
                    Description = dr["Description"]?.ToString(),
                    LoginID = dr["LoginID"]?.ToString(),
                    LoginName = dr["LoginName"]?.ToString(),
                    CreatedDate = (DateTime)dr["CreatedDate"]
                };
            }
            return null;
        }

        public void UpdateInventory(Inventory i)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdateInventory", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemCode", i.ItemCode);
            cmd.Parameters.AddWithValue("@AvlQty", i.AvlQty);
            cmd.Parameters.AddWithValue("@MinQty", i.MinQty);
            cmd.Parameters.AddWithValue("@OrderQty", i.OrderQty);
            cmd.Parameters.AddWithValue("@Description",
                string.IsNullOrEmpty(i.Description) ? DBNull.Value : i.Description);
            cmd.Parameters.AddWithValue("@LoginID",
                string.IsNullOrEmpty(i.LoginID) ? DBNull.Value : i.LoginID);
            cmd.Parameters.AddWithValue("@LoginName",
                string.IsNullOrEmpty(i.LoginName) ? DBNull.Value : i.LoginName);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        
    }
}
