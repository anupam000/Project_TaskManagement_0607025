using BusinessLayer.Interface;
using Microsoft.AspNetCore.Mvc;
using Models.Common;

namespace Project_TaskManagement_0607025.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserBL _treg;
        private readonly int EmployeeId;
        public UserController(IUserBL userBL,IHttpContextAccessor httpContextAccessor)
        {
            _treg = userBL;
            EmployeeId = (int)httpContextAccessor.HttpContext.Session.GetInt32("UserId");
        }
        public IActionResult Dashboard()
        {
            List<Employees> employees = new List<Employees>();
            employees = _treg.GetAllUser(EmployeeId);
            return View(employees);
        }
    }
}
