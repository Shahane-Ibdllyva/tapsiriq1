using System.Text.Json;

namespace tapsiriq1.Middlewares
{
    public class ErrorDetails
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public object? Errors { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public DateTime? LockoutEndDate { get; set; }
        public int? FailedAttempts { get; set; }


        public override string ToString()
        {
            return JsonSerializer.Serialize(this,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
        }
    }
}