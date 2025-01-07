using AutoMapper;
using CRUD.DTO;
using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoragesController : ControllerBase
    {
        private readonly FPTULibContext _context;
        private readonly IMapper _mapper;

        public StoragesController(FPTULibContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Storages
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StorageDTO>>> GetStorages()
        {
            if (_context.Storages == null)
            {
                return NotFound();
            }

            var storages = await _context.Storages.Include(s => s.Library).ToListAsync();
            return _mapper.Map<List<StorageDTO>>(storages);
        }

        // GET: api/Storages/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StorageDTO>> GetStorage(int id)
        {
            if (_context.Storages == null)
            {
                return NotFound();
            }

            var storage = await _context.Storages.Include(s => s.Library).FirstOrDefaultAsync(s => s.StorageId == id);
            if (storage == null)
            {
                return NotFound();
            }

            return _mapper.Map<StorageDTO>(storage);
        }

        // PUT: api/Storages/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStorage(int id, StorageDTO storageDTO)
        {
            if (id != storageDTO.StorageId)
            {
                return BadRequest();
            }

            var storage = await _context.Storages.FindAsync(id);
            if (storage == null)
            {
                return NotFound();
            }

            _mapper.Map(storageDTO, storage);

            _context.Entry(storage).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StorageExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Storages
        [HttpPost]
        public async Task<ActionResult<StorageDTO>> PostStorage(StorageDTO storageDTO)
        {
            if (_context.Storages == null)
            {
                return Problem("Entity set 'FPTULibContext.Storages' is null.");
            }

            var storage = _mapper.Map<Storage>(storageDTO);
            _context.Storages.Add(storage);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (StorageExists(storage.StorageId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            storageDTO.StorageId = storage.StorageId;
            return CreatedAtAction("GetStorage", new { id = storage.StorageId }, storageDTO);
        }

        // DELETE: api/Storages/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStorage(int id)
        {
            if (_context.Storages == null)
            {
                return NotFound();
            }

            var storage = await _context.Storages.FindAsync(id);
            if (storage == null)
            {
                return NotFound();
            }

            _context.Storages.Remove(storage);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //Search
        [HttpGet("Search")]
        public async Task<IActionResult> SearchStorages([FromQuery] string searchType, [FromQuery] string searchValue)
        {
            if (string.IsNullOrEmpty(searchType) || string.IsNullOrEmpty(searchValue))
            {
                return BadRequest("Both searchType and searchValue are required.");
            }
            searchValue = searchValue.Trim();

            IQueryable<Storage> query = _context.Storages.Include(s => s.Library);

            switch (searchType.ToLower())
            {
                case "id":
                    if (int.TryParse(searchValue, out int id))
                    {
                        query = query.Where(s => s.StorageId == id);
                    }
                    else
                    {
                        return BadRequest("Invalid id format.");
                    }
                    break;

                case "name":
                    query = query.Where(s => s.Name != null && s.Name.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "location":
                    query = query.Where(s => s.Location != null && s.Location.ToLower().Contains(searchValue.ToLower()));
                    break;

                default:
                    return BadRequest("Invalid searchType. Valid values are: id, name, location.");
            }

            var storages = await query.ToListAsync();

            if (!storages.Any())
            {
                return NotFound("No storages found matching the criteria.");
            }

            var storageDtos = _mapper.Map<List<StorageDTO>>(storages);  // Ánh xạ từ Storage sang StorageDTO
            return Ok(storageDtos);
        }





        private bool StorageExists(int id)
        {
            return (_context.Storages?.Any(e => e.StorageId == id)).GetValueOrDefault();
        }
    }
}
