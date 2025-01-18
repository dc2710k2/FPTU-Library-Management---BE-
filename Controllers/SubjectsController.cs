using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD.Models;
using CRUD.DTO;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        private readonly FPTULibContext _context;
        private readonly IMapper _mapper;

        public SubjectsController(FPTULibContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Subjects
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubjectDTO>>> GetSubjects()
        {
            if (_context.Subjects == null)
            {
                return NotFound();
            }

            var subjects = await _context.Subjects.ToListAsync();
            var subjectDtos = _mapper.Map<List<SubjectDTO>>(subjects);
            return Ok(subjectDtos);
        }

        // GET: api/Subjects/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SubjectDTO>> GetSubject(int id)
        {
            if (_context.Subjects == null)
            {
                return NotFound();
            }

            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            var subjectDto = _mapper.Map<SubjectDTO>(subject);
            return Ok(subjectDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutSubject(int id, SubjectDTO subjectDTO)
        {
            if (id != subjectDTO.SubjectId)
            {
                return BadRequest("Id không khớp với SubjectId trong dữ liệu đầu vào.");
            }

            // Kiểm tra dữ liệu đầu vào
            if (subjectDTO == null)
            {
                return BadRequest("Dữ liệu đầu vào không được để trống.");
            }

            if (string.IsNullOrEmpty(subjectDTO.SubjectCode))
            {
                return BadRequest("SubjectCode không được để trống.");
            }

            if (string.IsNullOrEmpty(subjectDTO.SubjectName))
            {
                return BadRequest("SubjectName không được để trống.");
            }

            // Kiểm tra trùng SubjectName
            var existingSubjectByName = await _context.Subjects
                .FirstOrDefaultAsync(s => s.SubjectName == subjectDTO.SubjectName && s.SubjectId != id);
            if (existingSubjectByName != null)
            {
                return Conflict("SubjectName đã tồn tại. Vui lòng chọn tên khác.");
            }

            // Kiểm tra trùng SubjectCode
            var existingSubjectByCode = await _context.Subjects
                .FirstOrDefaultAsync(s => s.SubjectCode == subjectDTO.SubjectCode && s.SubjectId != id);
            if (existingSubjectByCode != null)
            {
                return Conflict("SubjectCode đã tồn tại. Vui lòng chọn mã khác.");
            }

            // Ánh xạ từ SubjectDTO sang Subject và cập nhật
            var subject = _mapper.Map<Subject>(subjectDTO);
            _context.Entry(subject).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Subjects.Any(e => e.SubjectId == id))
                {
                    return NotFound("Không tìm thấy Subject để cập nhật.");
                }
                throw;
            }

            return NoContent();
        }


        [HttpPost]
        public async Task<ActionResult<SubjectDTO>> PostSubject(SubjectDTO subjectDTO)
        {
            // Kiểm tra dữ liệu đầu vào
            if (subjectDTO == null)
            {
                return BadRequest("Dữ liệu đầu vào không được để trống.");
            }

            if (string.IsNullOrEmpty(subjectDTO.SubjectCode))
            {
                return BadRequest("SubjectCode không được để trống.");
            }

            if (string.IsNullOrEmpty(subjectDTO.SubjectName))
            {
                return BadRequest("SubjectName không được để trống.");
            }

            // Kiểm tra trùng SubjectName
            var existingSubjectByName = await _context.Subjects
                .FirstOrDefaultAsync(s => s.SubjectName == subjectDTO.SubjectName);
            if (existingSubjectByName != null)
            {
                return Conflict("SubjectName đã tồn tại. Vui lòng chọn tên khác.");
            }

            // Kiểm tra trùng SubjectCode
            var existingSubjectByCode = await _context.Subjects
                .FirstOrDefaultAsync(s => s.SubjectCode == subjectDTO.SubjectCode);
            if (existingSubjectByCode != null)
            {
                return Conflict("SubjectCode đã tồn tại. Vui lòng chọn mã khác.");
            }

            // Ánh xạ từ SubjectDTO sang Subject và thêm mới
            var subject = _mapper.Map<Subject>(subjectDTO);
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();

            subjectDTO.SubjectId = subject.SubjectId; // Gán SubjectId sau khi lưu
            return CreatedAtAction(nameof(GetSubject), new { id = subject.SubjectId }, subjectDTO);
        }


        // DELETE: api/Subjects/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpGet("Search")]
        public async Task<IActionResult> SearchSubjects([FromQuery] string searchType, [FromQuery] string searchValue)
        {
            if (string.IsNullOrEmpty(searchType) || string.IsNullOrEmpty(searchValue))
            {
                return BadRequest("Both searchType and searchValue are required.");
            }

            // Trim leading and trailing spaces from the searchValue
            searchValue = searchValue.Trim();

            IQueryable<Subject> query = _context.Subjects;

            switch (searchType.ToLower())
            {
                case "id":
                    if (int.TryParse(searchValue, out int id))
                    {
                        query = query.Where(s => s.SubjectId == id);
                    }
                    else
                    {
                        return BadRequest("Invalid id format.");
                    }
                    break;

                case "code":
                    query = query.Where(s => s.SubjectCode != null &&
                                             s.SubjectCode.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "name":
                    query = query.Where(s => s.SubjectName != null &&
                                             s.SubjectName.ToLower().Contains(searchValue.ToLower()));
                    break;

                default:
                    return BadRequest("Invalid searchType. Valid values are: id, code, name.");
            }

            var subjects = await query.ToListAsync();

            if (!subjects.Any())
            {
                return NotFound("No subjects found matching the criteria.");
            }

            var subjectDtos = _mapper.Map<List<SubjectDTO>>(subjects); // Map Subject to SubjectDTO
            return Ok(subjectDtos);
        }



        private bool SubjectExists(int id)
        {
            return (_context.Subjects?.Any(e => e.SubjectId == id)).GetValueOrDefault();
        }
    }
}
