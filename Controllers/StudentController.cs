using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPNETCore_DB.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudent _studentRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public StudentController(IStudent studentRepo, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            try
            {
                _studentRepo = studentRepo;
                _httpContextAccessor = httpContextAccessor;
                _webHostEnvironment = webHostEnvironment;
            }
            catch (Exception ex)
            {
                throw new Exception("Constructor not initialized - IStudent studentRepo");
            }
        }

        // Admin only: view all students
        [Authorize(Roles = "Admin")]
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            ViewData["StudentNumberSortParm"] = String.IsNullOrEmpty(sortOrder) ? "number_desc" : "";
            ViewData["NameSortParm"] = sortOrder == "Name" ? "name_desc" : "Name";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["CurrentFilter"] = searchString;

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            var students = _studentRepo.GetAll();

            if (!String.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.StudentNumber.Contains(searchString));
            }

            students = sortOrder switch
            {
                "number_desc" => students.OrderByDescending(s => s.StudentNumber),
                "Name" => students.OrderBy(s => s.Surname),
                "name_desc" => students.OrderByDescending(s => s.Surname),
                "Date" => students.OrderBy(s => s.EnrollmentDate),
                "date_desc" => students.OrderByDescending(s => s.EnrollmentDate),
                _ => students.OrderBy(s => s.StudentNumber),
            };

            int pageSize = 3;
            return View(PaginatedList<Student>.Create(students.AsQueryable(), pageNumber ?? 1, pageSize));
        }

        // User only: enroll (but redirect to details if already enrolled)
        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Create()
        {
            // Check if user already enrolled
            var studentExist = _studentRepo.ByEmail(this.User.Identity.Name.ToString());

            if (studentExist != null)
            {
                return RedirectToAction("Details", "Student", studentExist.StudentNumber);
            }
            else
            {
                Student student = new Student();
                string fileName = "DefaultPic.PNG";
                student.Photo = fileName;
                return View(student);
            }
        }

        // User only: save enrollment
        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            var files = HttpContext.Request.Form.Files;
            string webRootPath = _webHostEnvironment.WebRootPath;
            string upload = webRootPath + WebConstants.ImagePath;
            string fileName = Guid.NewGuid().ToString();
            string extension = Path.GetExtension(files[0].FileName);

            using (var fileStream = new FileStream(Path.Combine(upload, fileName + extension), FileMode.Create))
            {
                files[0].CopyTo(fileStream);
            }

            student.Photo = fileName + extension;

            try
            {
                if (ModelState.IsValid)
                {
                    _studentRepo.Create(student);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Student record not saved.");
            }

            // After saving, redirect user to their own details
            var studentExist = _studentRepo.ByEmail(this.User.Identity.Name.ToString());

            if (studentExist != null)
            {
                return RedirectToAction("Details", "Student", new { id = studentExist.StudentNumber });
            }
            else
            {
                return RedirectToAction("Create");
            }
        }

        // User only: edit
        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = _studentRepo.GetById(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // User only: save edit
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Edit(string photoName, Student student)
        {
            if (HttpContext.Request.Form.Files.Count > 0)
            {
                var files = HttpContext.Request.Form.Files;
                string webRootPath = _webHostEnvironment.WebRootPath;
                string upload = webRootPath + WebConstants.ImagePath;
                string fileName = Guid.NewGuid().ToString();
                string extension = Path.GetExtension(files[0].FileName);

                var oldFile = Path.Combine(upload, photoName);
                if (System.IO.File.Exists(oldFile))
                {
                    System.IO.File.Delete(oldFile);
                }

                using (var fileStream = new FileStream(Path.Combine(upload, fileName + extension), FileMode.Create))
                {
                    files[0].CopyTo(fileStream);
                }

                student.Photo = fileName + extension;
            }
            else
            {
                student.Photo = photoName;
            }

            try
            {
                _studentRepo.Edit(student);
            }
            catch (Exception ex)
            {
                throw new Exception("Student record not saved.");
            }

            return RedirectToAction("Index");
        }

        // Both roles: view detail
        [HttpGet]
        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                // No id — look up by logged-in user's email
                var student = _studentRepo.ByEmail(this.User.Identity.Name.ToString());
                return View(student);
            }
            else
            {
                var student = _studentRepo.GetById(id);
                return View(student);
            }
        }

        // Admin only: confirm delete page
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = _studentRepo.GetById(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // Admin only: execute delete
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var student = _studentRepo.GetById(id);

            if (student != null)
            {
                if (student.Photo != null && student.Photo != "DefaultPic.PNG")
                {
                    string webRootPath = _webHostEnvironment.WebRootPath;
                    string upload = webRootPath + WebConstants.ImagePath;
                    var oldFile = Path.Combine(upload, student.Photo);
                    if (System.IO.File.Exists(oldFile))
                    {
                        System.IO.File.Delete(oldFile);
                    }
                }

                _studentRepo.Delete(id);
            }

            return RedirectToAction("Index");
        }
    }
}