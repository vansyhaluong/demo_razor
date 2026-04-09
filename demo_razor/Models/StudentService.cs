namespace demo_razor.Models
{
    public class StudentService
    {
		
		private static readonly List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice" },
            new Student { Id = 2, Name = "Bob" },
            new Student { Id = 3, Name = "Charlie" }
        };
        public List<Student> GetAllStudents()
        {
            return students.ToList();
        }
		public void add(Student st)
		{
			students.Add(st);
		}
		public void remove(int id)
		{
			var student = students.FirstOrDefault(s => s.Id == id);
			if (student != null)
			{
				students.Remove(student);
			}
		}
		public Student? GetStudentById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }
    }
}
