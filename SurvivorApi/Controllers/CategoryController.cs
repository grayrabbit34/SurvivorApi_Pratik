using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using SurvivorApi.Context;
using SurvivorApi.Entities;

namespace SurvivorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CategoryController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /api/categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryEntity>>> GetAll(CancellationToken ct)
        {
            // İstersen Competitors'ı da Include edebilirsin:
            // return await _db.Categories.Include(c => c.Competitors).ToListAsync(ct);
            var items = await _db.Categories.AsNoTracking().ToListAsync(ct);
            return Ok(items);
        }

        // GET: /api/categories/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryEntity>> GetById(int id, CancellationToken ct)
        {
            var entity = await _db.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        // POST: /api/categories
        [HttpPost]
        public async Task<ActionResult<CategoryEntity>> Create([FromBody] CategoryEntity model, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("Name is required.");

            // Id/CreatedDate/ModifiedDate gibi alanları EF yönetsin
            var entity = new CategoryEntity
            {
                Name = model.Name
            };

            await _db.Categories.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }

        // PUT: /api/categories/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryEntity model, CancellationToken ct)
        {
            var entity = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return NotFound();

            if (string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("Name is required.");

            entity.Name = model.Name;
            entity.ModifiedDate = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        // DELETE: /api/categories/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var entity = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return NotFound();

            entity.IsDeleted = true;                 // SOFT
            entity.ModifiedDate = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}
