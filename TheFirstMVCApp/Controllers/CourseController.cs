using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using TheFirstMVCApp.Models;

namespace TheFirstMVCApp.Controllers
{
    public class CourseController : Controller
    {

        private static List<Course> Courses = new List<Course>
        {
            new Course{ CourseID=1 ,CourseName=  ".Net MVC" ,CourseDesc ="Build Fast and Power Aplications" , CourseImage="~/Images/MVC-Logo.jpg"},
            new Course{ CourseID=2 ,CourseName=  "Angular Freamwork" ,CourseDesc ="Build Wanderful User Interface with Angular Freamwork" , CourseImage="~/Images/Angular.png" }
        };

        private static Course ? Find(int CourseID)
        {
            return Courses.FirstOrDefault(s => s.CourseID == CourseID);
        }
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }
        private static void ReplaceData(  Course  OldCourseData , Course NewCourseData)
        {
            OldCourseData.CourseName = NewCourseData.CourseName;
            OldCourseData.CourseDesc = NewCourseData.CourseDesc;
            OldCourseData.CourseImage = NewCourseData.CourseImage;
        }

        public IActionResult Index()
        {
            return View(Courses);
        }

        [HttpGet]
        public IActionResult AddCourse()
        {
            if (!IsAdmin())
                return Forbid();

            return View();
        }
        [HttpPost]
        public IActionResult AddCourse(Course NewCourse)
        {
            if (!IsAdmin())
                return Forbid();

            if (!ModelState.IsValid)
                return View(NewCourse);

            if (Courses.Count() > 0)
                NewCourse.CourseID = Courses.Max(c => c.CourseID) + 1;
            else
                NewCourse.CourseID = 1;

            Courses.Add(NewCourse);
          
           
            return RedirectToAction("Index", "Course");
        }

        [HttpGet]
        public IActionResult EditCourse(int CourseID) 
        {
            if (!IsAdmin())
                return Forbid();

            var Course = Find(CourseID);
            if (Course != null)
                return View(Course);
            else
                return NotFound();
        }

        [HttpPost]
        public IActionResult EditCourse(Course CourseUpdated) 
        {
            if (!IsAdmin())
                return Forbid();

            if (!ModelState.IsValid)
                return View(CourseUpdated);

            var Course = Find(CourseUpdated.CourseID);


            if (Course != null)
            {
                ReplaceData(Course, CourseUpdated);
                return RedirectToAction("Index");
            }
            else
                return NotFound();
        }
       
        public IActionResult DeleteCourse(int CourseID)
        {
            if (!IsAdmin())
                return Forbid();

            var Course = Find(CourseID);

            if(Course != null)
            {
                Courses.Remove(Course);
                return RedirectToAction("Index");
            }
            else
            {
                return NotFound();
            }

        }
        public IActionResult Details(int CourseID)
        {
            var Course = Find(CourseID);
            return View(Course);
        }


    }
}
