using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurvivorApi.Context;
using SurvivorApi.Entities;

namespace SurvivorApi.Controllers
{
    [ApiController]
    [Route("api/competitors")]
    public class CompetitorController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CompetitorController(AppDbContext db) => _db = db;

        // GET: /api/competitors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompetitorEntity>>> GetAll(CancellationToken ct)
        {
            var list = await _db.Competitors
                                .AsNoTracking()
                                .Include(c => c.Category)
                                .ToListAsync(ct);
            return Ok(list);
        }

        // GET: /api/competitors/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CompetitorEntity>> GetById(int id, CancellationToken ct)
        {
            var entity = await _db.Competitors
                                  .AsNoTracking()
                                  .Include(c => c.Category)
                                  .FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        // GET: /api/competitors/categories/{categoryId}
        [HttpGet("categories/{categoryId:int}")]
        public async Task<ActionResult<IEnumerable<CompetitorEntity>>> GetByCategory(int categoryId, CancellationToken ct)
        {
            var list = await _db.Competitors
                                .AsNoTracking()
                                .Where(x => x.CategoryId == categoryId)
                                .Include(c => c.Category)
                                .ToListAsync(ct);
            return Ok(list);
        }

        // POST: /api/competitors
        [HttpPost]
        public async Task<ActionResult<CompetitorEntity>> Create([FromBody] CompetitorEntity model, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName))
                return BadRequest("FirstName and LastName are required.");

            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == model.CategoryId, ct);
            if (!categoryExists) return BadRequest("CategoryId is invalid.");

            var entity = new CompetitorEntity
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                CategoryId = model.CategoryId
            };

            await _db.Competitors.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }

        // PUT: /api/competitors/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CompetitorEntity model, CancellationToken ct)
        {
            var entity = await _db.Competitors.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return NotFound();

            if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName))
                return BadRequest("FirstName and LastName are required.");

            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == model.CategoryId, ct);
            if (!categoryExists) return BadRequest("CategoryId is invalid.");

            entity.FirstName = model.FirstName;
            entity.LastName = model.LastName;
            entity.CategoryId = model.CategoryId;
            entity.ModifiedDate = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        // DELETE: /api/competitors/{id}  (SOFT DELETE)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var entity = await _db.Competitors.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return NotFound();

            entity.IsDeleted = true;
            entity.ModifiedDate = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}
