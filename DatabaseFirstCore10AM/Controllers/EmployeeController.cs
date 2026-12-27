using DatabaseFirstCore10AM.EmployeeDb;
using DatabaseFirstCore10AM.Models;
using Microsoft.AspNetCore.Mvc;


namespace CodeFirstApproach10AM.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeOperation _emp;
        public EmployeeController(EmployeeOperation emp)
        {
            _emp = emp;
        }
        public async Task<IActionResult> Index()
        {
           var employees=await _emp.GetEmployees();
           return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TblEmployee empObj)
        {
            bool b =await _emp.AddEmployee(empObj);
            if(b!=false)
            {
                TempData["insert"] = "<script>alert('Record Inserted!!');</script>";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["insert"] = "<script>alert('Record fail to insert!!');</script>";
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee =await _emp.GetEmployee(id);
            return View(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TblEmployee empObj)
        {
            bool b = await _emp.UpdateEmployee(empObj);
            if (b != false)
            {
                TempData["update"] = "<script>alert('Record Updated!!');</script>";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["update"] = "<script>alert('Record fail to update!!');</script>";
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _emp.GetEmployee(id);
            return View(employee);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            bool b = await _emp.DeleteEmployee(id);
            if (b != false)
            {
                TempData["delete"] = "<script>alert('Record Deleted!!');</script>";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["delete"] = "<script>alert('Record fail to Delete!!');</script>";
            }
            return View();
        }
    }
}
