using ERPSystem.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace ERPSystem.DAL
{
    public class ItemMasterDAL
    {
        private readonly DbHelper _db;

        public ItemMasterDAL(DbHelper db)
        {
            _db = db;
        }

        public void InsertItemMaster(ItemMaster i)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertItemMaster", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemCode", i.ItemCode);
            cmd.Parameters.AddWithValue("@ItemName", i.ItemName);
            cmd.Parameters.AddWithValue("@ItemType", i.ItemType);
            cmd.Parameters.AddWithValue("@ItemDesc",
                string.IsNullOrEmpty(i.ItemDesc) ? DBNull.Value : i.ItemDesc);
            cmd.Parameters.AddWithValue("@CreatedBy",
                string.IsNullOrEmpty(i.CreatedBy) ? DBNull.Value : i.CreatedBy);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<ItemMaster> GetAllItemMaster()
        {
            List<ItemMaster> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllItemMaster", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ItemMaster
                {
                    ItemCode = dr["ItemCode"].ToString(),
                    ItemName = dr["ItemName"].ToString(),
                    ItemType = dr["ItemType"].ToString(),
                    ItemDesc = dr["ItemDesc"]?.ToString(),
                    CreatedBy = dr["CreatedBy"]?.ToString(),
                    CreatedOn = (DateTime)dr["CreatedOn"]
                });
            }
            return list;
        }

        public ItemMaster GetByCode(string code)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetItemMasterByCode", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ItemCode", code);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new ItemMaster
                {
                    ItemCode = dr["ItemCode"].ToString(),
                    ItemName = dr["ItemName"].ToString(),
                    ItemType = dr["ItemType"].ToString(),
                    ItemDesc = dr["ItemDesc"]?.ToString(),
                    CreatedBy = dr["CreatedBy"]?.ToString(),
                    CreatedOn = (DateTime)dr["CreatedOn"]
                };
            }
            return null;
        }

        public void UpdateItemMaster(ItemMaster i)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdateItemMaster", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemCode", i.ItemCode);
            cmd.Parameters.AddWithValue("@ItemName", i.ItemName);
            cmd.Parameters.AddWithValue("@ItemType", i.ItemType);
            cmd.Parameters.AddWithValue("@ItemDesc",
                string.IsNullOrEmpty(i.ItemDesc) ? DBNull.Value : i.ItemDesc);
            cmd.Parameters.AddWithValue("@CreatedBy",
                string.IsNullOrEmpty(i.CreatedBy) ? DBNull.Value : i.CreatedBy);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteItemMaster(string code)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_DeleteItemMaster", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ItemCode", code);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
