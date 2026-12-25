using Microsoft.AspNetCore.Mvc;

namespace Day3DemoLab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        //DI 
        //Connection With Database AppDbContext
        private readonly AppDbContext _db;
        public CategoriesController(AppDbContext db)
        {
            _db = db;
        }

        //CRUD Operations
        //GET: api/categories
        //Sync OR   async/await
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategory()
        {
            var list = await _db.Categories.Include("Products").ToListAsync();
            return Ok(list);
        }

        //https://localhost:7082/api/Categories/1
        //https://localhost:7082/api/Categories/Smartphone
        //api/Categoeies/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Category>> GetCategoryById([FromRoute] int id)
        {
            var category = await _db.Categories.FindAsync(id);
            return Ok(category);
        }
        //api/Categoeies/SmartPhone
        [HttpGet("{name:alpha}")]
        public async Task<ActionResult<Category>> GetCategoryByName(string name)
        {
            var category = await _db.Categories.FirstOrDefaultAsync(c => c.Name == name);
            return Ok(category);
        }
        //POST: api/categories
        [HttpPost]
        public async Task<ActionResult> CreateCategory([FromForm] Category category)
        {
            if (ModelState.IsValid)
            {
                await _db.Categories.AddAsync(category);
                //to save changes in database we need to call SaveChangesAsync() method
                await _db.SaveChangesAsync();
                return CreatedAtAction(nameof(GetCategoryById), new { id = category.CategoryId }, category);
            }
            return BadRequest(ModelState);
        }
    }
}
