namespace Multi_Tenancy_With_Key_Clock_Demo.Services
{
    public interface IProductService
    {
        Task<Product> CreateAsync (Product product);
        Task<Product?> GetByIdAsync (int Id);
        Task<IReadOnlyList<Product>> GetAllAsync ();
    }
}
