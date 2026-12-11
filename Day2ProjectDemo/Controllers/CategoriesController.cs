using Microsoft.AspNetCore.Mvc;

namespace Day2ProjectDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        //
        private readonly MyContext _db;
        public CategoriesController(MyContext context)
        {
            _db = context;
        }
        //CRUD Operations Create , Read , Update , Delete
        //read All 
        // api/categories
        [HttpGet]
        public IActionResult Get()
        {
            var list = _db.Categories.ToList();
            if (list.Count == 0)
            {
                return NotFound("No Records Found");
            }
            return Ok(_db.Categories.ToList());
        }
        //Get by ID
        //api/categories/2
        [HttpGet("{id:int}")]
        //[Route("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _db.Categories.Find(id);
            if (category == null)
            {
                return NotFound("Category not found");
            }
            return Ok(category);
        }

    }
    // public CategoriesController()
    //    {
    //        IRead x = new ReadImage();
    //        IRead y = new ReadFile();
    //        IRead z = new ReadImage();
    //    }
    //public class ReadFile :IRead
    //{

    //}

    //public interface IRead
    //{

    //}
    //public class ReadImage :IRead
    //{

    //}
}
