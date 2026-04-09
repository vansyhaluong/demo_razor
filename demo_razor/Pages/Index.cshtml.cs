using demo_razor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace demo_razor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly StudentService _service;
        public List<Student> Students { get; set; }
        
        public IndexModel(StudentService service)
        {
            _service = service;
            
        }
        public void OnGet()
        {
            Students = _service.GetAllStudents();
           
		}
		
		public IActionResult OnPostDelete(int id)
		{
			_service.remove(id);
			return RedirectToPage();
		}
		public IActionResult OnPost(int id, string name)
		{

			var item = new Student
			{
				Id = id,
				Name = name
			};
			_service.add(item);
			return RedirectToPage("Index");
		}
	}
}
