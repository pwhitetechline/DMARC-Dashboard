using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DMARCDashboard.Data;
using DMARCDashboard.Models;

namespace DMARCDashboard.Controllers
{
    public class RecordsController : Controller
    {
        private readonly DMARCContext _context;
        
        public RecordsController(DMARCContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index(string? search, string? authStatus, string? sortBy, string? sortOrder, int page = 1)
        {
            var query = _context.Records.Include(r => r.Report).AsQueryable();
            
            // Search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(r => r.SourceIp!.Contains(search) || 
                                        r.HeaderFrom!.Contains(search) || 
                                        r.DkimDomain!.Contains(search) ||
                                        r.SpfDomain!.Contains(search));
            }
            
            // Filter by auth status
            if (!string.IsNullOrEmpty(authStatus))
            {
                query = authStatus switch
                {
                    "pass" => query.Where(r => r.DkimPolicy == "pass" && r.SpfPolicy == "pass"),
                    "fail" => query.Where(r => r.DkimPolicy == "fail" || r.SpfPolicy == "fail"),
                    "partial" => query.Where(r => (r.DkimPolicy == "pass" && r.SpfPolicy != "pass") || 
                                                 (r.DkimPolicy != "pass" && r.SpfPolicy == "pass")),
                    _ => query
                };
            }
            
            // Sort
            query = sortBy switch
            {
                "ip" => sortOrder == "desc" ? query.OrderByDescending(r => r.SourceIp) : query.OrderBy(r => r.SourceIp),
                "count" => sortOrder == "desc" ? query.OrderByDescending(r => r.Count) : query.OrderBy(r => r.Count),
                "dkim" => sortOrder == "desc" ? query.OrderByDescending(r => r.DkimPolicy) : query.OrderBy(r => r.DkimPolicy),
                "spf" => sortOrder == "desc" ? query.OrderByDescending(r => r.SpfPolicy) : query.OrderBy(r => r.SpfPolicy),
                _ => query.OrderByDescending(r => r.Count)
            };
            
            var pageSize = 50;
            var records = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentAuthStatus = authStatus;
            ViewBag.CurrentSort = sortBy;
            ViewBag.CurrentOrder = sortOrder;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)await query.CountAsync() / pageSize);
            
            return View(records);
        }
    }
}