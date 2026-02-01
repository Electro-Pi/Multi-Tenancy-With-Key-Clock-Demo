namespace Multi_Tenancy_With_Key_Clock_Demo.Settings
{
    public class Configuration
    {
        public string DBProvider { get; set; } = null!;
        public string ConnectionString { get; set; } = null!; // لو مش محدد نص اتصال للتينانت ياخد الديفولت
    }
}
