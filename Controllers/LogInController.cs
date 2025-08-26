using Azure;
using BusinessLayer.Interface;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Models.Common;
using Models.LogIn;
using NuGet.Protocol.Plugins;
using System.Text;
using System.Text.Json;

namespace Project_TaskManagement_0607025.Controllers
{
    public class LogInController : Controller
    {
        //private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogInBl _logInBL;
        public LogInController(ILogInBl logInBl) 
        {
            _logInBL = logInBl;
            //_httpClientFactory = httpClientFactory;
        }
        public IActionResult AddLogIn()
        {
            return View();
        }

        //[HttpPost]
        //public async Task<IActionResult> Login(LogInResponse model)
        //{
        //    try
        //    {
        //        var client = _httpClientFactory.CreateClient();
        //        var url = $"https://localhost:7205/api/LogIn/LogIn?Email={model.Email}&Password={model.Password}";
        //        var jsonContent = JsonSerializer.Serialize(model);
        //        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        //        var response = await client.PostAsync(url, null);

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            var error = await response.Content.ReadAsStringAsync();
        //            return StatusCode((int)response.StatusCode,
        //                new { success = false, message = "Login failed", error, statusCode = response.StatusCode });
        //        }

        //        var loginResponse = await response.Content.ReadFromJsonAsync<LogInResponse>();
        //        if (loginResponse?.UserId > 0)
        //        {
        //            HttpContext.Session.SetInt32("UserId", loginResponse.UserId);
        //            HttpContext.Session.SetString("UserName", loginResponse.UserName ?? string.Empty);
        //        }

        //        return Ok(loginResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = "An unexpected error occurred", error = ex.Message });
        //    }
        //}

        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            LogInResponse respose = _logInBL.Login(Email, Password);
            if (respose.UserId > 0)
            {
                HttpContext.Session.SetInt32("UserId", respose.UserId);
                HttpContext.Session.SetString("UserName", respose.UserName);                
            }
            Console.WriteLine(HttpContext.Session.GetString("UserName"));
            return Json(respose);
        }
    }
}
