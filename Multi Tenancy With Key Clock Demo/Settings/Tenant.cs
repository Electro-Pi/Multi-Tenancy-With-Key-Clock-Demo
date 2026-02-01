namespace Multi_Tenancy_With_Key_Clock_Demo.Settings
{
    public class Tenant
    {
        public string Name { get; set; } = null!;
        public string TId { get; set; } = null!;
        public string? ConnectionString { get; set; } // لو مححدها استخدمها لو مش محددها هاخد الديفولت
    }
}
