using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Repositries;

namespace SchoolManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExamsController : ControllerBase
    {
        private readonly IExamRepository _repo;

        public ExamsController(IExamRepository repo)
        {
            _repo = repo;
        }
        //=========================================
        [HttpGet]
        public IActionResult GetAll(string? search = null, int? courseId = null, string sortBy = "id", int page = 1, int pageSize = 10)
        {
            return Ok(_repo.GetAllExams(search, courseId, sortBy, page, pageSize));
        }
        //============================================
        [HttpGet("GetExamById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetExamById(id);
            if (data == null)
            {
                return NotFound("Exam not found");
            }
            return Ok(data);
        }
        //=============================================
        [HttpPost("AddExam")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create([FromBody] ExamDTOs dto)
        {
            return Ok(_repo.AddExam(dto));
        }
        //========================================
        [HttpPut("UpdateExam")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Update([FromBody] ExamDTOUpdate dto)
        {
            return Ok(_repo.UpdateExam(dto));
        }
        //====================================
        [HttpDelete("DeleteExam/{id}")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Delete(int id)
        {
            return Ok(_repo.DeleteExam(id));
        }

    }
    }
