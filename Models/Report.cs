using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMARCDashboard.Models
{
    public class Report
    {
        [Key]
        public int Id { get; set; }
        
        [Display(Name = "Organization")]
        public string? OrgName { get; set; }
        
        public string? Email { get; set; }
        
        [Display(Name = "Contact Info")]
        public string? ExtraContactInfo { get; set; }
        
        [Display(Name = "Report ID")]
        public string? ReportId { get; set; }
        
        [Display(Name = "Date Range Begin")]
        public long? DateRangeBegin { get; set; }
        
        [Display(Name = "Date Range End")]
        public long? DateRangeEnd { get; set; }
        
        public string? Domain { get; set; }
        
        [Display(Name = "ADKIM")]
        public string? Adkim { get; set; }
        
        [Display(Name = "ASPF")]
        public string? Aspf { get; set; }
        
        [Display(Name = "Policy")]
        public string? P { get; set; }
        
        [Display(Name = "Subdomain Policy")]
        public string? Sp { get; set; }
        
        [Display(Name = "Percentage")]
        public int? Pct { get; set; }
        
        [Display(Name = "Non-existent Policy")]
        public string? Np { get; set; }
        
        [Display(Name = "Processed Date")]
        public string? ProcessedDate { get; set; }
        
        [Display(Name = "Source File")]
        public string? SourceFile { get; set; }
        
        // Navigation property
        public virtual ICollection<Record> Records { get; set; } = new List<Record>();
        
        // Computed properties
        [NotMapped]
        [Display(Name = "Begin Date")]
        public DateTime? BeginDateTime => DateRangeBegin.HasValue ? 
            DateTimeOffset.FromUnixTimeSeconds(DateRangeBegin.Value).DateTime : null;
            
        [NotMapped]
        [Display(Name = "End Date")]
        public DateTime? EndDateTime => DateRangeEnd.HasValue ? 
            DateTimeOffset.FromUnixTimeSeconds(DateRangeEnd.Value).DateTime : null;
            
        [NotMapped]
        [Display(Name = "Total Messages")]
        public int TotalMessages => Records?.Sum(r => r.Count ?? 0) ?? 0;
        
        [NotMapped]
        [Display(Name = "Pass Rate")]
        public double PassRate => Records?.Any() == true ? 
            (double)Records.Where(r => r.DkimPolicy == "pass" && r.SpfPolicy == "pass").Sum(r => r.Count ?? 0) / TotalMessages * 100 : 0;
    }
}