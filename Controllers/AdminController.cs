using BusinessLayer.Implementation;
using BusinessLayer.Interface;
using Microsoft.AspNetCore.Mvc;
using Models.Common;
using Models.Task;
using Project_TaskManagement_0607025.Filter;

namespace Project_TaskManagement_0607025.Controllers
{
    [CustomAuth]
    public class AdminController : Controller
    {
        private readonly ITaskBL _treg;
        public AdminController(ITaskBL taskBL)
        {
            _treg = taskBL;
        }
        public IActionResult Dashboard()
        {
            string name = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(name)) {
                name = "Session timeout";
            }
            //.WriteLine(name);
            List<TaskModel> model = new List<TaskModel>();
            model = _treg.GetAllTask();
            return View(model);
        }

        public IActionResult AddTask(int taskId=0)
        {
            ProjectAndEmployee model = new ProjectAndEmployee();
            model = _treg.GetProjectAndEmployees(taskId);
            return View(model);
        }

        [HttpPost]
        public IActionResult TaskReg(TaskModel model)
        {            
            model.UpdatedBy = HttpContext.Session.GetInt32("UserId");
            long result = _treg.TaskReg(model);
            return Json(result);
        }

        [HttpPost]
        public IActionResult TaskDelete(int id)
        {
            TaskModel model = new TaskModel();
            model.Id = id;
            int UpdatedBy = (int)HttpContext.Session.GetInt32("UserId");
            Response response = _treg.DeleteTask(id,UpdatedBy);
            return Json(response);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("AddLogIn","LogIn");
        }
    }
}
