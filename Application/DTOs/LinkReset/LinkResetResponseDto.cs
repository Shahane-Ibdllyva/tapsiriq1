using System;

namespace Application.DTOs.LinkReset
{
    public class LinkResetResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}