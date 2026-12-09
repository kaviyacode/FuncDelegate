using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FuncDelegate.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncDiscountController : ControllerBase
    {
        // Same two business logic methods (decimal input -> decimal output)
        private decimal StudentDiscount(decimal price) => price * 0.80m; // 20% off
        private decimal FestivalDiscount(decimal price) => price * 0.50m; // 50% off

        [HttpGet]
        public IActionResult GetDiscount(decimal price, string type)
        {
            // Replaced custom 'DiscountRule' with built-in 'Func<decimal, decimal>'
            // First decimal = input (price), Second decimal = output (finalPrice)
            Func<decimal, decimal> rule = type == "student" ? StudentDiscount : FestivalDiscount;

            decimal finalPrice = rule(price);

            return Ok(new { Original = price, Final = finalPrice });
        }
    }
    
    
}
