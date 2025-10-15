using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HelpDeskApp.Data;
using System.Threading.Tasks;

namespace HelpDeskApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var chamados = await _context.Chamados
                .Include(c => c.usuario)
                .Include(c => c.Categoria)
                .ToListAsync();

            return View(chamados);
        }
    }
}
