using Microsoft.AspNetCore.Mvc;

// 1. Delegate blueprint: takes a price, returns the discounted price
public delegate decimal DiscountRule(decimal price);

[ApiController]
[Route("api/[controller]")]
public class DiscountController : ControllerBase
{
    //http://localhost:5190/api/discount?price=1000&type=student Testing URL
    private decimal StudentDiscount(decimal price) => price * 0.80m; // 20% off
    private decimal FestivalDiscount(decimal price) => price * 0.50m; // 50% off


    [HttpGet]
    public IActionResult GetDiscount(decimal price, string type)
    {
        // DiscountRule rule = StudentDiscount;


        DiscountRule rule = type == "student" ? StudentDiscount : FestivalDiscount;

        // Run the delegate
        decimal finalPrice = rule(price);

        return Ok(new { Original = price, Final = finalPrice });
    }
}