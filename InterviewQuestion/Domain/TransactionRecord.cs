namespace InterviewQuestion.Domain
{
    public sealed class TransactionRecord
    {
        public Guid TransactionId { get; init; }
        public long SenderId { get; init; }
        public long ReceiverId { get; init; }
        public decimal Amount { get; init; }
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset CreatedAtUtc { get; init; }
    }
}