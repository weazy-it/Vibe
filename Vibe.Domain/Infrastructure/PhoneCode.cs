namespace Vibe.Domain.Infrastructure
{
    public readonly struct PhoneCode(String phone, String code, Int32 validityMinutes, DateTime createdAt)
    {
        public String Phone { get; } = phone;
        public String Code { get; } = code;
        public Int32 ValidityMinutes { get; } = validityMinutes;
        public DateTime CreatedAt { get; } = createdAt;

        public bool IsExpired => DateTime.UtcNow > CreatedAt.AddMinutes(ValidityMinutes);
    }
}