using SmartPerformanceAPI.Models;
using System;

public class EmployeePerformance
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public int MetricId { get; set; }
    public PerformanceMetric? Metric { get; set; }

    public double Score { get; set; }

    public DateTime EvaluationDate { get; set; }
}
