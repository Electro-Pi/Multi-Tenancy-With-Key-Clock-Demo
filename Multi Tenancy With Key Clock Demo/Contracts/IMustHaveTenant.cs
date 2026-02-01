namespace Multi_Tenancy_With_Key_Clock_Demo.Contracts
{
    public interface IMustHaveTenant
    {
        public string TenantId { get; set; }
    }
}
