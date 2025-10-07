namespace SmartPerformanceAPI.Models
{
    public class PerformanceMetric
    {
        public int Id { get; set; }
        public string MetricName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public double Weight { get; set; }
    }
}