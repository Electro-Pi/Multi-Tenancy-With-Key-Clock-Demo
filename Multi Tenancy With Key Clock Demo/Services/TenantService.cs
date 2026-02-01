/*حتى الان بعمل الاعدادات قبل Context*/
namespace Multi_Tenancy_With_Key_Clock_Demo.Services
{
    public class TenantService : ITenantService
    {
        private HttpContext? _httpContext;
        private readonly TenantSettings _tenantSettings;
        private Tenant? _currentTenant;
        /*
         * يتم تجربه اني أجيب التينانت الحالي من خلال ال HttpContext Header
         */
        public TenantService(IHttpContextAccessor contextAccessor,IOptions<TenantSettings> tenantSettings)
        {
            _httpContext = contextAccessor.HttpContext;
            _tenantSettings = tenantSettings.Value;
            if (_httpContext is not null)
            {
                if(_httpContext.Request.Headers.TryGetValue("tenant", out var tenantId))
                {
                    SetCurrentTenant(tenantId!);
                }
                else
                {
                    throw new Exception("Tenant header is missing");
                }
            }
        }

        public string? GetConnectionString()
        {
            var currentConnectionString = _currentTenant is null
                ? _tenantSettings.Defaults.ConnectionString
                : _currentTenant.ConnectionString;
            return currentConnectionString;
        }
        /*
         * ازاي اعرف tenant الحالي
         * ممكن ابعته في Header
         * او ابعته في ال Token
         */
        public Tenant? GetCurrentTenant()
        {
            return _currentTenant;
        }

        public string? GetDatabaseProvider()
        {
            return _tenantSettings.Defaults.DBProvider;
        }
        private void SetCurrentTenant(string tenantId)
        {
            _currentTenant = _tenantSettings.Tenants.FirstOrDefault(t => t.TId == tenantId);
            if (_currentTenant is null)
            {
                throw new Exception("Invalid Tenant ID");
            }
            if (string.IsNullOrEmpty(_currentTenant.ConnectionString))
            {
                _currentTenant.ConnectionString = _tenantSettings.Defaults.ConnectionString;
            }
        }
    }
}
