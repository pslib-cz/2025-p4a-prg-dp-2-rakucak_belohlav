namespace AnalyticsAdapterDemo
{
    public class AnalyticsLoggerAdapter : ILogger
    {
        private readonly AnalyticsClient _client;
        public AnalyticsLoggerAdapter(AnalyticsClient client)
        {
            _client = client ?? throw new System.ArgumentNullException(nameof(client));
        }
        public void Log(string message)
        {
            var (eventName, severity) = Map(message);
            _client.TrackEvent(eventName, severity);
        }
        private static (string, int) Map(string message)
        {
            if (string.IsNullOrEmpty(message)) return ("empty", 1);
            var parts = message.Split(new[] {':'}, 2);
            if (parts.Length == 2)
            {
                var level = parts[0].Trim();
                var name = parts[1].Trim();
                int sev = level.ToUpperInvariant() switch
                {
                    "ERROR" => 3,
                    "WARN" => 2,
                    "WARNING" => 2,
                    "INFO" => 1,
                    _ => 1
                };
                return (name, sev);
            }
            return (message, 1);
        }
    }
}

