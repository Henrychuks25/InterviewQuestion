namespace InterviewQuestion.DataObjects
{
    public class TransferResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public TransferResponse()
        {
            Message = string.Empty;
        }

        public TransferResponse(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}
