using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SephoraCosmetics.Data;
using SephoraCosmetics.Models;
using Grpc.Net.Client;
using SephoraGrpc;

namespace SephoraCosmetics.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index(string searchString, string sortOrder)
        {
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["RatingSortParm"] = sortOrder == "Rating" ? "rating_desc" : "Rating";
            ViewData["CurrentFilter"] = searchString; 

            var products = from p in _context.Products
                           .Include(p => p.Brand)
                           .Include(p => p.Category)
                           select p;

            if (!String.IsNullOrEmpty(searchString))
            {
                products = products.Where(s => s.Name.Contains(searchString)
                                            || s.Brand.Name.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    products = products.OrderByDescending(s => s.Name);
                    break;
                case "Price":
                    products = products.OrderBy(s => s.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(s => s.Price);
                    break;
                case "Rating":
                    products = products.OrderBy(s => s.Rating);
                    break;
                case "rating_desc":
                    products = products.OrderByDescending(s => s.Rating);
                    break;
                default:
                    products = products.OrderBy(s => s.Name); 
                    break;
            }

            return View(await products.AsNoTracking().ToListAsync());
        }

        public IActionResult PredictPrice()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PredictPrice(string brand, string category, float rating, float numberOfReviews)
        {
            var inputData = new
            {
                Brand = brand,
                Category = category,
                Rating = rating,
                NumberOfReviews = numberOfReviews,
                Price = 0,
                Name = "Standard Product"
            };

            var jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(inputData);
            var contentString = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
               
                string apiUrl = "http://localhost:5066/api/Prediction";

                var response = await client.PostAsync(apiUrl, contentString);

                if (response.IsSuccessStatusCode)
                {
                    var resultJson = await response.Content.ReadAsStringAsync();
                    if (float.TryParse(resultJson, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float price))
                    {
                        ViewBag.PredictedPrice = Math.Abs(price).ToString("0.00");
                    }
                    else
                    {
                        ViewBag.PredictedPrice = resultJson;
                    }
                }
                else
                {
                    ViewBag.Error = "Eroare la comunicarea cu API-ul. Verifică dacă proiectul SephoraApi rulează!";
                }
            }

            return View();
        }

        public IActionResult CheckDiscount()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CheckDiscount(double price, string code)
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7100");

            var client = new Discountor.DiscountorClient(channel);

            var request = new DiscountRequest { Price = price, DiscountCode = code };

            try
            {
                var reply = await client.GetDiscountAsync(request);

                ViewBag.Message = reply.Message;
                ViewBag.FinalPrice = reply.FinalPrice;
                ViewBag.OriginalPrice = price;
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Serverul de reduceri nu răspunde. Asigură-te că SephoraGrpc rulează!";
            }

            return View();
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

       
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == product.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}