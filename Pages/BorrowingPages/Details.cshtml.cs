using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Filep_Mihai_Lab2.Models;
using Filep_Mihai_Lab2;

namespace Filep_Mihai_Lab2.Pages.BorrowingPages;

public class DetailsModel : PageModel
{
    private readonly Filep_Mihai_Lab2Context _context;
    public DetailsModel(Filep_Mihai_Lab2Context context)
    {
        _context = context;
    }

    public Borrowing Borrowing { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var borrowing = await _context.Borrowing
    .Include(b => b.Book)
        .ThenInclude(b => b.Author)
    .Include(b => b.Member)
    .FirstOrDefaultAsync(m => m.ID == id);

        if (borrowing is null)
        {
            return NotFound();
        }
        else
        {
            Borrowing = borrowing;
        }

        return Page();
    }
}
