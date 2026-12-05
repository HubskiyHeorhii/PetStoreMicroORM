using Microsoft.AspNetCore.Mvc;
using PetStoreMicroORM.Models.ViewModels.Products;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var products = await _productService.GetAllAsync(search, categoryId);
        var categories = await _categoryService.GetAllAsync();

        var viewModel = new ProductListViewModel
        {
            Products = products,
            Categories = categories,
            Search = search,
            SelectedCategoryId = categoryId,
            TotalProducts = products.Count(),
            TotalStock = products.Sum(p => p.StockQuantity),
            TotalInventoryValue = products.Sum(p => p.Price * p.StockQuantity)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return View(product);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var viewModel = new ProductFormViewModel
        {
            Categories = await _categoryService.GetAllAsync()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            viewModel.Categories = await _categoryService.GetAllAsync();
            return View(viewModel);
        }

        try
        {
            await _productService.CreateAsync(viewModel.ToEntity());

            TempData["SuccessMessage"] = "Товар успішно створено.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            viewModel.Categories = await _categoryService.GetAllAsync();
            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        var categories = await _categoryService.GetAllAsync();

        return View(ProductFormViewModel.FromEntity(product, categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel viewModel)
    {
        if (id != viewModel.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            viewModel.Categories = await _categoryService.GetAllAsync();
            return View(viewModel);
        }

        try
        {
            var updated = await _productService.UpdateAsync(viewModel.ToEntity());

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] = "Товар успішно оновлено.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            viewModel.Categories = await _categoryService.GetAllAsync();
            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var deleted = await _productService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] = "Товар видалено.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] =
                "Не вдалося видалити товар. Можливо, він використовується в замовленнях або поставках.";
        }

        return RedirectToAction(nameof(Index));
    }
}
