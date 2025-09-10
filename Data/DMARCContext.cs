using Microsoft.EntityFrameworkCore;
using DMARCDashboard.Models;

namespace DMARCDashboard.Data
{
    public class DMARCContext : DbContext
    {
        public DMARCContext(DbContextOptions<DMARCContext> options) : base(options)
        {
        }
        
        public DbSet<Report> Reports { get; set; }
        public DbSet<Record> Records { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure table names to match Python script
            modelBuilder.Entity<Report>().ToTable("reports");
            modelBuilder.Entity<Record>().ToTable("records");
            
            // Configure column names to match Python script (snake_case)
            modelBuilder.Entity<Report>(entity =>
            {
                entity.Property(e => e.OrgName).HasColumnName("org_name");
                entity.Property(e => e.ExtraContactInfo).HasColumnName("extra_contact_info");
                entity.Property(e => e.ReportId).HasColumnName("report_id");
                entity.Property(e => e.DateRangeBegin).HasColumnName("date_range_begin");
                entity.Property(e => e.DateRangeEnd).HasColumnName("date_range_end");
                entity.Property(e => e.ProcessedDate).HasColumnName("processed_date");
                entity.Property(e => e.SourceFile).HasColumnName("source_file");
            });
            
            modelBuilder.Entity<Record>(entity =>
            {
                entity.Property(e => e.ReportId).HasColumnName("report_id");
                entity.Property(e => e.SourceIp).HasColumnName("source_ip");
                entity.Property(e => e.DkimPolicy).HasColumnName("dkim_policy");
                entity.Property(e => e.SpfPolicy).HasColumnName("spf_policy");
                entity.Property(e => e.HeaderFrom).HasColumnName("header_from");
                entity.Property(e => e.DkimDomain).HasColumnName("dkim_domain");
                entity.Property(e => e.DkimResult).HasColumnName("dkim_result");
                entity.Property(e => e.DkimSelector).HasColumnName("dkim_selector");
                entity.Property(e => e.SpfDomain).HasColumnName("spf_domain");
                entity.Property(e => e.SpfResult).HasColumnName("spf_result");
            });
            
            // Configure relationships
            modelBuilder.Entity<Record>()
                .HasOne(r => r.Report)
                .WithMany(rep => rep.Records)
                .HasForeignKey(r => r.ReportId)
                .HasPrincipalKey(rep => rep.ReportId);
        }
    }
}