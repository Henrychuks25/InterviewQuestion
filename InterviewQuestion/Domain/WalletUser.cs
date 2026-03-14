namespace InterviewQuestion.Domain
{
    public sealed class WalletUser
    {
        public long UserId { get; init; }
        public decimal WalletBalance { get; set; }
        public decimal DailyTransferLimit { get; init; }
        public decimal TransferredToday { get; set; }
        public DateOnly LastTransferDate { get; set; }
        public object SyncRoot { get; } = new();
    }
}
