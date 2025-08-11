using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ProductApplication.Models.ViewModels;
using Shared.Events;
using Shared.Models;
using Shared.Services.Abstraction;

namespace ProductApplication.Controllers
{
    //Burda yaptıgımız işlemleri  direkt db üzerine yazmıyoruz. ilk önce event olarak gönderip Event handler ile yakalayıp ordaki servis ile db üzerinde işlemler yapıyoruz.
    public class ProductController(IEventStoreService _eventStoreService, IMongoDBService mongoDBService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var collection = mongoDBService.GetCollection<Product>("Products");
            var products = await (await collection.FindAsync(_ => true)).ToListAsync();
            return View(products);
        }
        public IActionResult CreateProduct()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductVM model)
        {
            NewProductAddedEvent newProductAddedEvent = new()
            {
                ProductId = Guid.NewGuid().ToString(),
                ProductName = model.ProductName,
                Initialcount = model.Count,
                InitialPrice = model.Price,
                IsAvailable = model.IsAvailable,
            };

            await _eventStoreService.AppendToStreamAsync("product-stream", new[] { _eventStoreService.GenerateEventData(newProductAddedEvent) });

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(string Id)
        {
            var collection = mongoDBService.GetCollection<Product>("Products");
            var product = await (await collection.FindAsync(p => p.Id == Id)).FirstOrDefaultAsync();

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Product model)
        {
            var collection = mongoDBService.GetCollection<Product>("Products");
            var product = await (await collection.FindAsync(p => p.Id == model.Id)).FirstOrDefaultAsync();

            if (product.Count > model.Count)
            {
                CountDecreamentEvent countDecreamentEvent = new()
                {
                    ProductId = model.Id,
                    DecreamentAmount = model.Count,
                };
                await _eventStoreService.AppendToStreamAsync("product-stream", new[] { _eventStoreService.GenerateEventData(countDecreamentEvent) });
            }

            else if (product.Count < model.Count)
            {
                CountIncreasedEvent countIncreasedEvent = new()
                {
                    ProductId = model.Id,
                    IncreamnetAmount = model.Count,
                };
                await _eventStoreService.AppendToStreamAsync("product-stream", new[] { _eventStoreService.GenerateEventData(countIncreasedEvent) });
            }

            else if (product.Price > model.Price)
            {
                PriceDecreamentEvent priceDecreamentEvent = new()
                {
                    ProductId = model.Id,
                    DecreamnetAmount = model.Price,
                };
                await _eventStoreService.AppendToStreamAsync("product-stream", new[] { _eventStoreService.GenerateEventData(priceDecreamentEvent) });
            }

            else if (product.Price < model.Price)
            {
                PriceIncreamentEvent priceIncreamentEvent = new()
                {
                    ProductId = model.Id,
                    IncreamnetAmount = model.Price,
                };
                await _eventStoreService.AppendToStreamAsync("product-stream", new[] { _eventStoreService.GenerateEventData(priceIncreamentEvent) });
            }

            else if (product.IsAvailable != model.IsAvailable)
            {
                AvaibilityChangeEvent avaibilityChangeEvent = new()
                {
                    ProductId = model.Id,
                    IsAvailable = model.IsAvailable,
                };
                await _eventStoreService.AppendToStreamAsync("product-stream", new[] { _eventStoreService.GenerateEventData(avaibilityChangeEvent) });
            }

            else if (product.ProductName != model.ProductName)
            {
                NameChangeEvent nameChangeEvent = new()
                {
                    ProductId = model.Id,
                    ChangedName = model.ProductName,
                };
                await _eventStoreService.AppendToStreamAsync("product-stream", new[] { _eventStoreService.GenerateEventData(nameChangeEvent) });
            }

            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> Delete(string Id)
        {
            var collection = mongoDBService.GetCollection<Product>("Products");
            var product = await (await collection.FindAsync(p => p.Id == Id)).FirstOrDefaultAsync();
            var productDelete = await collection.DeleteOneAsync(p => p.Id == Id);

            if (productDelete != null)
            {
                ProductDeleteEvent productDeleteEvent = new()
                {
                    ProductId = Id,
                    ProductName = product.ProductName,
                };
                await _eventStoreService.AppendToStreamAsync("product-stream", new[] { _eventStoreService.GenerateEventData(productDeleteEvent) });
            }

            return RedirectToAction("Index");
        }
    }
}
