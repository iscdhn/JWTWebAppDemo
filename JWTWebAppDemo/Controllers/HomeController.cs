using JWTWebAppDemo.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Diagnostics;

namespace JWTWebAppDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient httpClient=new HttpClient();
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetUserInfo()
        {
            var token = HttpContext.Session.GetString("JWToken");
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            
            var response = await httpClient.GetAsync("https://localhost:44394/api/secure/user");
            if(response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                ViewData["Message"] = result;
            }
            else
            {
                ViewData["Message"] = "Error while calling API";
            }
            return View();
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
