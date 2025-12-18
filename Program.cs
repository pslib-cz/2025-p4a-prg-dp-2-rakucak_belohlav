using System;
namespace AnalyticsAdapterDemo
{
    class Program
    {
        static int Main(string[] args)
        {
            var client = new AnalyticsClient();
            ILogger logger = new AnalyticsLoggerAdapter(client);
            logger.Log("INFO:ApplicationStarted");
            logger.Log("WARNING:LowDiskSpace");
            logger.Log("ERROR:UserNotFound");
            return 0;
        }
    }
}

