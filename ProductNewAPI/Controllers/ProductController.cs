using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ProductNewAPI.Controllers
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
    }

    [Authorize]
    [ApiController]
    [Route("api/product")]
    public class ProductController : ControllerBase
    {
        string conStr = "Server=DHRUMIL_MODI\\SQLEXPRESS;" + "Database=practice2;" + "User Id=sa;" + "Password=admin@123;" + "TrustServerCertificate=True;";

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                List<ProductDto> list = new();

                using SqlConnection con = new SqlConnection(conStr);
                SqlCommand cmd = new SqlCommand(
                    "SELECT ProductId, ProductName, Price FROM ProductsPractice", con);

                con.Open();
                using SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new ProductDto
                    {
                        ProductId = Convert.ToInt32(dr["ProductId"]),
                        ProductName = dr["ProductName"].ToString(),
                        Price = Convert.ToDecimal(dr["Price"])
                    });
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Save(string productName, decimal price)
        {
            try
            {
                using SqlConnection con = new SqlConnection(conStr);
                SqlCommand cmd = new SqlCommand("INSERT INTO ProductsPractice(ProductName, Price) VALUES(@name,@price)", con);

                cmd.Parameters.AddWithValue("@name", productName);
                cmd.Parameters.AddWithValue("@price", price);

                con.Open();
                cmd.ExecuteNonQuery();

                return Ok("Inserted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("update")]
        public IActionResult Update(int productId, string productName, decimal price)
        {
            try
            {
                using SqlConnection con = new SqlConnection(conStr);
                SqlCommand cmd = new SqlCommand("UPDATE ProductsPractice SET ProductName=@name, Price=@price WHERE ProductId=@id", con);

                cmd.Parameters.AddWithValue("@id", productId);
                cmd.Parameters.AddWithValue("@name", productName);
                cmd.Parameters.AddWithValue("@price", price);

                con.Open();
                cmd.ExecuteNonQuery();

                return Ok("Updated");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("delete")]
        public IActionResult Delete(int id)
        {
            try
            {
                using SqlConnection con = new SqlConnection(conStr);
                SqlCommand cmd = new SqlCommand("DELETE FROM ProductsPractice WHERE ProductId=@id", con);

                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();

                return Ok("Deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
