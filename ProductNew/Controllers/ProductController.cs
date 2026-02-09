using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace ProductNew.Controllers
{
    public class ProductController : Controller
    {
        private readonly HttpClient _client;
        public ProductController(HttpClient client)
        {
            _client = client;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var token = HttpContext.Session.GetString("token"); 
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if(token == null)
            {
                return Unauthorized();
            }
            else
            {
                var res = await _client.GetAsync("https://localhost:44305/api/product");
                var data = await res.Content.ReadAsStringAsync();

                return Content(data, "application/json");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Save(int productId, string productName, decimal price)
        {
            var token = HttpContext.Session.GetString("token");
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            if (productId == 0)
            {
                await _client.PostAsync($"https://localhost:44305/api/product?productName={productName}&price={price}", null);
            }
            else
            {
                await _client.PostAsync($"https://localhost:44305/api/product/update?productId={productId}&productName={productName}&price={price}", null);
            }

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var token = HttpContext.Session.GetString("token");
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            await _client.PostAsync($"https://localhost:44305/api/product/delete?id={id}", null);

            return Ok();
        }
    }
}
