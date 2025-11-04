using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarcelAssessment.Utils
{
    public static class LoggerUtility
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        static LoggerUtility()
        {
            
            var config = new NLog.Config.LoggingConfiguration();

            
            var logFile = new NLog.Targets.FileTarget("logfile") { FileName = "Logs/test_log.txt" };
            var logConsole = new NLog.Targets.ConsoleTarget("logconsole");

           
            config.AddRule(LogLevel.Info, LogLevel.Fatal, logConsole);
            config.AddRule(LogLevel.Debug, LogLevel.Fatal, logFile);

            LogManager.Configuration = config;
        }

        public static void Info(string message) => logger.Info(message);
        public static void Warn(string message) => logger.Warn(message);
        public static void Error(string message, Exception ex = null)
        {
            if (ex != null)
                logger.Error(ex, message);
            else
                logger.Error(message);
        }
        public static void Debug(string message) => logger.Debug(message);
    }

}
