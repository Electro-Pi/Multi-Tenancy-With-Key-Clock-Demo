namespace Multi_Tenancy_With_Key_Clock_Demo
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddTenancy(this IServiceCollection services,ConfigurationManager configuration)
        {
            services.AddSingleton<ITenantService, TenantService>();

            services.Configure<TenantSettings>(configuration.GetSection(nameof(TenantSettings)));
            TenantSettings options = new();

            /* اضيف نص الاتصال بشكل تلقائي للسيرفر */
            configuration.GetSection(nameof(TenantSettings)).Bind(options);



            var defaultDbProvider = options.Defaults.DBProvider;
            if (defaultDbProvider.ToLower() == "mssql")
            {
                services.AddDbContext<ApplicationDbContext>(m =>
                    m.UseSqlServer());
            }
            foreach (var tenant in options.Tenants)
            {
                var tenantConnectionString = tenant.ConnectionString ?? options.Defaults.ConnectionString;
                using var scope = services.BuildServiceProvider().CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                dbContext.Database.SetConnectionString(tenantConnectionString);
                if (dbContext.Database.GetPendingMigrations().Any())
                {
                    dbContext.Database.Migrate();
                }
            }


            return services;
        }
    }
}
