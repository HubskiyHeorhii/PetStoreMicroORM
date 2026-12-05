using Microsoft.AspNetCore.Mvc;
using PetStoreMicroORM.Models.ViewModels.Orders;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Controllers;

public class OrdersController : Controller
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<IActionResult> Index()
    {
        var orders = (await _orderService.GetAllAsync()).ToList();

        var viewModel = new OrderListViewModel
        {
            Orders = orders,
            TotalOrders = orders.Count
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order == null)
            return NotFound();

        var items = (await _orderService.GetItemsByOrderIdAsync(id)).ToList();

        var subtotal = items.Sum(item => item.Quantity * item.UnitPrice);
        var discountAmount = subtotal * order.DiscountPercent / 100m;

        var viewModel = new OrderDetailsViewModel
        {
            Order = order,
            Items = items,
            TotalItems = items.Sum(item => item.Quantity),
            Subtotal = subtotal,
            DiscountAmount = discountAmount,
            Total = subtotal - discountAmount
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var viewModel = new OrderFormViewModel
        {
            Customers = await _orderService.GetCustomersAsync(),
            Products = await _orderService.GetProductsAsync(),
            OrderDate = DateTime.Now,
            Status = "New",
            Items = [new OrderItemInputViewModel()]
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await PopulateFormAsync(viewModel);
            return View(viewModel);
        }

        try
        {
            await _orderService.CreateAsync(
                viewModel.ToEntity(),
                viewModel.ToOrderItems());

            TempData["SuccessMessage"] = "Замовлення успішно створено.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        await PopulateFormAsync(viewModel);
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order == null)
            return NotFound();

        if (order.Status == "Completed" || order.Status == "Cancelled")
        {
            TempData["ErrorMessage"] =
                "Виконане або скасоване замовлення не можна редагувати.";

            return RedirectToAction(nameof(Details), new { id });
        }

        var customers = await _orderService.GetCustomersAsync();
        var products = await _orderService.GetProductsAsync();
        var items = await _orderService.GetItemsByOrderIdAsync(id);

        var viewModel = OrderFormViewModel.FromEntity(
            order,
            customers,
            products,
            items);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrderFormViewModel viewModel)
    {
        if (id != viewModel.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateFormAsync(viewModel);
            return View(viewModel);
        }

        try
        {
            var updated = await _orderService.UpdateAsync(
                viewModel.ToEntity(),
                viewModel.ToOrderItems());

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] = "Замовлення успішно оновлено.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        await PopulateFormAsync(viewModel);
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var deleted = await _orderService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] =
                "Замовлення видалено. Товари повернуто на склад.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] =
                "Не вдалося видалити замовлення. Зміни не були збережені.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateFormAsync(OrderFormViewModel viewModel)
    {
        viewModel.Customers = await _orderService.GetCustomersAsync();
        viewModel.Products = await _orderService.GetProductsAsync();

        if (viewModel.Items == null || viewModel.Items.Count == 0)
            viewModel.Items = [new OrderItemInputViewModel()];
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        try
        {
            var result = await _orderService.UpdateStatusAsync(id, status);

            if (!result)
            {
                TempData["ErrorMessage"] =
                    "Недопустимий перехід статусу або замовлення вже завершене.";

                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["SuccessMessage"] = status == "Cancelled"
                ? "Замовлення скасовано. Товари повернуто на склад."
                : "Статус замовлення успішно змінено.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] =
                "Не вдалося змінити статус замовлення.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}