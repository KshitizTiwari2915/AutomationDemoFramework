using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationDemoFramework.Utilities
{
    public class LoggerHelper
    {
        static LoggerHelper()
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.File("logs/log.txt",
                    rollingInterval: RollingInterval.Day)
                .CreateLogger();
        }

        public static void Info(string message)
        {
            Log.Information(message);
        }

        public static void Error(string message)
        {
            Log.Error(message);
        }
    }
}
