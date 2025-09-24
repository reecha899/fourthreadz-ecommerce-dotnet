using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FourThreadz_group_project.Data;
using FourThreadz_group_project.Models;

namespace FourThreadz_group_project.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public CartController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = await _context.Carts
                .Include(c => c.Product)
                .ThenInclude(p => p.Category)
                .Where(c => c.UserID == userId)
                .ToListAsync();

            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // Get product to check stock
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                TempData["Error"] = "Product not found!";
                return RedirectToAction("Index");
            }

            // Check if product already exists in cart
            var existingCartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserID == userId && c.ProductID == productId);

            int newTotalQuantity;
            if (existingCartItem != null)
            {
                newTotalQuantity = existingCartItem.Quantity + quantity;
            }
            else
            {
                newTotalQuantity = quantity;
            }

            // Validate stock availability
            if (newTotalQuantity > product.StockQuantity)
            {
                TempData["Error"] = $"Cannot add {quantity} more items. Only {product.StockQuantity} items available in stock. You already have {existingCartItem?.Quantity ?? 0} in cart.";
                return RedirectToAction("Index");
            }

            if (existingCartItem != null)
            {
                existingCartItem.Quantity = newTotalQuantity;
            }
            else
            {
                var cartItem = new Cart
                {
                    UserID = userId,
                    ProductID = productId,
                    Quantity = quantity,
                    DateAdded = DateTime.Now
                };
                _context.Carts.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = "Product added to cart successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartId, int quantity)
        {
            var userId = _userManager.GetUserId(User);
            var cartItem = await _context.Carts
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.CartID == cartId && c.UserID == userId);
                
            if (cartItem != null)
            {
                if (quantity > 0)
                {
                    // Check stock availability
                    if (quantity > cartItem.Product.StockQuantity)
                    {
                        TempData["Error"] = $"Cannot set quantity to {quantity}. Only {cartItem.Product.StockQuantity} items available in stock.";
                        return RedirectToAction("Index");
                    }
                    cartItem.Quantity = quantity;
                }
                else
                {
                    _context.Carts.Remove(cartItem);
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartId)
        {
            var userId = _userManager.GetUserId(User);
            var cartItem = await _context.Carts.FindAsync(cartId);
            if (cartItem != null && cartItem.UserID == userId)
            {
                _context.Carts.Remove(cartItem);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Item removed from cart successfully!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            var userId = _userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(userId))
            {
                var cartItems = await _context.Carts
                    .Where(c => c.UserID == userId)
                    .ToListAsync();

                _context.Carts.RemoveRange(cartItems);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Cart cleared successfully!";
            }

            return RedirectToAction("Index");
        }
    }
} 