using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProductNewAPI.Helpers;
namespace ProductNewAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        string conStr = "Server=DHRUMIL_MODI\\SQLEXPRESS;" + "Database=practice2;" + "User Id=sa;" + "Password=admin@123;" + "TrustServerCertificate=True;";
        [HttpPost("register")]
        public IActionResult Register(string email, string password)
        {
            using SqlConnection con = new SqlConnection(conStr);
            SqlCommand cmd = new SqlCommand("INSERT INTO UsersPractice VALUES(@e,@p)", con);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@p", password);
            con.Open();
            cmd.ExecuteNonQuery();

            return Ok("Registered");
        }

        [HttpPost("login")]
        public IActionResult Login(string email, string password)
        {
            using SqlConnection con = new SqlConnection(conStr);
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM UsersPractice WHERE Email=@e AND Password=@p", con);

            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@p", password);

            con.Open();
            int count = (int)cmd.ExecuteScalar();
            if (count == 0)
            {
                return Unauthorized();
            }

            var token = JwtTokenHelper.GenerateToken(email);
            return Ok(token);
        }

    }
}
