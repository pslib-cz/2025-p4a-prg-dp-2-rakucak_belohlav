namespace AnalyticsAdapterDemo
{
    public class AnalyticsClient
    {
        public void TrackEvent(string eventName, int severity)
        {
            System.Console.WriteLine($"Tracked: {eventName} (severity {severity})");
        }
    }
}

