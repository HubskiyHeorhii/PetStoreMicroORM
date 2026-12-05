using Microsoft.AspNetCore.Mvc;
using PetStoreMicroORM.Models.ViewModels.Deliveries;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Controllers;

public class DeliveriesController : Controller
{
    private readonly IDeliveryService _deliveryService;
    private readonly ISupplierService _supplierService;
    private readonly IProductService _productService;

    public DeliveriesController(
        IDeliveryService deliveryService,
        ISupplierService supplierService,
        IProductService productService)
    {
        _deliveryService = deliveryService;
        _supplierService = supplierService;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var deliveries = await _deliveryService.GetAllAsync();

        var viewModel = new DeliveryListViewModel
        {
            Deliveries = deliveries,
            TotalDeliveries = deliveries.Count(),
            TotalDeliveredQuantity = deliveries.Sum(d => d.Quantity),
            TotalPurchaseCost = deliveries.Sum(d => d.Quantity * d.PurchasePrice)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var delivery = await _deliveryService.GetByIdAsync(id);

        if (delivery == null)
            return NotFound();

        return View(delivery);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var viewModel = new DeliveryFormViewModel
        {
            DeliveryDate = DateTime.Now,
            Suppliers = await _supplierService.GetAllAsync(),
            Products = await _productService.GetAllAsync()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DeliveryFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(viewModel);
            return View(viewModel);
        }

        try
        {
            await _deliveryService.CreateAsync(viewModel.ToEntity());

            TempData["SuccessMessage"] = "Поставку успішно зареєстровано.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateListsAsync(viewModel);
            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var delivery = await _deliveryService.GetByIdAsync(id);

        if (delivery == null)
            return NotFound();

        var viewModel = DeliveryFormViewModel.FromEntity(
            delivery,
            await _supplierService.GetAllAsync(),
            await _productService.GetAllAsync());

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DeliveryFormViewModel viewModel)
    {
        if (id != viewModel.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(viewModel);
            return View(viewModel);
        }

        try
        {
            var updated = await _deliveryService.UpdateAsync(viewModel.ToEntity());

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] = "Дані поставки оновлено.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateListsAsync(viewModel);
            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var delivery = await _deliveryService.GetByIdAsync(id);

        if (delivery == null)
            return NotFound();

        return View(delivery);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var deleted = await _deliveryService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] = "Поставку видалено.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Не вдалося видалити поставку.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateListsAsync(DeliveryFormViewModel viewModel)
    {
        viewModel.Suppliers = await _supplierService.GetAllAsync();
        viewModel.Products = await _productService.GetAllAsync();
    }
}
