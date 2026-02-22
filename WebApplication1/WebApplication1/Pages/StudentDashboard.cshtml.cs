using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    public class StudentDashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public StudentDashboardModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Fault NewFault { get; set; } = new Fault();

        public List<Fault> MyFaults { get; set; } = new();

        public SelectList Categories { get; set; } = default!;

        public Student? CurrentStudent { get; set; }

        private async Task<Student?> GetCurrentStudentAsync()
        {
            var userIdClaim = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdClaim)) return null;

            int userId = int.Parse(userIdClaim);
            return await _context.Students
                .Include(s => s.Room)
                    .ThenInclude(r => r!.Floor)
                        .ThenInclude(f => f!.Block)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task OnGetAsync()
        {
            CurrentStudent = await GetCurrentStudentAsync();

            Categories = new SelectList(
                await _context.FaultCategories.ToListAsync(),
                "CategoryId",
                "CategoryName"
            );

            if (CurrentStudent != null)
            {
                MyFaults = await _context.Faults
                    .Include(f => f.FaultCategory)
                    .Where(f => f.StudentId == CurrentStudent.StudentId)
                    .OrderByDescending(f => f.CreatedAt)
                    .ToListAsync();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            CurrentStudent = await GetCurrentStudentAsync();

            Categories = new SelectList(
                await _context.FaultCategories.ToListAsync(),
                "CategoryId",
                "CategoryName"
            );

            if (CurrentStudent == null)
                return Page();

            // Form'dan sadece CategoryId ve Description geliyor,
            // diğer alanlar (Status, StudentId, navigation props vs.) gelmiyor.
            // Bu yüzden tüm ModelState'i temizleyip, sadece gerekli alanları kontrol ediyoruz.
            ModelState.Clear();

            if (NewFault.CategoryId == 0)
            {
                ModelState.AddModelError("NewFault.CategoryId", "Kategori seçiniz.");
                return Page();
            }

            NewFault.StudentId = CurrentStudent.StudentId;
            NewFault.Status = "beklemede";
            NewFault.CreatedAt = DateTime.Now;

            _context.Faults.Add(NewFault);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
