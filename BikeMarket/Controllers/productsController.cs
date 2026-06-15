using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BikeMarket.Data;
using BikeMarket.Models;
using Microsoft.AspNetCore.Authorization;

namespace BikeMarket.Controllers
{
    public class productsController : Controller
    {
        private readonly BikeMarketDbContext _context;

        public productsController(BikeMarketDbContext context)
        {
            _context = context;
        }

        // GET: products
        // Поиск, сортировка и фильтрация работают через query-параметры в реальном времени
        // (без нажатия кнопки "Найти") — форма отправляется через onchange
        public async Task<IActionResult> Index(string search, string sort, string filter)
        {
            var products = _context.products.AsQueryable();

            // Поиск одновременно по нескольким текстовым полям
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p =>
                    p.product_name.Contains(search) ||
                    p.manufacturer.Contains(search) ||
                    p.supplier.Contains(search) ||
                    p.product_type.Contains(search));
            }

            // Фильтр по диапазонам скидки
            if (!string.IsNullOrEmpty(filter))
            {
                if (filter == "0-11") products = products.Where(p => p.current_discount >= 0 && p.current_discount < 12);
                else if (filter == "12-18") products = products.Where(p => p.current_discount >= 12 && p.current_discount < 19);
                else if (filter == "19+") products = products.Where(p => p.current_discount >= 19);
            }

            // Сортировка по выбранному полю (цена/количество/скидка)
            switch (sort)
            {
                case "price_asc": products = products.OrderBy(p => p.price); break;
                case "price_desc": products = products.OrderByDescending(p => p.price); break;
                case "stock_asc": products = products.OrderBy(p => p.quantity_in_stock); break;
                case "stock_desc": products = products.OrderByDescending(p => p.quantity_in_stock); break;
                case "discount_asc": products = products.OrderBy(p => p.current_discount); break;
                case "discount_desc": products = products.OrderByDescending(p => p.current_discount); break;
            }

            ViewBag.Search = search;
            ViewBag.Sort = sort;
            ViewBag.Filter = filter;

            return View(await products.ToListAsync());
        }

        // GET: products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.products
                .FirstOrDefaultAsync(m => m.id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: products/Create
        // Только администратор может добавлять товары
        [Authorize(Roles = "admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: products/Create
        // Загруженное фото сохраняется в wwwroot/images/ с уникальным именем (GUID)
        // и автоматически сжимается до 300x200 пикселей через System.Drawing
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create([Bind("id,article,product_name,unit,price,supplier,manufacturer,product_type,current_discount,quantity_in_stock,product_description")] product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    // Сжатие фото до 300x200 для экономии места
                    ResizeImage(filePath, 300, 200);
                    product.product_photo_name = fileName;
                }
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: products/Edit/5
        // Только администратор может редактировать товары
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: products/Edit/5
        // При замене фото старое изображение удаляется с диска,
        // новое сжимается до 300x200
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int id, [Bind("id,article,product_name,unit,price,supplier,manufacturer,product_type,current_discount,quantity_in_stock,product_description,product_photo_name")] product product, IFormFile? imageFile)
        {
            if (id != product.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null)
                    {
                        // Удаление старого фото, если оно есть
                        if (!string.IsNullOrEmpty(product.product_photo_name))
                        {
                            var oldFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", product.product_photo_name);
                            if (System.IO.File.Exists(oldFile))
                                System.IO.File.Delete(oldFile);
                        }
                        // Сохранение нового фото с уникальным именем
                        var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }
                        ResizeImage(filePath, 300, 200);
                        product.product_photo_name = fileName;
                    }
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!productExists(product.id))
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
            return View(product);
        }

        // GET: products/Delete/5
        // Только администратор может удалять товары
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.products
                .FirstOrDefaultAsync(m => m.id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: products/Delete/5
        // Проверка: если товар есть хотя бы в одном заказе — удаление запрещено
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.products.FindAsync(id);
            if (product != null)
            {
                // Проверяем, привязан ли товар к какому-либо заказу
                var inOrder = await _context.order_items.AnyAsync(oi => oi.product_article == product.article);
                if (inOrder)
                {
                    ModelState.AddModelError("", "Товар присутствует в заказе, удаление невозможно.");
                    return View(product);
                }
                _context.products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Вспомогательный метод: сжимает изображение до указанных размеров
        // Используется при загрузке и замене фото товара
        private void ResizeImage(string filePath, int width, int height)
        {
            // Читаем файл через поток, чтобы не блокировать его
            byte[] imageBytes = System.IO.File.ReadAllBytes(filePath);
            System.IO.File.Delete(filePath);
            using (var stream = new System.IO.MemoryStream(imageBytes))
            using (var image = System.Drawing.Image.FromStream(stream))
            {
                var resized = new System.Drawing.Bitmap(width, height);
                using (var graphics = System.Drawing.Graphics.FromImage(resized))
                {
                    graphics.DrawImage(image, 0, 0, width, height);
                }
                resized.Save(filePath, System.Drawing.Imaging.ImageFormat.Jpeg);
            }
        }

        private bool productExists(int id)
        {
            return _context.products.Any(e => e.id == id);
        }
    }
}
