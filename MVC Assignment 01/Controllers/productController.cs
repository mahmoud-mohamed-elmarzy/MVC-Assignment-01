using Microsoft.AspNetCore.Mvc;
using MVC_Assignment_01.Models;

namespace MVC_Assignment_01.Controllers
{
    //[Route("test")]
    public class productController:Controller
    {


        [HttpGet]
        public IActionResult GetById([FromQuery] int id, [FromQuery(Name ="id02")] int otherId)
        {
            return View();
        }


        [HttpGet]
        public IActionResult search(productFilter filter)
        {
            return View();
        }


        [HttpGet("json")]

        public IActionResult jsonAction()
        {
            return Json("hello json");
        }

        [HttpGet("productcode/{code:int}")]

        public IActionResult getproductcode(int code) {
            return Json(new product() { Id=code,Name="mobile"});
        }
        public ViewResult Index()
        {
            return View();
        }
        [HttpGet]

        public JsonResult Getproduct()
        {
            var products = new List<product>()
            {
                new product{ Id=10,Name="laptop"},
                new product{ Id=20,Name="Mobile"},
            };
            return Json(products);
        }
        public IActionResult GetproductById(int id)
        {
            if (id < 0)
                return BadRequest();
            else if (id == 0)
                return RedirectToAction(nameof(Index));
            else if (id < 10)
                return NotFound();
            else
                return Json(new product() { Id = id, Name = "laptop" });
        }
    }
}
