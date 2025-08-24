using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductSearch.Data;
using ProductSearch.Models;

namespace ProductSearch.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) => _db = db;

        /// <summary>
        /// Generates N fake products (default 1000) and stores them in DB.
        /// Optional query params: count (int), seed (int)
        /// </summary>
        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromQuery] int count = 1000, [FromQuery] int? seed = null)
        {
            var rnd = seed.HasValue ? new Random(seed.Value) : new Random();

            string[] categories = new[] { "Electronics", "Clothing", "Home", "Sports", "Books", "Toys", "Beauty", "Outdoors", "Automotive", "Grocery" };
            string[] brands = new[] { "Acme", "Globex", "Soylent", "Initech", "Umbrella", "Stark", "Wayne", "Wonka" };
            string[] colors = new[] { "Red", "Blue", "Green", "Black", "White", "Gray", "Yellow", "Purple" };
            string[] sizes = new[] { "XS", "S", "M", "L", "XL", "XXL" };

            var products = new List<Product>(capacity: count);

            for (int i = 0; i < count; i++)
            {
                var nameIdx = rnd.Next(0, categories.Length);
                var brandIdx = rnd.Next(0, brands.Length);
                var colorIdx = rnd.Next(0, colors.Length);
                var sizeIdx = rnd.Next(0, sizes.Length);

                products.Add(new Product
                {
                    Name = $"{categories[nameIdx]} Item {rnd.Next(10000, 99999)}",
                    Description = $"High-quality {categories[nameIdx].ToLower()} product from {brands[brandIdx]} with features like durability and great value.",
                    Category = categories[nameIdx],
                    Brand = brands[brandIdx],
                    Price = Math.Round((decimal)(rnd.NextDouble() * 999.0 + 1.0), 2),
                    StockQuantity = rnd.Next(0, 1000),
                    SKU = $"{brands[brandIdx].Substring(0, Math.Min(3, brands[brandIdx].Length)).ToUpper()}-{rnd.Next(100000, 999999)}",
                    ReleaseDate = DateTime.UtcNow.AddDays(-rnd.Next(0, 365 * 5)),
                    AvailabilityStatus = rnd.Next(0, 2) == 1,
                    CustomerRating = Math.Round(rnd.NextDouble() * 5, 2),
                    AvailableColor = colors[colorIdx],
                    AvailableSize = sizes[sizeIdx]
                });
            }

            await _db.Products.AddRangeAsync(products);
            await _db.SaveChangesAsync();
            return Ok(new { inserted = count });
        }

        /// <summary>
        /// Returns products with optional pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var query = _db.Products
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            var items = await query.AsNoTracking().ToListAsync();
            var total = await _db.Products.CountAsync();

            return Ok(new { page, pageSize, total, items });
        }

        /// <summary>
        /// Searches across multiple fields. Matches strings by Contains (case-insensitive).
        /// For numeric/date fields, tries to parse the query and match appropriately.
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return await GetAll(page, pageSize);
            }

            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 200);

            string q = query.Trim().ToLower();

            // Parse helpers
            bool hasBool = q is "true" or "false" or "available" or "in stock" or "unavailable" or "out of stock";
            bool? boolVal = q switch
            {
                "true" or "available" or "in stock" => true,
                "false" or "unavailable" or "out of stock" => false,
                _ => null
            };

            bool hasNumber = decimal.TryParse(q, out var numberVal);
            bool hasInt = int.TryParse(q, out var intVal);
            bool hasDouble = double.TryParse(q, out var doubleVal);
            bool hasDate = DateTime.TryParse(q, out var dateVal);

            var products = _db.Products.AsQueryable();

            products = products.Where(p =>
                EF.Functions.Like(p.Name.ToLower(), $"%{q}%") ||
                EF.Functions.Like(p.Description.ToLower(), $"%{q}%") ||
                EF.Functions.Like(p.Category.ToLower(), $"%{q}%") ||
                EF.Functions.Like(p.Brand.ToLower(), $"%{q}%") ||
                EF.Functions.Like(p.SKU.ToLower(), $"%{q}%") ||
                EF.Functions.Like(p.AvailableColor.ToLower(), $"%{q}%") ||
                EF.Functions.Like(p.AvailableSize.ToLower(), $"%{q}%")
                || (hasBool && p.AvailabilityStatus == boolVal)
                || (hasNumber && p.Price == numberVal)
                || (hasInt && p.StockQuantity == intVal)
                || (hasDouble && Math.Abs(p.CustomerRating - doubleVal) < 0.001)
                || (hasDate && p.ReleaseDate.Date == dateVal.Date)
            );

            var total = await products.CountAsync();
            var items = await products
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            return Ok(new { page, pageSize, total, items });
        }
    }
}
