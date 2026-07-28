public class BadRequestException : Exception
{
    public DateTime? LockoutEndDate { get; }

    public BadRequestException(
        string message,
        DateTime? lockoutEndDate = null)
        : base(message)
    {
        LockoutEndDate = lockoutEndDate;
    }
}