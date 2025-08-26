using BusinessLayer.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Common;
using Project_TaskManagement_0607025.Filter;

namespace Project_TaskManagement_0607025.Controllers
{
   
    [CustomAuth]
    public class ProjectController : Controller
    {
        private readonly IProjectBL _projectBL;
        public ProjectController(IProjectBL projectBL)
        {
            _projectBL = projectBL;
        }
        public IActionResult AddProject()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Project(Project project)
        { 
           string result=_projectBL.Project(project);
            return Json(new { success = true, message = result });
        }
        public ActionResult _ShowProject()
        {
            List<Project> project =  _projectBL.GetProjects();
            return PartialView(project);
        }
    }
}
