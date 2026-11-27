using Library.PL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library.PL.Controllers
{
    public class LoansController : Controller
    {
        private const int PageSize = 10;
        private readonly ILoanService _loanService;
        private readonly ICrudService<Book> _bookService;
        private readonly ICrudService<Member> _memberService;

        public LoansController(ILoanService loanService, ICrudService<Book> bookService, ICrudService<Member> memberService)
        {
            _loanService = loanService;
            _bookService = bookService;
            _memberService = memberService;
        }

        public async Task<IActionResult> Index(bool activeOnly = false, int pageIndex = 1)
        {
            var result = await _loanService.GetAllAsync(pageIndex, PageSize, activeOnly);

            if (!result.Succeeded || result.Data is null)
                return Problem(result.Error);

            ViewBag.ActiveOnly = activeOnly;
            return View(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Borrow()
        {
            await PopulateLookupsAsync();
            return View(new BorrowViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(BorrowViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _loanService.BorrowAsync(model.BookId!.Value, model.MemberId!.Value, model.Days);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Book borrowed successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result.Error!);
            }

            await PopulateLookupsAsync();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var result = await _loanService.ReturnAsync(id);

            if (result.Succeeded)
                TempData["Success"] = "Book returned successfully.";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateLookupsAsync()
        {
            var books = (await _bookService.GetAllListAsync()).Data ?? new();
            var members = (await _memberService.GetAllListAsync()).Data ?? new();

            // Only books that still have a free copy can be borrowed
            ViewBag.Books = books
                .Where(b => b.AvailableCopies > 0)
                .Select(b => new SelectListItem($"{b.Title} ({b.AvailableCopies} available)", b.Id.ToString()))
                .ToList();

            ViewBag.Members = members
                .Select(m => new SelectListItem($"{m.FullName} - {m.Email}", m.Id.ToString()))
                .ToList();
        }
    }
}
