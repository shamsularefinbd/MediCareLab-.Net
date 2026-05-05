using MediCareLab.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediCareLab.ViewComponents
{
    public class TestListViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public TestListViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var services = await _context.Tests.ToListAsync();
            return View(services);
        }
    }
}
