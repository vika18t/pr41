using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace pr41.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public()
        {
            return Ok("Общедоступные данные");
        }

        // Без действительного JWT метод не выполнится
        [Authorize]
        [HttpGet("private")]
        public IActionResult Private()
        {
            return Ok("Защищённые данные");
        }

    }
}
