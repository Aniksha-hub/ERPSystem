using ERPSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ERPSystem.DAL
{
    public class ProductDAL
    {
        private readonly DbHelper _db;

        public ProductDAL(DbHelper db)
        {
            _db = db;
        }

        // INSERT
        public void Insert(Product p)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertProduct", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductID", p.ProductID);
            cmd.Parameters.AddWithValue("@ProdName", p.ProdName);
            cmd.Parameters.AddWithValue("@ModelNo", p.ModelNo);
            cmd.Parameters.AddWithValue("@ModelName", p.ModelName);
            cmd.Parameters.AddWithValue("@Description", p.Description ?? "");

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // GET ALL
        public List<Product> GetAll()
        {
            List<Product> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllProduct", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Product
                {
                    ProductID = dr["ProductID"].ToString(),
                    ProdName = dr["ProdName"].ToString(),
                    ModelNo = dr["ModelNo"].ToString(),
                    ModelName = dr["ModelName"].ToString(),
                    Description = dr["Description"].ToString()
                });
            }

            return list;
        }

        // GET BY ID
        public Product GetById(string id)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetProductById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductID", id);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Product
                {
                    ProductID = dr["ProductID"].ToString(),
                    ProdName = dr["ProdName"].ToString(),
                    ModelNo = dr["ModelNo"].ToString(),
                    ModelName = dr["ModelName"].ToString(),
                    Description = dr["Description"].ToString()
                };
            }

            return null;
        }

        // UPDATE
        public void Update(Product p)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdateProduct", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductID", p.ProductID);
            cmd.Parameters.AddWithValue("@ProdName", p.ProdName);
            cmd.Parameters.AddWithValue("@ModelNo", p.ModelNo);
            cmd.Parameters.AddWithValue("@ModelName", p.ModelName);
            cmd.Parameters.AddWithValue("@Description", p.Description ?? "");

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
