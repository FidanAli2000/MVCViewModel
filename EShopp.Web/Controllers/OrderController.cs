using EShopp.Aplication.Abstacts;
using EShopp.DAL.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EShopp.Web.Controllers;

public class OrderController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IProductService _productService;

    public OrderController(IOrderService orderService, IProductService productService)
    {
        _orderService = orderService;
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> CreateOrder()
    {
        var products = await _productService.GetAllProductAsync();

        ViewBag.Products = products.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = $"{p.Name} - {p.Price}₼"
        }).ToList();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(Dictionary<int, int> productQuantities)
    {
        await _orderService.AddOrderAsync(productQuantities);
        return RedirectToAction("GetAllOrders");
    }


    [HttpGet]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return View(orders);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        await _orderService.RemoveOrderAsync(id);
        return RedirectToAction("GetAllOrders");
    }


}
