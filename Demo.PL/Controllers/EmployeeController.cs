using Demo.BL.Helper;
using Demo.BL.Model;
using Demo.BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize(Roles ="Admin,Hr")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeServices _employeeServices;
        private readonly IDepartmentServices _departmentServices;
        private readonly ICityServices _cityServices;
        private readonly IDistractServices _distractServices;

        public EmployeeController(IEmployeeServices employeeServices,
            IDepartmentServices departmentServices,
            ICityServices cityServices,
            IDistractServices distractServices
            )
        {
            _employeeServices = employeeServices;
            _departmentServices = departmentServices;
            _cityServices = cityServices;
            _distractServices = distractServices;
        }
        public async Task<IActionResult> Index(string? searchvalue)
        {
            if(searchvalue == null)
            {
                var data = await _employeeServices.GetEmployeeAsync();
                return View(data);
            }
            else
            {
                var data = await _employeeServices.SearchtEmployeeAsync(searchvalue);
                return View(data);
            }
               
        }

        public async Task<IActionResult> Details(int id)
        {
            var data = await _employeeServices.GetEmployeeByIdAsync(id);
            ViewBag.selectdepartment = new SelectList(await _departmentServices.GetDepartmentAsync(), "Id", "Name", data.DepartmentId);

            return View(data);
        }

        //create
        [HttpGet]

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost,Authorize(Roles = "Admin")]
        public IActionResult Create(EmployeeDTO model)
        {
            if (ModelState.IsValid) 
            {
             

                model.ImageName =Fileupload.uploadFile(@"\file\img",model.Image) ;
                model.CVName =Fileupload.uploadFile(@"\file\Doc",model.CV);

                _employeeServices.CreateEmployee(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }

        //update

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var data = await _employeeServices.GetEmployeeByIdAsync(id);
            ViewBag.selectdepartment = new SelectList(await _departmentServices.GetDepartmentAsync(), "Id", "Name", data.DepartmentId);

            return View(data);
        }

        //=================
        //public async Task<IActionResult> Update(int id)
        //{
        //    var data = await _employeeServices.GetEmployeeByIdAsync(id);

        //    ViewBag.selectdepartment = new SelectList(
        //        await _departmentServices.GetDepartmentAsync(),
        //        "Id", "Name", data.DepartmentId);

        //    ViewBag.selectDistract = new SelectList(
        //        await _distractServices.GetDistractsAsync(),
        //        "Id", "Name", data.DistractId);

        //    return View(data);
        //}


        //============

        [HttpPost,Authorize(Roles = "Admin")]
        public IActionResult Update(EmployeeDTO model)
        {
            if (ModelState.IsValid)
            {
                _employeeServices.updateEmployee(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }


        //Delete

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _employeeServices.GetEmployeeByIdAsync(id);
            ViewBag.selectdepartment = new SelectList(await _departmentServices.GetDepartmentAsync(), "Id", "Name", data.DepartmentId);

            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(EmployeeDTO model)
        {
            if (ModelState.IsValid)
            {
                Fileupload.RemoveFile(@"\file\img\", model.ImageName);
                Fileupload.RemoveFile(@"\file\Doc\", model.CVName);

                _employeeServices.DeleteEmployee(model);

                return RedirectToAction("Index");
            }
            return View(model);
        }


        //AJEX Request
        [HttpPost]
        public async Task <JsonResult> GetcityDataByCountryId(int countryId)
        {
            var result= await _cityServices.GetCityByCounteryId(countryId);
            return Json(result);

        }

        [HttpPost]
        public async Task<JsonResult> GetDistractDataByCityId(int cityid)
        {
            var result = await _distractServices.GetDistractsByCityId(cityid);
            return Json(result);

        }


    }
}
