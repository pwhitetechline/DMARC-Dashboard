using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMARCDashboard.Models
{
    public class Record
    {
        [Key]
        public int Id { get; set; }
        
        [Display(Name = "Report ID")]
        public string? ReportId { get; set; }
        
        [Display(Name = "Source IP")]
        public string? SourceIp { get; set; }
        
        public int? Count { get; set; }
        
        public string? Disposition { get; set; }
        
        [Display(Name = "DKIM Policy")]
        public string? DkimPolicy { get; set; }
        
        [Display(Name = "SPF Policy")]
        public string? SpfPolicy { get; set; }
        
        [Display(Name = "Header From")]
        public string? HeaderFrom { get; set; }
        
        [Display(Name = "DKIM Domain")]
        public string? DkimDomain { get; set; }
        
        [Display(Name = "DKIM Result")]
        public string? DkimResult { get; set; }
        
        [Display(Name = "DKIM Selector")]
        public string? DkimSelector { get; set; }
        
        [Display(Name = "SPF Domain")]
        public string? SpfDomain { get; set; }
        
        [Display(Name = "SPF Result")]
        public string? SpfResult { get; set; }
        
        // Navigation property
        public virtual Report? Report { get; set; }
        
        // Computed properties
        [NotMapped]
        [Display(Name = "Authentication Status")]
        public string AuthStatus => 
            DkimPolicy == "pass" && SpfPolicy == "pass" ? "Pass" :
            DkimPolicy == "fail" || SpfPolicy == "fail" ? "Fail" : "Partial";
            
        [NotMapped]
        [Display(Name = "Status Class")]
        public string StatusClass => AuthStatus switch
        {
            "Pass" => "success",
            "Fail" => "danger",
            _ => "warning"
        };
    }
}