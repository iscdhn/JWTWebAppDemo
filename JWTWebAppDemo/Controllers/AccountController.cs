using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Net.Http.Headers;
using JWTWebAppDemo.ViewModel;
namespace JWTWebAppDemo.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient =new HttpClient();
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if(ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(model);
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("https://localhost:44394/api/Auth/register", data);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "User Successfully Registered....";
                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.Message = "Unable To Register User.....";
                    return View();

                }
            }
            return View(model);
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            
            if (ModelState.IsValid)
            {
                var json= JsonConvert.SerializeObject(model);
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                var response =await _httpClient.PostAsync("https://localhost:44394/api/Auth/login", data);
                if(response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    dynamic tokenObj = JsonConvert.DeserializeObject(result);
                    HttpContext.Session.SetString("JWToken", (string)tokenObj.token);
                    return RedirectToAction("Index","Home");
                }
            }
            return View(model);
        }
      
    }
}
