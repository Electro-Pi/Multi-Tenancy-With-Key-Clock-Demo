
namespace Multi_Tenancy_With_Key_Clock_Demo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public string TenantId { get; set; }
        private readonly ITenantService _tenantService;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
            ITenantService tenantService) : base(options)
        {
            _tenantService = tenantService;
            TenantId = _tenantService.GetCurrentTenant()?.TId;
        }

        /* عشان اعمل Global Filttering */
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasQueryFilter(e => e.TenantId == TenantId);
            base.OnModelCreating(modelBuilder);
        }
        /* بيجب نص اتصال و بفتح الاتصال حسب نوع سيرفر قاعدة البيانات لو عندي أكتر من نوع قاعدة بيانات */
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var tenantConnectionString = _tenantService.GetConnectionString();
            if(!string.IsNullOrEmpty(tenantConnectionString))
            {
                var dbPrpvider = _tenantService.GetDatabaseProvider();
                if(dbPrpvider?.ToLower() == "mssql")
                {
                    optionsBuilder.UseSqlServer(tenantConnectionString); 
                }
                
            }
        }

        /* عشان لما اجي احفظ الداتا حديثا او اضيف داتا جديدة ياخد TenantId */
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<IMustHaveTenant>().Where(e => e.State == EntityState.Added))
            {
                entry.Entity.TenantId = TenantId;
            }
            return base.SaveChangesAsync(cancellationToken);
        }
        


        public DbSet<Product> Products { get; set; }
    }
}
