using Microsoft.AspNetCore.Mvc;
using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Models.ViewModels.Categories;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Controllers;

public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync();

        var viewModel = new CategoryListViewModel
        {
            Categories = categories,
            TotalCategories = categories.Count()
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category == null)
            return NotFound();

        return View(category);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Category());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid)
            return View(category);

        try
        {
            await _categoryService.CreateAsync(category);
            TempData["SuccessMessage"] = "Категорію успішно створено.";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(category);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category == null)
            return NotFound();

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(category);

        try
        {
            var updated = await _categoryService.UpdateAsync(category);

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] = "Категорію успішно оновлено.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(category);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category == null)
            return NotFound();

        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var deleted = await _categoryService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] = "Категорію видалено.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] =
                "Не вдалося видалити категорію. Переконайтеся, що вона не використовується товарами.";
        }

        return RedirectToAction(nameof(Index));
    }
}
