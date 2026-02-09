using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProductNew.Models;

namespace ProductNew.Controllers
{
    public class HomeController : Controller
    {
        public readonly HttpClient _httpclient;
        public HomeController(HttpClient httpclient)
        {
            _httpclient = httpclient;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Login(string email,string password)
        {
            var res = await _httpclient.PostAsync($"https://localhost:44305/api/auth/login?email={email}&password={password}", null);
            if (!res.IsSuccessStatusCode)
            {
                return Json(new { isSuccess = false });
            }
            var token = await res.Content.ReadAsStringAsync();
            HttpContext.Session.SetString("token", token);

            return Json(new { isSuccess = true });
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password)
        {
            await _httpclient.PostAsync($"https://localhost:44305/api/auth/register?email={email}&password={password}", null);

            return Json(new { message = "Registered" });
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
