using BusinessLayer.Interface;
using Microsoft.AspNetCore.Mvc;
using Models.Registration;
using Newtonsoft.Json;
using System.Text;

namespace Project_TaskManagement_0607025.Controllers
{
    public class RegistrationController : Controller
    {
        //private readonly IHttpClientFactory _httpClientFactory; 
        private readonly IRegistrationBL _reg;
        public RegistrationController(IRegistrationBL registrationBL) 
        {
            _reg = registrationBL;
            //_httpClientFactory = httpClientFactory;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        //public async Task<IActionResult> Registration(Registration model)
        public IActionResult Registration(Registration model)
        {
            string result = _reg.Registration(model);
            //var client = _httpClientFactory.CreateClient();            
            //var URL = "https://localhost:7205/api/Registration/Register";
            //var jsonContent = JsonConvert.SerializeObject(model);
            //var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            //var response = await client.PostAsync(URL, content);
            return Json(new { success = true, message = ""});
        }
    }
}
