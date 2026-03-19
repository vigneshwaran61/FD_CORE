using Microsoft.Extensions.Configuration;

namespace FD_CORE_BROKER_MST_DAL
{
    public class ConnectionStringManager
    {
        public readonly string _connectionString = string.Empty;
        public ConnectionStringManager()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);

            var root = configurationBuilder.Build();
            _connectionString = root.GetSection("ConnectionStrings").GetSection("OracleDBString").Value;
            
            //var appSetting = root.GetSection("ApplicationSettings");
        }
        public string ConnectionString
        {
            get => _connectionString;
        }
    }
}
