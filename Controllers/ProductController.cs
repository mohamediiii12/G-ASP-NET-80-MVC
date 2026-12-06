using G_ASP_NET_80_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace G_ASP_NET_80_MVC.Controllers
{
    [Route("Product")]
    public class ProductController : Controller
    {
        //[HttpGet]
        //public string Index()
        //{
        //    return "Hello World!";
        //}
        //[HttpGet]
        //public ContentResult Index()
        //{
        //    //ContentResult result = new ContentResult()
        //    //{
        //    //    Content = "<h1>Hello World!</h1>",
        //    //    ContentType = "text/html",
        //    //    StatusCode = 200
        //    //};
        //    return Content("<h1>Hello World!</h1>", "text/html");
        //}
        //[NonAction]
        //public int help()
        //{
        //    return 50;
        //}
        [HttpGet("Index")]
        public ViewResult Index()
        {
        
            return View();
        }
        
        [HttpGet("GetProducts")]
        public JsonResult GetProducts()
        {
            List<Product> products = new List<Product>()
            {
                new Product(){Id=1, Name="Product 1"},
                new Product(){Id=2, Name="Product 2"},
                new Product(){Id=3, Name="Product 3"},
                new Product(){Id=4, Name="Product 4"},
                new Product(){Id=5, Name="Product 5"},
            };
            return Json(products);
        }

        //public BadRequestResult GetProductById(int id)
        //{
        //    return BadRequest();
        //}
        
        [HttpGet("GetProductById/{id:int?}")]
        public IActionResult GetProductById(int id)
        {
            if (id < 0)
                return BadRequest();
            else if (id == 0)
                return RedirectToAction(nameof(Index));
            else if(id> 100)
                return NotFound();
            else  
                return Json(new Product() { Id = id, Name = $"Product {id}" });        
        }
        
        [HttpGet("redirectToLink")]
        public IActionResult redirectToLink()
        {
            return Redirect("https://www.youtube.com/");
        }
        [HttpGet("DownloadFile")]
        public IActionResult DownloadFile()
        {
            var file = System.IO.File.ReadAllBytes("wwwroot/Pdf/Big_Data_Analytics_150_MCQ_Practice");
            return File(file, "application/pdf", "Big_Data_Analytics_150_MCQ_Practice.pdf");
        }

        [HttpGet("GetProductByCode/{code:int?}")]
        public IActionResult GetProductByCode(int code)
        {
            if (code < 0)
                return BadRequest();
            else if (code == 0)
                return RedirectToAction(nameof(Index));
            else if (code > 100)
                return NotFound();
            else
                return Json(new SearchProduct() { code = code, name = $"Product {code}", price = code * 10 });
        }
        //[HttpGet("Search/{code:int?}/{name?}")]
        //public IActionResult Search(SearchProduct searchProduct)
        //{
        //    return Json(searchProduct);
        //} 

        public IActionResult Search([FromQuery] int id, [FromQuery] string name)
        {
            return Json(new SearchProduct() { code = id, name = name, price = id * 10 });
        }
    }
}
