using Microsoft.AspNetCore.Mvc;
using PetStoreMicroORM.Models.ViewModels.Suppliers;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Controllers;

public class SuppliersController : Controller
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var suppliers = await _supplierService.GetAllAsync(search);

        var viewModel = new SupplierListViewModel
        {
            Suppliers = suppliers,
            Search = search,
            TotalSuppliers = suppliers.Count()
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var supplier = await _supplierService.GetByIdAsync(id);

        if (supplier == null)
            return NotFound();

        return View(supplier);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SupplierFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        try
        {
            await _supplierService.CreateAsync(viewModel.ToEntity());

            TempData["SuccessMessage"] = "Постачальника успішно додано.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var supplier = await _supplierService.GetByIdAsync(id);

        if (supplier == null)
            return NotFound();

        return View(SupplierFormViewModel.FromEntity(supplier));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierFormViewModel viewModel)
    {
        if (id != viewModel.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(viewModel);

        try
        {
            var updated = await _supplierService.UpdateAsync(viewModel.ToEntity());

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] = "Дані постачальника оновлено.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var supplier = await _supplierService.GetByIdAsync(id);

        if (supplier == null)
            return NotFound();

        return View(supplier);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var deleted = await _supplierService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] = "Постачальника видалено.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] =
                "Не вдалося видалити постачальника, оскільки він може мати зареєстровані поставки.";
        }

        return RedirectToAction(nameof(Index));
    }
}
