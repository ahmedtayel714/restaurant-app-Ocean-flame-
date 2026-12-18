using Microsoft.AspNetCore.Mvc;
using RestaurantApp;
using Restuarant;
using Restuarant.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpPost("confirm")]
    public IActionResult ConfirmOrder([FromBody] List<OrderItem> orderItems)
    {
        if (orderItems == null || orderItems.Count == 0)
            return BadRequest("No items in the order.");

        decimal totalPrice = 0;

        // Validate every line and price it from the database, never from the client.
        foreach (var item in orderItems)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Name) || item.Quantity <= 0)
                return BadRequest("Each order line needs a menu item and a quantity of at least 1.");

            var menuItem = _unitOfWork.MenuItems.GetAll(m => m.Name == item.Name).FirstOrDefault();
            if (menuItem == null)
                return BadRequest($"{item.Name} is not on the menu.");

            if (menuItem.StockQuantity < item.Quantity)
                return BadRequest($"Sorry, only {menuItem.StockQuantity} left of {item.Name}.");

            item.Id = 0;
            item.Total = menuItem.Price * item.Quantity;
            totalPrice += item.Total;
        }

        // Deduct stock
        foreach (var item in orderItems)
        {
            var menuItem = _unitOfWork.MenuItems.GetAll(m => m.Name == item.Name).FirstOrDefault();
            if (menuItem != null)
            {
                menuItem.StockQuantity -= item.Quantity;
                _unitOfWork.MenuItems.Update(menuItem);
            }
        }

        var order = new Order
        {
            Items = orderItems,
            TotalPrice = totalPrice,
            Status = "Pending"
        };

        _unitOfWork.Orders.Insert(order);
        _unitOfWork.Save();

        Console.WriteLine("Saved order with ID: " + order.Id); // logging
        return Ok(new { message = "Order confirmed successfully!", total = totalPrice });
    }

    [HttpGet("all")]
    [Restuarant.Filters.AdminOnly]
    public IActionResult GetAllOrders()
    {
        var orders = _unitOfWork.Orders.GetAll(includeProperties: "Items");
        return Ok(orders); // إرجاع جميع الطلبات المحفوظة كـ JSON
    }
}