
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCDemo.Models;

public class CategoryController : Controller
{
    private readonly SmartClinicContext _context;

    public CategoryController(SmartClinicContext context)
    {
        _context = context;
    }

    // GET: LKP_CATEGORYS
    public async Task<IActionResult> Index()
    {
        return View(await _context.lkp_Categories.ToListAsync());
    }

    // GET: LKP_CATEGORYS/Details/5
    public async Task<IActionResult> Details(int? categoryid)
    {
        if (categoryid == null)
        {
            return NotFound();
        }

        var lkp_category = await _context.lkp_Categories
            .FirstOrDefaultAsync(m => m.CategoryID == categoryid);
        if (lkp_category == null)
        {
            return NotFound();
        }

        return View(lkp_category);
    }

    // GET: LKP_CATEGORYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: LKP_CATEGORYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CategoryID,CategoryName,Description,IsDeleted")] lkp_Category lkp_category)
    {
        if (ModelState.IsValid)
        {
            _context.Add(lkp_category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(lkp_category);
    }

    // GET: LKP_CATEGORYS/Edit/5
    public async Task<IActionResult> Edit(int? categoryid)
    {
        if (categoryid == null)
        {
            return NotFound();
        }

        var lkp_category = await _context.lkp_Categories.FindAsync(categoryid);
        if (lkp_category == null)
        {
            return NotFound();
        }
        return View("~/Views/", lkp_category);
    }

    // POST: LKP_CATEGORYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? categoryid, [Bind("CategoryID,CategoryName,Description,IsDeleted")] lkp_Category lkp_category)
    {
        if (categoryid != lkp_category.CategoryID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(lkp_category);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Lkp_CategoryExists(lkp_category.CategoryID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(lkp_category);
    }

    // GET: LKP_CATEGORYS/Delete/5
    public async Task<IActionResult> Delete(int? categoryid)
    {
        if (categoryid == null)
        {
            return NotFound();
        }

        var lkp_category = await _context.lkp_Categories
            .FirstOrDefaultAsync(m => m.CategoryID == categoryid);
        if (lkp_category == null)
        {
            return NotFound();
        }

        return View(lkp_category);
    }

    // POST: LKP_CATEGORYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? categoryid)
    {
        var lkp_category = await _context.lkp_Categories.FindAsync(categoryid);
        if (lkp_category != null)
        {
            _context.lkp_Categories.Remove(lkp_category);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool Lkp_CategoryExists(int? categoryid)
    {
        return _context.lkp_Categories.Any(e => e.CategoryID == categoryid);
    }
}
