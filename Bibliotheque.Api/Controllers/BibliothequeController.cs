using Microsoft.AspNetCore.Mvc;

namespace Bibliotheque.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BibliothequeController : ControllerBase
    {
        [HttpGet(Name = "HelloWorld")]
        public string Get()
        {
            return "Hello, world";
        }
    }
}
