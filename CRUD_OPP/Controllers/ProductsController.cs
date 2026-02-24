
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD_OPP.Data;
using CRUD_OPP.Models;
using Microsoft.Data.SqlClient;

namespace CRUD_OPP.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        //  Helper Method → Check Login
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("UserEmail") != null;
        }


        // =========================READ (INDEX) with Pagination + Search + Shorting===================================
        public async Task<IActionResult> Index(string searchString, string sortOrder, int page = 1)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "User");

            int pageSize = 6;

            // Store current values for View
            sortOrder ??= "name_asc";
            ViewBag.CurrentSort = sortOrder;

            ViewBag.SearchString = searchString;
            ViewBag.CurrentPage = page;

            // Toggle logic for Price sorting
            ViewBag.PriceSortParam = sortOrder == "price_asc" ? "price_desc" : "price_asc";

            var query = _context.Products.AsQueryable();

            // 🔎 Search Filter
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.Name.Contains(searchString));
            }

            // 🔥 Sorting Logic
            switch (sortOrder)
            {
                case "price_asc":
                    query = query.OrderBy(p => p.Price);
                    break;

                case "price_desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;

                case "name_desc":
                    query = query.OrderByDescending(p => p.Name);
                    break;

                case "name_asc":
                    query = query.OrderBy(p => p.Name);
                    break;

                default:
                    query = query.OrderBy(p => p.Name); // Default sorting
                    break;
            }

            // Total count after filtering
            var totalItems = await query.CountAsync();

            // Pagination
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(products);
        }

        // --------------------------- CREATE ----------------------------

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "User");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "User");

            if (ModelState.IsValid)
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_CreateProduct @Name, @Price, @Quantity, @IsActive, @MailId, @IsSelected",
                    new SqlParameter("@Name", (object?)product.Name ?? DBNull.Value),
                    new SqlParameter("@Price", product.Price),
                    new SqlParameter("@Quantity", product.Quantity),
                    new SqlParameter("@IsActive", product.IsActive),
                    new SqlParameter("@MailId", (object?)product.MailId ?? DBNull.Value),
                    new SqlParameter("@IsSelected", product.IsSelected)
                );

                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }


        // ==============================  EDIT  ==============================

        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "User");

            if (id == null)
                return NotFound();

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "User");

            if (id != product.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_UpdateProduct @Id, @Name, @Price, @Quantity, @IsActive, @MailId, @IsSelected",
                    new SqlParameter("@Id", product.Id),
                    new SqlParameter("@Name", (object?)product.Name ?? DBNull.Value),
                    new SqlParameter("@Price", product.Price),
                    new SqlParameter("@Quantity", product.Quantity),
                    new SqlParameter("@IsActive", product.IsActive),
                    new SqlParameter("@MailId", (object?)product.MailId ?? DBNull.Value),
                    new SqlParameter("@IsSelected", product.IsSelected)
                );

                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // =============================  DELETE  ===============================

        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "User");

            if (id == null)
                return NotFound();

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "User");

            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC dbo.sp_DeleteProduct @Id={id}"
            );

            return RedirectToAction(nameof(Index));
        }

     
        // ==============================  DETAILS  ==============================

        public async Task<IActionResult> Details(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "User");

            var products = await _context.Products
                .FromSqlInterpolated(
                    $@"EXEC dbo.sp_DetailsProduct @Id={id}"
                )
                .ToListAsync();

            var product = products.FirstOrDefault();

            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}