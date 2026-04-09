using demo_razor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Runtime.CompilerServices;


namespace demo_razor.Pages
{
    public class AddModel : PageModel
    {
        private readonly StudentService _service;
        [BindProperty]
        public Student? Student { get; set; }
        public List<Student> Students { get; set; }
		public AddModel(StudentService service)
		{
			_service = service;
		}
		public void OnGet(int id)
		{
			var item = _service.GetStudentById(id);
			if (item != null)
			{
                Student = item;
			}
		}
		public IActionResult OnPostEdit()
        {
            var item=_service.GetStudentById(Student!.Id);
            if (Student != null)
            {
                item!.Name = Student.Name;
            }
            return RedirectToPage("Index");
        }

    }
}
