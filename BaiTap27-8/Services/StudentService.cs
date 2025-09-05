using BaiTap27_8.Models;
using System.Text.Json;

namespace BaiTap27_8.Services
{
    public class StudentService : IStudentService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<StudentService> _logger;
        private readonly string _jsonFilePath;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true, // Không phân biệt chữ hoa thường

            WriteIndented = true // Định dạng JSON với thụt lề để dễ đọc
        };

        public StudentService(IWebHostEnvironment webHostEnvironment, ILogger<StudentService> logger)
        {
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
            _jsonFilePath = Path.Combine(_webHostEnvironment.WebRootPath, "Data.json"); // Đường dẫn đến file Data.json

        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            try
            {
                var studentData = await ReadStudentDataAsync();
                return studentData.Students;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi đọc danh sách học sinh");
                return [];
            }
        }
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            try
            {
                var studentData = await GetAllStudentsAsync();
                return studentData.FirstOrDefault(s => s.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi tìm học sinh với Id: {id}");
                return null;
            }
        }
        public async Task<Student> CreateStudentAsync(Student student)
        {
            try
            {
                var studentData = await ReadStudentDataAsync();
                student.Id = studentData.Students.Any() ? studentData.Students.Max(s => s.Id) + 1 : 1; // Tạo Id tự động
                studentData.Students.Add(student);
                await WriteStudentDataAsync(studentData);
                _logger.LogInformation($"Học sinh mới được tạo với Id: {student.Id}");
                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo học sinh mới");
                throw; // ném lỗi lên controller
            }
        }
        public async Task<Student?> UpdateStudentAsync(int id, Student student)
        {
            try
            {
                var studentData = await ReadStudentDataAsync();
                var existingStudent = studentData.Students.FirstOrDefault(s => s.Id == id);
                if (existingStudent == null)
                {
                    _logger.LogWarning($"Không tìm thấy học sinh với Id: {id} để cập nhật");
                    return null;
                }
                existingStudent.Name = student.Name;
                existingStudent.Age = student.Age;
                existingStudent.Grade = student.Grade;
                await WriteStudentDataAsync(studentData);
                _logger.LogInformation($"Học sinh với Id: {id} đã được cập nhật");
                return existingStudent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi cập nhật học sinh với Id: {id}");
                throw; // ném lỗi lên controller
            }
        }
        public async Task<bool> DeleteStudentAsync(int id)
        {
            try
            {
                var studentData = await ReadStudentDataAsync();
                var studentToRemove = studentData.Students.FirstOrDefault(s => s.Id == id);
                if (studentToRemove == null)
                {
                    _logger.LogWarning($"Không tìm thấy học sinh với Id: {id} để xóa");
                    return false;
                }
                studentData.Students.Remove(studentToRemove);
                await WriteStudentDataAsync(studentData);
                _logger.LogInformation($"Học sinh với Id: {id} đã được xóa");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi xóa học sinh với Id: {id}");
                throw; // ném lỗi lên controller
            }
        }
        // phương thức đọc dữ liệu từ file JSON 
        private async Task<StudentData> ReadStudentDataAsync()
        {
            if (!File.Exists(_jsonFilePath))
            {
                if (!File.Exists(_jsonFilePath))
                {
                    var emptyData = new StudentData();
                    await WriteStudentDataAsync(emptyData); // Tạo file mới
                    return emptyData;
                }
            }
            using var fileStream = new FileStream(_jsonFilePath, FileMode.Open, FileAccess.Read);
            var studentData = await JsonSerializer.DeserializeAsync<StudentData>(fileStream, JsonOptions);

            return studentData ?? new StudentData();
        }
        // Phương thức hỗ trợ ghi dữ liệu vào file JSON
        private async Task WriteStudentDataAsync(StudentData studentData)
        {
            // ghi file ất đồng bộ
            using var filestream = new FileStream(_jsonFilePath, FileMode.Create, FileAccess.Write);
            await JsonSerializer.SerializeAsync(filestream, studentData, JsonOptions);
        }
    }
}
