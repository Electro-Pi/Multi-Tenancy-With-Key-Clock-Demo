namespace Multi_Tenancy_With_Key_Clock_Demo.Dtos
{
    public class CreateProductDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Rate { get; set; }
    }
}
