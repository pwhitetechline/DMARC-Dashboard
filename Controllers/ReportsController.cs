using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DMARCDashboard.Data;
using DMARCDashboard.Models;

namespace DMARCDashboard.Controllers
{
    public class ReportsController : Controller
    {
        private readonly DMARCContext _context;
        
        public ReportsController(DMARCContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index(string? search, string? sortBy, string? sortOrder, int page = 1)
        {
            var query = _context.Reports.Include(r => r.Records).AsQueryable();
            
            // Search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(r => r.OrgName!.Contains(search) || 
                                        r.Domain!.Contains(search) || 
                                        r.ReportId!.Contains(search));
            }
            
            // Sort
            query = sortBy switch
            {
                "org" => sortOrder == "desc" ? query.OrderByDescending(r => r.OrgName) : query.OrderBy(r => r.OrgName),
                "domain" => sortOrder == "desc" ? query.OrderByDescending(r => r.Domain) : query.OrderBy(r => r.Domain),
                "messages" => sortOrder == "desc" ? query.OrderByDescending(r => r.Records.Sum(rec => rec.Count ?? 0)) : query.OrderBy(r => r.Records.Sum(rec => rec.Count ?? 0)),
                "date" => sortOrder == "desc" ? query.OrderByDescending(r => r.DateRangeBegin) : query.OrderBy(r => r.DateRangeBegin),
                _ => query.OrderByDescending(r => r.DateRangeBegin)
            };
            
            var pageSize = 20;
            var reports = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentSort = sortBy;
            ViewBag.CurrentOrder = sortOrder;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)await query.CountAsync() / pageSize);
            
            return View(reports);
        }
        
        public async Task<IActionResult> Details(int id)
        {
            var report = await _context.Reports
                .Include(r => r.Records)
                .FirstOrDefaultAsync(r => r.Id == id);
                
            if (report == null)
            {
                return NotFound();
            }
            
            return View(report);
        }
    }
}