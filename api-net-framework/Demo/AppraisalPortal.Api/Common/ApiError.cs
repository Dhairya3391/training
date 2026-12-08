namespace AppraisalPortal.Api
{
    /// <summary>Standard error body returned by the exception filter and model validation.</summary>
    public class ApiError
    {
        public string Error { get; set; }
        public string Message { get; set; }
        public string TraceId { get; set; }
    }
}
