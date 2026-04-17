using MyAppwithDB;
using MyAppwithDB.DBOperations;
using MyModels;
using Newtonsoft.Json;
using System.Web.Caching;
using System.Web.Mvc;

namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        EmployeeRepository employeeRepository = null;
        public HomeController()
        {
            employeeRepository = new EmployeeRepository();
        }
        public ActionResult Student()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Student(StudentModel student)
        {
            int id = employeeRepository.AddStudent(student);

            return Json(new { success = id > 0, studentId = id });
        }
        public ActionResult GetStudent()
        {
            return View();

        }
        public JsonResult GetStudents()
        {
            var students = employeeRepository.GetAllStudent();

            return Json(students, JsonRequestBehavior.AllowGet);

        }
        //Error handling in MVC, first enable custom errors in web.config file,
        //then create a custom error page and add the error handling code in global.asax file.
        //controller level error handling:  [ErrorHandling] above controller class
        //Actionmethod level error handling: [ErrorHandling] above action method
        //global level error handling: [ErrorHandling] in global.asax
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(EmployeeModel employeeModel)
        {
            if (ModelState.IsValid)
            {
                int id = employeeRepository.Add(employeeModel);
                if (id > 0)
                {
                    ModelState.Clear();
                    ViewBag.Message = "Employee created successfully with ID: " + id;
                }

            }
            return RedirectToAction("Get");
        }
        public ActionResult Get()
        {
            var list = employeeRepository.Get_All();
            return View(list);
        }
        public ActionResult GetEmployee(int empid)
        {
            var employee = employeeRepository.Get_Employee(empid);
            return View(employee);
        }

        public ActionResult Edit(int empid)
        {
            var employee = employeeRepository.Get_Employee(empid);
            return View(employee);
        }
        [HttpPost]
        public ActionResult Edit(EmployeeModel employeeModel)
        {
            if (ModelState.IsValid)
            {
                employeeRepository.Update(employeeModel.EmployeeID, employeeModel);
                RedirectToAction("Get");
            }
            return RedirectToAction("Get");
            // return View();
        }

        public ActionResult Delete(int empid)
        {
            employeeRepository.Delete(empid);
            return RedirectToAction("Get");
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        public ActionResult Contact()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        [HttpPost]
        public JsonResult Add_Student(StudentModel student)
        {
            int id = employeeRepository.AddStudent(student);

            return Json(new { success = id > 0, studentId = id });
        }


        // what is filter? 
        // filter is a way to execute code before or after an action method runs.
        // it can be used for authentication, authorization, logging, error handling, etc.
        // purpose of filter is to separate cross-cutting concerns from the main logic of the application.
        // in client side we can use ajax to call the action method and get the data without refreshing the page.
        //In client side when we refresh browser then it will call the action method and get the data from the server, because
        //it will make a new request to the server. on each refresh browser deletes the cache.
        //but if we use ajax then it will call the action method and get the data from the server without refreshing the page.

        [OutputCache(Duration = 20, Location = System.Web.UI.OutputCacheLocation.Server)]
        public JsonResult GetData()
        {
            Employee employee = new Employee()
            {
                EmployeeID = 1,
                FirstName = "Ilyas",
                Email = "ilyasarshadkundi@gmail.com",
                Code = "EMP001"

            };
            var json = JsonConvert.SerializeObject(employee);


            return Json(json, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PartialView_Data()
        {
            var students = employeeRepository.GetAllStudent();
            return View(students);

        }

        //what is HTML.Raw?
        //HTML.Raw is a method in ASP.NET MVC that allows you to render raw HTML content in a view.
        // like if you have a string that contains HTML tags and you want to render it as HTML instead of plain text,
        // you can use HTML.Raw to achieve that.
        //example: @Html.Raw("<b>This is bold text</b>") will render the text in bold instead of showing the HTML tags as plain text.
    }
}