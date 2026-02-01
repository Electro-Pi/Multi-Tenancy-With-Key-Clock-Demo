

namespace Multi_Tenancy_With_Key_Clock_Demo.Models
{
    public class Product : IMustHaveTenant
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Rate { get; set; }
        public string TenantId { get; set; } = null!;
    }
}
