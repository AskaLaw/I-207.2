using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiMathApp.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class MathController : ControllerBase
    {
        Class207.Math clcMathService = new Class207.Math();
        [HttpGet("SumNumbers")]
        public double GetSum(double num1, double num2) => clcMathService.sum(num1, num2);

        [HttpGet("MinusNumbers")]
        public double GetMinus(double num1, double num2) => clcMathService.minus(num1, num2);

        [HttpGet("MultiNumbers")]
        public double GetMulti(double num1, double num2) => clcMathService.multiplication(num1, num2);

        [HttpGet("DelNumbers")]
        public double Getdel(double num1, double num2) => clcMathService.del(num1, num2);

        [HttpGet("PersenNumbers")]
        public double GetPers(double num1, double num2) => clcMathService.persent(num1, num2);

        [HttpGet("FactorialNumbers")]
        public double GetFact(double num1) => clcMathService.fact(num1);

        [HttpPost("ArraySumlNumbers")]
        public double PostArraySum(double[] numbers) => clcMathService.ArraySum(numbers);

        [HttpPost("ArrayMaxlNumbers")]
        public double PostArrayMax(double[] numbers) => clcMathService.ArrayMax(numbers);

        [HttpPost("ArrayMinlNumbers")]
        public double PostArrayMin(double[] numbers) => clcMathService.ArrayMin(numbers);
    }
}
