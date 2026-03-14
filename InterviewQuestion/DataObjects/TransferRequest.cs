namespace InterviewQuestion.DataObjects
{
    public class TransferRequest
    {
        public long SenderId { get; set; }
        public long ReceiverId { get; set; }
        public decimal Amount { get; set; }
        public TransferRequest()
        {
        }

        public TransferRequest(long senderId, long receiverId, decimal amount)
        {
            ReceiverId = receiverId;
            SenderId = senderId;
            Amount = amount;
        }
    }
}
