using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FourThreadz_group_project.Data;
using FourThreadz_group_project.ViewModels;
using FourThreadz_group_project.Models;

namespace FourThreadz_group_project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Get featured products (first 6 products)
            ViewBag.FeaturedProducts = await _context.Products
                .Include(p => p.Category)
                .Take(6)
                .ToListAsync();

            return View();
        }

        public async Task<IActionResult> Shop(int? categoryId, string searchString, decimal? minPrice, decimal? maxPrice, int page = 1)
        {
            const int pageSize = 12; // Show 12 products per page
            var products = _context.Products.Include(p => p.Category).AsQueryable();

            // Apply filters
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryID == categoryId);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.ProductName.Contains(searchString) || p.ShortDescription.Contains(searchString));
            }

            if (minPrice.HasValue)
            {
                products = products.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                products = products.Where(p => p.Price <= maxPrice.Value);
            }

            // Get categories for filter dropdown
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchString = searchString;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.CurrentPage = page;

            // Create paginated list
            var paginatedProducts = await PaginatedList<Product>.CreateAsync(products, page, pageSize);

            return View(paginatedProducts);
        }

        public async Task<IActionResult> ProductDetails(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Debug()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                ViewBag.UserName = User.Identity.Name;
                ViewBag.IsAdmin = User.IsInRole("Admin");
                ViewBag.Roles = string.Join(", ", User.Claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).Select(c => c.Value));
                ViewBag.AllClaims = User.Claims.Select(c => $"{c.Type}: {c.Value}").ToList();
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Here you would typically send an email or save to database
                TempData["Message"] = "Thank you for your message! We'll get back to you soon.";
                return RedirectToAction("Contact");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int productId, int rating, string comment)
        {
            if (!User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Login", "Account");
            }

            if (rating < 1 || rating > 5)
            {
                TempData["Error"] = "Invalid rating value.";
                return RedirectToAction("ProductDetails", new { id = productId });
            }

            if (string.IsNullOrWhiteSpace(comment))
            {
                TempData["Error"] = "Comment is required.";
                return RedirectToAction("ProductDetails", new { id = productId });
            }

            try
            {
                // Get the current user
                var userEmail = User.Identity.Name;
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

                if (user == null)
                {
                    TempData["Error"] = "User not found.";
                    return RedirectToAction("ProductDetails", new { id = productId });
                }

                // Check if user already reviewed this product
                var existingReview = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.UserID == user.Id && r.ProductID == productId);

                if (existingReview != null)
                {
                    // Update existing review
                    existingReview.Rating = rating;
                    existingReview.Comment = comment;
                    existingReview.ReviewDate = DateTime.Now;
                }
                else
                {
                    // Create new review
                    var review = new Review
                    {
                        UserID = user.Id,
                        ProductID = productId,
                        Rating = rating,
                        Comment = comment,
                        ReviewDate = DateTime.Now
                    };

                    _context.Reviews.Add(review);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Review submitted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding review for product {ProductId}", productId);
                TempData["Error"] = "An error occurred while submitting your review. Please try again.";
            }

            return RedirectToAction("ProductDetails", new { id = productId });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
