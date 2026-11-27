using Microsoft.AspNetCore.Mvc;

namespace Library.PL.Controllers
{
    /// <summary>
    /// Base MVC controller with the standard Index / Details / Create / Edit / Delete actions.
    /// Views are resolved by the derived controller name (Views/Authors, Views/Books, ...).
    /// </summary>
    public abstract class CrudController<T> : Controller where T : BaseEntity, new()
    {
        private const int PageSize = 10;
        protected readonly ICrudService<T> Service;

        protected CrudController(ICrudService<T> service)
            => Service = service;

        /// <summary>Fill ViewBag with dropdown data (overridden by controllers that need it).</summary>
        protected virtual Task PopulateLookupsAsync(T? model) => Task.CompletedTask;

        public virtual async Task<IActionResult> Index(string? search, int pageIndex = 1)
        {
            var result = await Service.GetAllAsync(pageIndex, PageSize, search);

            if (!result.Succeeded || result.Data is null)
                return Problem(result.Error);

            ViewBag.Search = search;
            return View(result.Data);
        }

        [HttpGet]
        public virtual async Task<IActionResult> Details(int? id)
            => await ShowAsync(id, nameof(Details), populateLookups: false);

        [HttpGet]
        public virtual async Task<IActionResult> Create()
        {
            var model = new T();
            await PopulateLookupsAsync(model);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> Create(T model)
        {
            if (ModelState.IsValid)
            {
                var result = await Service.CreateAsync(model);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result.Error!);
            }

            await PopulateLookupsAsync(model);
            return View(model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> Edit(int? id)
            => await ShowAsync(id, nameof(Edit), populateLookups: true);

        [HttpPost, ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> Edit(int id, T model)
        {
            if (id != model.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await Service.UpdateAsync(model);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                if (result.Error!.EndsWith("is not found."))
                    return NotFound();

                ModelState.AddModelError(string.Empty, result.Error);
            }

            await PopulateLookupsAsync(model);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> Delete(int id)
        {
            var result = await Service.DeleteAsync(id);

            if (result.Succeeded)
                TempData["Success"] = "Deleted successfully.";
            else
                TempData["Error"] = result.Error; // e.g. "This author still has books."

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> ShowAsync(int? id, string viewName, bool populateLookups)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await Service.GetByIdAsync(id.Value);

            if (!result.Succeeded || result.Data is null)
                return NotFound();

            if (populateLookups)
                await PopulateLookupsAsync(result.Data);

            return View(viewName, result.Data);
        }
    }
}
