using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiMathApp.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class MathController : ControllerBase
    {
        [HttpGet("Test")]
        public int Get(int num1, int num2)
        {
            return num1 + num2;
        }

        [HttpPost("Test2")]
        public int Post(int num1, int num2)
        {
            return num1 + num2;
        }

        [HttpDelete("Test3")]
        public int Delete(int num1, int num2)
        {
            return num1 + num2;
        }

        [HttpPut("Test4")]
        public int Put(int num1, int num2)
        {
            return num1 + num2;
        }
    }
}
