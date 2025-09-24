using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FourThreadz_group_project.Data;
using FourThreadz_group_project.Models;
using FourThreadz_group_project.ViewModels;

namespace FourThreadz_group_project.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public OrderController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Checkout()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = await _context.Carts
                .Include(c => c.Product)
                .Where(c => c.UserID == userId)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Message"] = "Your cart is empty!";
                return RedirectToAction("Index", "Cart");
            }

            var totalAmount = cartItems.Sum(c => c.Product.Price * c.Quantity);

            var checkoutViewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                TotalAmount = totalAmount
            };

            return View(checkoutViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                var cartItems = await _context.Carts
                    .Include(c => c.Product)
                    .Where(c => c.UserID == userId)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    TempData["Message"] = "Your cart is empty!";
                    return RedirectToAction("Index", "Cart");
                }

                var totalAmount = cartItems.Sum(c => c.Product.Price * c.Quantity);

                // Create order
                var order = new Order
                {
                    UserID = userId,
                    OrderDate = DateTime.Now,
                    ShippingAddress = model.ShippingAddress,
                    ShipCity = model.ShipCity,
                    ShipState = model.ShipState,
                    ShipZip = model.ShipZip,
                    ShipCountry = model.ShipCountry,
                    TotalAmount = totalAmount,
                    CreatedAt = DateTime.Now
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Create order items
                foreach (var cartItem in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderID = order.OrderID,
                        ProductID = cartItem.ProductID,
                        Quantity = cartItem.Quantity,
                        Price = cartItem.Product.Price,
                        CreatedAt = DateTime.Now
                    };

                    _context.OrderItems.Add(orderItem);

                    // Update product stock
                    cartItem.Product.StockQuantity -= cartItem.Quantity;
                }

                // Create payment record
                var payment = new Payment
                {
                    UserID = userId,
                    OrderID = order.OrderID,
                    PaymentMethod = model.PaymentMethod,
                    PaymentStatus = "Completed",
                    Amount = totalAmount,
                    TransactionDate = DateTime.Now
                };

                _context.Payments.Add(payment);

                // Clear cart
                _context.Carts.RemoveRange(cartItems);

                await _context.SaveChangesAsync();

                TempData["OrderID"] = order.OrderID;
                return RedirectToAction("OrderConfirmation");
            }

            // If we got this far, something failed, redisplay form
            var cartItemsForView = await _context.Carts
                .Include(c => c.Product)
                .Where(c => c.UserID == userId)
                .ToListAsync();

            model.CartItems = cartItemsForView;
            model.TotalAmount = cartItemsForView.Sum(c => c.Product.Price * c.Quantity);

            return View(model);
        }

        public IActionResult OrderConfirmation()
        {
            if (TempData["OrderID"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.OrderID = TempData["OrderID"];
            return View();
        }

        public async Task<IActionResult> MyOrders()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.Category)
                .Where(o => o.UserID == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(o => o.OrderID == id && o.UserID == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
} 