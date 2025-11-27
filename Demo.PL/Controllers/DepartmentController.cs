using Demo.BL.Model;
using Demo.BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{

    [Authorize(Roles = "Hr")]

    public class DepartmentController : Controller
    {
        private readonly IDepartmentServices _departmentServices;

        //tightaly copling
        //DepartmentServices departmentServices;

        //lossly coupling


        public DepartmentController(IDepartmentServices departmentServices)
        {
            _departmentServices = departmentServices;
        }

        public async Task<IActionResult> Index()
        {
            var data= await _departmentServices.GetDepartmentAsync();

            return View(data);
        }

        public async Task<IActionResult> Details(int id)
        {
            var data = await _departmentServices.GetDepartmentByIdAsync(id);

            return View(data);
        }

        //create

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DepartmentDTO model)
        {
            if (ModelState.IsValid)
            {
                _departmentServices.CreateDepartment(model);
                return RedirectToAction("Index");
            }
             
            return View(model);
        }

        //update

        [HttpGet]
        public async Task <IActionResult> Update(int id)
        {
            var data = await _departmentServices.GetDepartmentByIdAsync(id);

            return View(data);
        }

        [HttpPost]
        public IActionResult Update(DepartmentDTO model)
        {
            if (ModelState.IsValid)
            {
                _departmentServices.updateDepartment(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }


        //Delete

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _departmentServices.GetDepartmentByIdAsync(id);

            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(DepartmentDTO model)
        {
            if (ModelState.IsValid) 
            {
                _departmentServices.DeleteDepartment(model);

                return RedirectToAction("Index");
            }
            return View(model);
        }






    }
}
