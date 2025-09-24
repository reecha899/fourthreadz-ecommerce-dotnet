using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FourThreadz_group_project.Data;
using FourThreadz_group_project.Models;

namespace FourThreadz_group_project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount);

            return View();
        }

        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }

        // Product Management
        public async Task<IActionResult> CreateProduct()
        {
            var categories = await _context.Categories.ToListAsync();
            Console.WriteLine($"Found {categories.Count} categories:");
            foreach (var cat in categories)
            {
                Console.WriteLine($"  CategoryID: {cat.CategoryID}, Name: {cat.CategoryName}");
            }
            
            ViewBag.Categories = categories;
            return View(new Product()); // Return a new Product model
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product, IFormFile imageFile)
        {
            try
            {
                Console.WriteLine("=== PRODUCT CREATION STARTED ===");
                Console.WriteLine($"Product Name: {product.ProductName}");
                Console.WriteLine($"Product Description: {product.ShortDescription}");
                Console.WriteLine($"Product Price: {product.Price}");
                Console.WriteLine($"Product Stock: {product.StockQuantity}");
                Console.WriteLine($"Product CategoryID: {product.CategoryID}");
                Console.WriteLine($"ImageFile: {imageFile?.FileName}, Length: {imageFile?.Length}");

                // Handle image upload
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique filename
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Save the file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Set the image URL
                product.ImageURL = "/images/products/" + fileName;
                product.DateAdded = DateTime.Now;
                product.CreatedAt = DateTime.Now;

                Console.WriteLine($"Adding product to database: {product.ProductName}");
                _context.Add(product);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Product saved successfully with ID: {product.ProductID}");
                Console.WriteLine("=== PRODUCT CREATION COMPLETED ===");

                TempData["Message"] = "Product created successfully!";
                return RedirectToAction("Products");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR creating product: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                ViewBag.DebugInfo = $"Error: {ex.Message}";
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(product);
            }
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(int id, Product product, IFormFile? imageFile)
        {
            try
            {
                Console.WriteLine("=== PRODUCT EDIT STARTED ===");
                Console.WriteLine($"EditProduct POST called for ID: {id}");
                Console.WriteLine($"Product data received: Name={product.ProductName}, Description={product.ShortDescription}");
                Console.WriteLine($"Product CategoryID: {product.CategoryID}");
                Console.WriteLine($"ImageFile: {imageFile?.FileName}, Length: {imageFile?.Length}");
                
                if (id != product.ProductID)
                {
                    Console.WriteLine($"ID mismatch: {id} != {product.ProductID}");
                    return NotFound();
                }

                // Handle image upload if new image is provided
                if (imageFile != null && imageFile.Length > 0)
                {
                    Console.WriteLine($"New image uploaded: {imageFile.FileName}, Size: {imageFile.Length}");
                    
                    // Validate file type
                    var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
                    if (!allowedTypes.Contains(imageFile.ContentType.ToLower()))
                    {
                        ViewBag.Categories = await _context.Categories.ToListAsync();
                        ViewBag.DebugInfo = "Invalid image file type. Please select JPG, PNG, or GIF.";
                        return View(product);
                    }

                    // Validate file size (5MB)
                    if (imageFile.Length > 5 * 1024 * 1024)
                    {
                        ViewBag.Categories = await _context.Categories.ToListAsync();
                        ViewBag.DebugInfo = "Image file too large. Maximum size is 5MB.";
                        return View(product);
                    }

                    // Create uploads directory if it doesn't exist
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Generate unique filename
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    // Save the file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    // Set the new image URL
                    product.ImageURL = "/images/products/" + fileName;
                    Console.WriteLine($"New image saved: {product.ImageURL}");
                }
                // If no new image uploaded, keep the existing one
                else
                {
                    Console.WriteLine("No new image uploaded, preserving existing image");
                    
                    // Get the existing product to preserve the image and original dates
                    var existingProduct = await _context.Products.FindAsync(id);
                    if (existingProduct != null)
                    {
                        product.ImageURL = existingProduct.ImageURL;
                        product.CreatedAt = existingProduct.CreatedAt; // Preserve original creation date
                        Console.WriteLine($"Preserved existing image: {product.ImageURL}");
                    }
                }

                Console.WriteLine($"About to update product: ID={product.ProductID}, Name={product.ProductName}, Description={product.ShortDescription}");
                
                // Get the existing product from context to avoid tracking conflicts
                var trackedProduct = await _context.Products.FindAsync(id);
                if (trackedProduct != null)
                {
                    // Update the existing product's properties
                    trackedProduct.ProductName = product.ProductName;
                    trackedProduct.ShortDescription = product.ShortDescription;
                    trackedProduct.LongDescription = product.LongDescription;
                    trackedProduct.Price = product.Price;
                    trackedProduct.StockQuantity = product.StockQuantity;
                    trackedProduct.CategoryID = product.CategoryID;
                    
                    // Update image if new one was uploaded
                    if (product.ImageURL != trackedProduct.ImageURL)
                    {
                        trackedProduct.ImageURL = product.ImageURL;
                    }
                    
                    Console.WriteLine($"Updated existing product properties");
                }
                else
                {
                    Console.WriteLine($"Product with ID {id} not found in database");
                    ViewBag.Categories = await _context.Categories.ToListAsync();
                    ViewBag.DebugInfo = "Product not found in database";
                    return View(product);
                }
                
                var result = await _context.SaveChangesAsync();
                
                Console.WriteLine($"SaveChanges result: {result} rows affected");
                Console.WriteLine("=== PRODUCT EDIT COMPLETED ===");
                
                TempData["Message"] = "Product updated successfully!";
                return RedirectToAction("Products");
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine($"Concurrency exception: {ex.Message}");
                if (!ProductExists(product.ProductID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR editing product: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                ViewBag.Categories = await _context.Categories.ToListAsync();
                ViewBag.DebugInfo = $"Error updating product: {ex.Message}";
                return View(product);
            }
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("DeleteProduct")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProductConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Product deleted successfully!";
            }

            return RedirectToAction("Products");
        }

        // Category Management
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                category.CreatedAt = DateTime.Now;
                _context.Add(category);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Category created successfully!";
                return RedirectToAction("Categories");
            }
            return View(category);
        }

        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, Category category)
        {
            if (id != category.CategoryID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Category updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.CategoryID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Categories");
            }
            return View(category);
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("DeleteCategory")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategoryConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Category deleted successfully!";
            }

            return RedirectToAction("Categories");
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductID == id);
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.CategoryID == id);
        }
    }
} 