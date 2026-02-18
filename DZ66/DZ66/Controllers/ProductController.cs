using Microsoft.AspNetCore.Mvc;
using DZ66.Models;

namespace DZ66.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new()
        {
            new Product{ Id=1, Name="Laptop", Category="Electronics", Price=1200, Description="Gaming laptop"},
            new Product{ Id=2, Name="Phone", Category="Electronics", Price=800, Description="Smartphone"}
        };

        public IActionResult Index()
        {
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            var p = products.FirstOrDefault(x => x.Id == product.Id);

            p.Name = product.Name;
            p.Category = product.Category;
            p.Price = product.Price;
            p.Description = product.Description;

            return RedirectToAction("Index");
        }
    }
}
