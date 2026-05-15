using Microsoft.EntityFrameworkCore;
using ComputerAuditWPF.Models;

namespace ComputerAuditWPF.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly string _connectionString;

        public ApplicationDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        // основные для управления
        public DbSet<User> Users { get; set; }
        public DbSet<Office> Offices { get; set; }
        public DbSet<PC> PCs { get; set; }
        public DbSet<EventLog> EventLogs { get; set; }
        public DbSet<PCReport> PCReports { get; set; }

        //для просмотра истории
        public DbSet<AuditReport> AuditReports { get; set; }
        public DbSet<CPUInfo> CPUInfos { get; set; }
        public DbSet<GPUInfo> GPUInfos { get; set; }
        public DbSet<MonitorInfo> MonitorInfos { get; set; }
        public DbSet<PrinterInfo> PrinterInfos { get; set; }
        public DbSet<NetworkAdapter> NetworkAdapters { get; set; }
        public DbSet<PhysicalDisk> PhysicalDisks { get; set; }
        public DbSet<Motherboard> Motherboards { get; set; }
        public DbSet<RAMInfo> RAMInfos { get; set; }
        public DbSet<RAMModule> RAMModules { get; set; }
        public DbSet<SystemIdentifiers> SystemIdentifiers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(_connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().ToTable("user");
            modelBuilder.Entity<Office>().ToTable("office");
            modelBuilder.Entity<PC>().ToTable("pc");
            modelBuilder.Entity<EventLog>().ToTable("event_log");
            modelBuilder.Entity<PCReport>().ToTable("pc_report");

            // Настройка PC
            modelBuilder.Entity<PC>()
                .HasIndex(p => p.InventoryNumber)
                .IsUnique();
            modelBuilder.Entity<PC>().HasIndex(p => p.ComputerName);
            modelBuilder.Entity<PC>().HasIndex(p => p.LastSeen);
            modelBuilder.Entity<PC>().HasIndex(p => p.Status);

            modelBuilder.Entity<PC>()
                .Property(p => p.Status)
                .HasConversion<string>();

            // Связи PC
            modelBuilder.Entity<PC>()
                .HasOne(p => p.User)
                .WithMany(u => u.PCs)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<PC>()
                .HasOne(p => p.Office)
                .WithMany(o => o.PCs)
                .HasForeignKey(p => p.OfficeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Настройка EventLog
            modelBuilder.Entity<EventLog>()
                .HasIndex(e => e.CreatedAt);
            modelBuilder.Entity<EventLog>()
                .HasIndex(e => e.IsSynced);
            modelBuilder.Entity<EventLog>()
                .Property(e => e.Payload)
                .HasColumnType("jsonb");
            modelBuilder.Entity<EventLog>()
                .Property(e => e.EventType)
                .HasConversion<string>();

            modelBuilder.Entity<EventLog>()
                .HasOne(e => e.PC)
                .WithMany(p => p.EventLogs)
                .HasForeignKey(e => e.PcId);

            // Настройка PCReport
            modelBuilder.Entity<PCReport>()
                .HasIndex(r => r.ReportedAt);
            modelBuilder.Entity<PCReport>()
                .Property(r => r.RawData)
                .HasColumnType("jsonb");

            modelBuilder.Entity<PCReport>()
                .HasOne(r => r.PC)
                .WithMany(p => p.PCReports)
                .HasForeignKey(r => r.PcId);

            modelBuilder.Entity<AuditReport>().ToTable("audit_reports");
            modelBuilder.Entity<CPUInfo>().ToTable("cpu_infos");
            modelBuilder.Entity<GPUInfo>().ToTable("gpu_infos");
            modelBuilder.Entity<MonitorInfo>().ToTable("monitor_infos");
            modelBuilder.Entity<PrinterInfo>().ToTable("printer_infos");
            modelBuilder.Entity<NetworkAdapter>().ToTable("network_adapters");
            modelBuilder.Entity<PhysicalDisk>().ToTable("physical_disks");
            modelBuilder.Entity<Motherboard>().ToTable("motherboards");
            modelBuilder.Entity<RAMInfo>().ToTable("ram_infos");
            modelBuilder.Entity<RAMModule>().ToTable("ram_modules");
            modelBuilder.Entity<SystemIdentifiers>().ToTable("system_identifiers");

            // Связи для старых моделей
            modelBuilder.Entity<AuditReport>()
                .HasOne(a => a.SystemIds)
                .WithOne()
                .HasForeignKey<AuditReport>(a => a.Id);

            modelBuilder.Entity<AuditReport>()
                .HasMany(a => a.NetworkAdapters)
                .WithOne()
                .HasForeignKey("AuditReportId");

            modelBuilder.Entity<AuditReport>()
                .HasMany(a => a.PhysicalDisks)
                .WithOne()
                .HasForeignKey("AuditReportId");

            modelBuilder.Entity<AuditReport>()
                .HasOne(a => a.Motherboard)
                .WithOne()
                .HasForeignKey<AuditReport>(a => a.Id);

            modelBuilder.Entity<AuditReport>()
                .HasOne(a => a.CPU)
                .WithOne()
                .HasForeignKey<AuditReport>(a => a.Id);

            modelBuilder.Entity<AuditReport>()
                .HasOne(a => a.RAM)
                .WithOne()
                .HasForeignKey<AuditReport>(a => a.Id);

            modelBuilder.Entity<AuditReport>()
                .HasMany(a => a.GPUs)
                .WithOne()
                .HasForeignKey("AuditReportId");

            modelBuilder.Entity<AuditReport>()
                .HasMany(a => a.Monitors)
                .WithOne()
                .HasForeignKey("AuditReportId");

            modelBuilder.Entity<AuditReport>()
                .HasMany(a => a.Printers)
                .WithOne()
                .HasForeignKey("AuditReportId");

            modelBuilder.Entity<RAMInfo>()
                .HasMany(r => r.Modules)
                .WithOne()
                .HasForeignKey("RAMInfoId");
        }
    }
}