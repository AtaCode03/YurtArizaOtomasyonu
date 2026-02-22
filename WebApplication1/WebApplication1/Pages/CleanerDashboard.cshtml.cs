using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    public class CleanerDashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public CleanerDashboardModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Fault> AssignedFaults { get; set; } = new();
        public Cleaner? CurrentCleaner { get; set; }

        public async Task OnGetAsync()
        {
            var userIdClaim = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdClaim)) return;

            int userId = int.Parse(userIdClaim);

            // Login olan temizlikçiyi bul
            CurrentCleaner = await _context.Cleaners
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (CurrentCleaner == null) return;

            // Temizlikçinin atandığı bloğa ait öğrencilerin arızalarını getir
            // student → room → floor → block_id == cleaner.assigned_block_id
            if (CurrentCleaner.AssignedBlockId != null)
            {
                AssignedFaults = await _context.Faults
                    .Include(f => f.Student)
                        .ThenInclude(s => s!.Room)
                            .ThenInclude(r => r!.Floor)
                    .Include(f => f.FaultCategory)
                    .Where(f => f.Student != null
                        && f.Student.Room != null
                        && f.Student.Room.Floor != null
                        && f.Student.Room.Floor.BlockId == CurrentCleaner.AssignedBlockId)
                    .OrderByDescending(f => f.CreatedAt)
                    .ToListAsync();
            }
        }

        public async Task<IActionResult> OnPostResolveAsync(int faultId)
        {
            var fault = await _context.Faults.FindAsync(faultId);
            if (fault != null)
            {
                fault.Status = "çözüldü";
                fault.ResolvedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
