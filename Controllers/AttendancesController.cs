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
    public class AttendancesController : ControllerBase
    {
        private readonly IAttendanceRepository _repo;
        public AttendancesController(IAttendanceRepository repo) 
        { 
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll(int? studentId = null, int? courseId = null, bool? isPresent = null, string sortBy = "id", int page = 1, int pageSize = 10)
        {
            
            return Ok(_repo.GetAllAttendances(studentId, courseId, isPresent, sortBy, page, pageSize));
        }
        //=================================================
        [HttpGet("GetAttendanceById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetAttendanceById(id);
            if (data == null) return NotFound("Attendance not found");
            return Ok(data);
        }
        //=========================================
        [HttpPost("AddAttendance")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create([FromBody] AttendanceDTOs dto)
        {
            return 
            Ok(_repo.AddAttendance(dto));
        }
        //========================================
        [HttpPut("UpdateAttendance")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Update([FromBody] AttendanceDTOUpdate dto)
        { 
        return Ok(_repo.UpdateAttendance(dto));
        }
        //===========================================
        [HttpDelete("DeleteAttendance/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        { 
           return Ok(_repo.DeleteAttendance(id));
        }
    }






}

