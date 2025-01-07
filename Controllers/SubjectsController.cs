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

        // PUT: api/Subjects/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSubject(int id, SubjectDTO subjectDTO)
        {
            if (id != subjectDTO.SubjectId)
            {
                return BadRequest();
            }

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
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/Subjects
        [HttpPost]
        public async Task<ActionResult<SubjectDTO>> PostSubject(SubjectDTO subjectDTO)
        {
            var subject = _mapper.Map<Subject>(subjectDTO);
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();

            subjectDTO.SubjectId = subject.SubjectId;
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
