using Microsoft.AspNetCore.Mvc;

namespace exercise2Lesson2.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Detail(int? id)
        {
            if (id == null)
            {
                return BadRequest("Vui Lòng Nhập ID");
            }
            return Content("Product ID = "+ id);
        }
        public IActionResult Category (string name)
        {
            if (name == null)
            {
                return BadRequest("Vui Lòng Nhập Tên Danh Mục");
            }
            return Content("Category =" + name);
        }

    }
}
