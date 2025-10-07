namespace SmartPerformanceAPI.Dtos
{
    public class CreateEmployeePerformanceDto
    {
        public int EmployeeId { get; set; }
         public int MetricId { get; set; }
        public int Score { get; set; }
        //public string Comments { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;  // entered manually
        public string Name { get; set; } = string.Empty;   // entered manually
        public string PerformanceText { get; set; } = string.Empty;
    }
}


