namespace Application.Exceptions
{
    public class LockoutException : Exception
    {
        public int FailedAttempts { get; set; }

        public DateTime LockoutEndDate { get; set; }


        public LockoutException(
            string message,
            int failedAttempts,
            DateTime lockoutEndDate)
            : base(message)
        {
            FailedAttempts = failedAttempts;
            LockoutEndDate = lockoutEndDate;
        }
    }
}