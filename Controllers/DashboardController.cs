using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DMARCDashboard.Data;
using DMARCDashboard.Models;
using System.Text.Json;

namespace DMARCDashboard.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DMARCContext _context;
        
        public DashboardController(DMARCContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                TotalReports = await _context.Reports.CountAsync(),
                TotalMessages = await _context.Records.SumAsync(r => r.Count ?? 0),
                RecentReports = await _context.Reports
                    .Include(r => r.Records)
                    .OrderByDescending(r => r.DateRangeBegin)
                    .Take(5)
                    .ToListAsync(),
                TopSourceIPs = await _context.Records
                    .GroupBy(r => r.SourceIp)
                    .Select(g => new SourceIPSummary
                    {
                        SourceIP = g.Key ?? "Unknown",
                        MessageCount = g.Sum(r => r.Count ?? 0),
                        PassCount = g.Where(r => r.DkimPolicy == "pass" && r.SpfPolicy == "pass").Sum(r => r.Count ?? 0)
                    })
                    .OrderByDescending(s => s.MessageCount)
                    .Take(10)
                    .ToListAsync()
            };
            
            // Calculate pass rate
            if (model.TotalMessages > 0)
            {
                var passedMessages = await _context.Records
                    .Where(r => r.DkimPolicy == "pass" && r.SpfPolicy == "pass")
                    .SumAsync(r => r.Count ?? 0);
                model.PassRate = (double)passedMessages / model.TotalMessages * 100;
            }
            
            return View(model);
        }
        
        [HttpGet]
        public async Task<IActionResult> GetChartData()
        {
            try
            {
                // Get data grouped by report date range (not processed date)
                var chartData = await _context.Records
                    .Join(_context.Reports, r => r.ReportId, rep => rep.ReportId, (r, rep) => new { r, rep })
                    .Where(x => x.rep.DateRangeBegin != null)
                    .ToListAsync();
                
                // Group by the actual report date (convert Unix timestamp to date)
                var dailyData = chartData
                    .GroupBy(x => DateTimeOffset.FromUnixTimeSeconds(x.rep.DateRangeBegin!.Value).Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        TotalMessages = g.Sum(x => x.r.Count ?? 0),
                        PassedMessages = g.Where(x => x.r.DkimPolicy == "pass" && x.r.SpfPolicy == "pass")
                                         .Sum(x => x.r.Count ?? 0)
                    })
                    .OrderByDescending(x => x.Date) // Order by newest first
                    .Take(60) // Take the 30 most recent data points
                    .OrderBy(x => x.Date) // Re-order chronologically for chart display
                    .ToList();
                
                if (!dailyData.Any())
                {
                    // Return empty chart data if no data available
                    return Json(new
                    {
                        labels = new string[0],
                        datasets = new[]
                        {
                            new
                            {
                                label = "Total Messages",
                                data = new int[0],
                                borderColor = "rgb(54, 162, 235)",
                                backgroundColor = "rgba(54, 162, 235, 0.2)",
                                tension = 0.1
                            },
                            new
                            {
                                label = "Passed Messages",
                                data = new int[0],
                                borderColor = "rgb(75, 192, 192)",
                                backgroundColor = "rgba(75, 192, 192, 0.2)",
                                tension = 0.1
                            }
                        }
                    });
                }
                
                var result = new
                {
                    labels = dailyData.Select(d => d.Date.ToString("MM/dd/yyyy")).ToArray(),
                    datasets = new[]
                    {
                        new
                        {
                            label = "Total Messages",
                            data = dailyData.Select(d => d.TotalMessages).ToArray(),
                            borderColor = "rgb(54, 162, 235)",
                            backgroundColor = "rgba(54, 162, 235, 0.2)",
                            tension = 0.1
                        },
                        new
                        {
                            label = "Passed Messages",
                            data = dailyData.Select(d => d.PassedMessages).ToArray(),
                            borderColor = "rgb(75, 192, 192)",
                            backgroundColor = "rgba(75, 192, 192, 0.2)",
                            tension = 0.1
                        }
                    }
                };
                
                return Json(result);
            }
            catch (Exception ex)
            {
                // Log the error and return empty chart data
                Console.WriteLine($"Chart data error: {ex.Message}");
                return Json(new
                {
                    labels = new string[0],
                    datasets = new[]
                    {
                        new
                        {
                            label = "Total Messages",
                            data = new int[0],
                            borderColor = "rgb(54, 162, 235)",
                            backgroundColor = "rgba(54, 162, 235, 0.2)",
                            tension = 0.1
                        }
                    }
                });
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAuthStatusData()
        {
            var authData = await _context.Records
                .GroupBy(r => new { r.DkimPolicy, r.SpfPolicy })
                .Select(g => new
                {
                    Status = g.Key.DkimPolicy == "pass" && g.Key.SpfPolicy == "pass" ? "Pass" :
                            g.Key.DkimPolicy == "fail" || g.Key.SpfPolicy == "fail" ? "Fail" : "Partial",
                    Count = g.Sum(r => r.Count ?? 0)
                })
                .GroupBy(x => x.Status)
                .Select(g => new
                {
                    Label = g.Key,
                    Value = g.Sum(x => x.Count)
                })
                .ToListAsync();
            
            var pieData = new
            {
                labels = authData.Select(a => a.Label).ToArray(),
                datasets = new[]
                {
                    new
                    {
                        data = authData.Select(a => a.Value).ToArray(),
                        backgroundColor = new[]
                        {
                            "rgba(75, 192, 192, 0.8)",  // Pass - Green
                            "rgba(255, 99, 132, 0.8)",  // Fail - Red
                            "rgba(255, 205, 86, 0.8)"   // Partial - Yellow
                        }
                    }
                }
            };
            
            return Json(pieData);
        }
    }
    
    // ViewModels
    public class DashboardViewModel
    {
        public int TotalReports { get; set; }
        public int TotalMessages { get; set; }
        public double PassRate { get; set; }
        public List<Report> RecentReports { get; set; } = new();
        public List<SourceIPSummary> TopSourceIPs { get; set; } = new();
    }
    
    public class SourceIPSummary
    {
        public string SourceIP { get; set; } = "";
        public int MessageCount { get; set; }
        public int PassCount { get; set; }
        public double PassRate => MessageCount > 0 ? (double)PassCount / MessageCount * 100 : 0;
    }
}