using InterviewQuestion.DataObjects;

namespace InterviewQuestion.Services
{
    public interface ITransferService
    {
        Task<TransferResponse> TransferAsync(TransferRequest request);
    }
}
