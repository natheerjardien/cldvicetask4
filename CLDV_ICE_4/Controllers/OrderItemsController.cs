using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CLDV_ICE_4.Models;

namespace CLDV_ICE_4.Controllers
{
    public class OrderItemsController : Controller
    {
        private readonly LemonTreeContext _context;

        public OrderItemsController(LemonTreeContext context)
        {
            _context = context;
        }

        // GET: OrderItems
        public async Task<IActionResult> Index()
        {
            var lemonTreeContext = _context.Order_Items.Include(o => o.Orders).Include(o => o.Products);
            return View(await lemonTreeContext.ToListAsync());
        }

        // GET: OrderItems/Details/5
        public async Task<IActionResult> ItemDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order_Items = await _context.Order_Items
                .Include(o => o.Orders)
                .Include(o => o.Products)
                .FirstOrDefaultAsync(m => m.order_item_id == id);
            if (order_Items == null)
            {
                return NotFound();
            }

            return View(order_Items);
        }

        // GET: OrderItems/Create
        public IActionResult AddItem()
        {
            ViewData["order_id"] = new SelectList(_context.Orders, "order_id", "order_id");
            ViewData["product_id"] = new SelectList(_context.products, "product_id", "product_id");

            return View();
        }

        // POST: OrderItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem([Bind("order_item_id,order_id,product_id,quantity,price_at_purchase")] Order_Items order_Items)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.products.FindAsync(order_Items.product_id);

                if (product != null)
                {
                    order_Items.price_at_purchase = product.price; // shows the products price
                }

                // Check if the product has enough quantity for the order
                if (product.stock_quantity >= order_Items.quantity)
                {
                    // Reduce the quantity amount in the products table then update it
                    product.stock_quantity = product.stock_quantity - order_Items.quantity;
                    _context.Update(product);

                    _context.Add(order_Items);
                    TempData["SuccessMessage"] = "Order item added successfully!";
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }



                return RedirectToAction(nameof(Index));
            }

            ViewData["order_id"] = new SelectList(_context.Orders, "order_id", "order_id", order_Items.order_id);
            ViewData["product_id"] = new SelectList(_context.products, "product_id", "product_id", order_Items.product_id);

            return View(order_Items);
        }

        // GET: OrderItems/Edit/5
        public async Task<IActionResult> EditItem(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order_Items = await _context.Order_Items.FindAsync(id);

            if (order_Items == null)
            {
                return NotFound();
            }

            ViewData["order_id"] = new SelectList(_context.Orders, "order_id", "order_id", order_Items.order_id);
            ViewData["product_id"] = new SelectList(_context.products, "product_id", "product_id", order_Items.product_id);

            return View(order_Items);
        }

        // POST: OrderItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItem(int id, [Bind("order_item_id,order_id,product_id,quantity,price_at_purchase")] Order_Items order_Items)
        {
            if (id != order_Items.order_item_id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order_Items);
                    TempData["SuccessMessage"] = "Order item updated successfully!";
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Order_ItemsExists(order_Items.order_item_id))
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

            ViewData["order_id"] = new SelectList(_context.Orders, "order_id", "order_id", order_Items.order_id);
            ViewData["product_id"] = new SelectList(_context.products, "product_id", "product_id", order_Items.product_id);

            return View(order_Items);
        }

        // GET: OrderItems/Delete/5
        public async Task<IActionResult> DeleteItem(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order_Items = await _context.Order_Items
                .Include(o => o.Orders)
                .Include(o => o.Products)
                .FirstOrDefaultAsync(m => m.order_item_id == id);

            if (order_Items == null)
            {
                return NotFound();
            }

            return View(order_Items);
        }

        // POST: OrderItems/Delete/5
        [HttpPost, ActionName("DeleteItem")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order_Items = await _context.Order_Items.FindAsync(id);

            if (order_Items != null)
            {
                _context.Order_Items.Remove(order_Items);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Order item deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private bool Order_ItemsExists(int id)
        {
            return _context.Order_Items.Any(e => e.order_item_id == id);
        }
    }
}
