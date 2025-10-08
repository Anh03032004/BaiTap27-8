using BaiTap27_8.Models;
using BaiTap27_8.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BaiTap27_8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentController> _logger;
        public StudentController(IStudentService studentService, ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;    

        }
        // get: api/student - lấy tất cả học sinh
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents() 
        {
            try
            {
                var students = await _studentService.GetAllStudentsAsync();
                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách học sinh");
                return StatusCode(500, "Lỗi máy chủ nội bộ");
            }
        }
        // lấy sinh viên theo id    
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);
                if (student == null)
                {
                    return NotFound($"Không tìm thấy học sinh ID: {id}");
                }
                return Ok(student); // Trả về mã 200 OK cùng với dữ liệu học sinh   
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi lấy học sinh với Id: {id}");
                return StatusCode(500, "Lỗi máy chủ nội bộ");
            }
        }
        // thêm sinh viên mới
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent([FromBody] Student student)
        {
            try
            {
                // Kiểm tra dữ liệu đầu vào 
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }   
                var createdStudent = await _studentService.CreateStudentAsync(student); 

                return CreatedAtAction(nameof(GetStudent), new { id = createdStudent.Id }, createdStudent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo học sinh mới");
                return StatusCode(500, "Lỗi máy chủ nội bộ");
            }
        }
        // cập nhật sinh viên
        [HttpPut("{id}")]
        public async Task<ActionResult<Student>> UpdateStudent(int id, [FromBody] Student student)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var updatedStudent = await _studentService.UpdateStudentAsync(id, student);
                if (updatedStudent == null)
                {
                    return NotFound($"Không tìm thấy học sinh ID: {id}");
                }
                return Ok(updatedStudent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi cập nhật học sinh với Id: {id}");
                return StatusCode(500, "Lỗi máy chủ nội bộ");
            }
        }
        // xóa sinh viên
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var deleted = await _studentService.DeleteStudentAsync(id);
                if (!deleted)
                {
                    return NotFound($"Không tìm thấy học sinh ID: {id}");
                }
                return NoContent(); // Trả về mã 204 No Content
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi xóa học sinh với Id: {id}");
                return StatusCode(500, "Lỗi máy chủ nội bộ");
            }
        }
    }


}
