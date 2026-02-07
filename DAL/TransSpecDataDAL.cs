using ERPSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Collections.Generic;

namespace ERPSystem.DAL
{
    public class TransSpecDataDAL
    {
        private readonly DbHelper _db;
        public TransSpecDataDAL(DbHelper db)
        {
            _db = db;
        }

        public List<TransSpecData> GetByStock(int stockId, string itemcode)
        {
            var list = new List<TransSpecData>();

            using var con = _db.GetConnection();
            using var cmd = new SqlCommand("sp_GetTransSpecByStock", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StockID", stockId);
            cmd.Parameters.AddWithValue("@Itemcode", itemcode);

            con.Open();
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new TransSpecData
                {
                    StockID = (int)dr["StockID"],
                    SpecID = dr["SpecID"].ToString(),
                    Value = dr["Value"].ToString(),
                    Itemcode = dr["Itemcode"].ToString()
                });
            }
            return list;
        }

        public void Insert(TransSpecData t)
        {
            using var con = _db.GetConnection();
            using var cmd = new SqlCommand("sp_InsertTransSpec", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StockID", t.StockID);
            cmd.Parameters.AddWithValue("@SpecID", t.SpecID);
            cmd.Parameters.AddWithValue("@Value", t.Value ?? "");
            cmd.Parameters.AddWithValue("@Itemcode", t.Itemcode);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public TransSpecData GetById(int stockId, string specId, string itemcode)
        {
            using var con = _db.GetConnection();
            using var cmd = new SqlCommand("sp_GetTransSpecById", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StockID", stockId);
            cmd.Parameters.AddWithValue("@SpecID", specId);
            cmd.Parameters.AddWithValue("@Itemcode", itemcode);

            con.Open();
            using var dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new TransSpecData
                {
                    StockID = (int)dr["StockID"],
                    SpecID = dr["SpecID"].ToString(),
                    Value = dr["Value"].ToString(),
                    Itemcode = dr["Itemcode"].ToString()
                };
            }
            return null;
        }

        public void Update(TransSpecData t)
        {
            using var con = _db.GetConnection();
            using var cmd = new SqlCommand("sp_UpdateTransSpec", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StockID", t.StockID);
            cmd.Parameters.AddWithValue("@SpecID", t.SpecID);
            cmd.Parameters.AddWithValue("@Value", t.Value ?? "");
            cmd.Parameters.AddWithValue("@Itemcode", t.Itemcode);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
