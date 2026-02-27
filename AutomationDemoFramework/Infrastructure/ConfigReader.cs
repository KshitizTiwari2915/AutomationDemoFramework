using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationDemoFramework.Infrastructure
{
    public class ConfigReader
    {
        private static IConfigurationRoot _config;

        static ConfigReader()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            _config = builder.Build();
        }

        public static string GetEnvironment()
        {
            return _config["Environment"];
        }

        public static string GetBaseUrl()
        {
            var env = GetEnvironment();
            return _config[$"Environments:{env}:BaseUrl"];
        }

        public static string GetBrowser()
        {
            return _config["Browser"];
        }

        public static int GetTimeout()
        {
            return int.Parse(_config["Timeout"]);
        }
    }
}
