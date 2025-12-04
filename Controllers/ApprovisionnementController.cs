using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GES_APPRO.Data;
using GES_APPRO.Models;

namespace GES_APPRO.Controllers
{
    public class ApprovisionnementsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 6;

        public ApprovisionnementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? du, DateTime? au, int page = 1)
        {
            var query = _context.Approvisionnements
                .Include(a => a.ApprovisionnementArticles)
                .ThenInclude(aa => aa.Article)
                .AsQueryable();

            if (du.HasValue)
                query = query.Where(a => a.Date >= du.Value.Date);
            if (au.HasValue)
                query = query.Where(a => a.Date <= au.Value.Date);

            var total = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(total / (double)PageSize);

            var items = await query
                .OrderByDescending(a => a.Date)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Du = du?.ToString("yyyy-MM-dd");
            ViewBag.Au = au?.ToString("yyyy-MM-dd");

            return View(items);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Approvisionnement appro, List<ArticleInputModel> articles)
        {
            if (!ModelState.IsValid)
                return View(appro);

            // Save articles (create new Article rows if reference unique)
            foreach (var ai in articles.Where(a => !string.IsNullOrWhiteSpace(a.Reference)))
            {
                var article = await _context.Articles.FirstOrDefaultAsync(x => x.Reference == ai.Reference);
                if (article == null)
                {
                    article = new Article
                    {
                        Reference = ai.Reference,
                        Designation = ai.Designation,
                        PrixUnitaire = ai.Prix
                    };
                    _context.Articles.Add(article);
                    await _context.SaveChangesAsync();
                }

                var aa = new ApprovisionnementArticle
                {
                    Approvisionnement = appro,
                    Article = article,
                    Quantite = ai.Quantite,
                    Prix = ai.Prix
                };
                appro.ApprovisionnementArticles.Add(aa);
            }

            _context.Approvisionnements.Add(appro);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public class ArticleInputModel
        {
            public string Reference { get; set; }
            public string Designation { get; set; }
            public int Quantite { get; set; }
            public decimal Prix { get; set; }
        }
    }
}
