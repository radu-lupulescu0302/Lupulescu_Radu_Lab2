using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lupulescu_Radu_Lab2.Data;
using Lupulescu_Radu_Lab2.Models;

namespace Lupulescu_Radu_Lab2.Pages.Borrowings
{
    public class IndexModel : PageModel
    {
        private readonly Lupulescu_Radu_Lab2.Data.Lupulescu_Radu_Lab2Context _context;

        public IndexModel(Lupulescu_Radu_Lab2.Data.Lupulescu_Radu_Lab2Context context)
        {
            _context = context;
        }

        public IList<Borrowing> Borrowing { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Borrowing = await _context.Borrowing
                .Include(b => b.Book)
                    .ThenInclude(b => b.Author)
                .Include(b => b.Member).ToListAsync();
        }
    }
}
