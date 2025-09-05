namespace BaiTap27_8.Models
{
    public class Student
    {
        public int Id { get; set; } 
        public required string Name { get; set; }    
        public int Age { get; set; }    
        public required string Grade { get; set; }   
    }
    public class StudentData
    {
        public List<Student> Students { get; set; } = [];
    }

}
