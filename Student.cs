namespace WinFormsApp1
{
    public sealed class Student
    {
        public string Name { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Department { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string StudyType { get; set; } = string.Empty;

        public bool HasScholarship { get; set; }

        public DateTime BirthDate { get; set; }

        public List<string> Courses { get; set; } = new();
    }
}