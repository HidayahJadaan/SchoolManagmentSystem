using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;
using SchoolManagmentSystem.Repositries;

namespace SchoolManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {

        private readonly IDepartmentRepository _repo;


       public DepartmentsController(IDepartmentRepository repo) 
        {
            _repo = repo;
        }
        //============================
        [HttpGet]
        public IActionResult GetAllDepartments(string? search = null, string sortBy = "id", int page = 1, int pageSize = 10)
        {
            var result = _repo.GetAllDepartments(search, sortBy, page, pageSize);
            return Ok(result);
        }
        //====================================
        [HttpGet("GetDepartmentById/{id}")]
        public IActionResult GetDepartmentById(int id)
        {
            var result = _repo.GetDepartmentById(id);
            if (result == null)
            {
                return NotFound("Department not found");
            }
            return Ok(result);
        }
        //=========================================
        [HttpPost("AddDepartment")]
        [Authorize(Roles ="Admin")]
        public IActionResult AddDepartment([FromBody] DepartmentDTOs.DeparmentDTO dto)
        {
            var result = _repo.AddDepartment(dto);
            return Ok(result);
        }
        //=========================================
        [HttpPut("UpdateDepartment")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateDepartment([FromBody] DepartmentDTOs.DepartmentDTOUpdate dto)
        {
            var result = _repo.UpdateDepartment(dto);
            return Ok(result);
        }
        //=========================================
        [HttpDelete("DeleteDepartment/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteDepartment(int id)
        {
            var result = _repo.DeleteDepartment(id);
            return Ok(result);
        }







    }
}
